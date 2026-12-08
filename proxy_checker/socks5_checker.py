# -*- coding: utf-8 -*-
"""
SOCKS5 Proxy Fetcher & Checker
==============================
Windows 7 / Python 3.8 compatible. GUI: tkinter (built-in).
Dependencies:  pip install aiohttp aiohttp-socks

1) Fetch   : GitHub Search API (repos pushed in the last day) + well-known raw lists
             -> extract ip:port with regex -> remove duplicates
2) Check   : asyncio + aiohttp + aiohttp-socks, Semaphore(350), 5 s timeout,
             running in a background thread; live results sorted by ping
3) Save    : working_ip_port.txt      (ip:port)
             working_socks5.txt       (socks5://ip:port)

Optional: set env var GITHUB_TOKEN to raise the GitHub API rate limit.
"""

import asyncio
import bisect
import datetime
import ipaddress
import json
import os
import queue
import random
import re
import ssl
import sys
import threading
import time
from urllib.parse import quote

import tkinter as tk
from tkinter import messagebox, ttk

# Windows 7 fix: the default Proactor loop of Python 3.8 breaks with many sockets.
if sys.platform == "win32":
    asyncio.set_event_loop_policy(asyncio.WindowsSelectorEventLoopPolicy())

try:
    import aiohttp
    from aiohttp_socks import ProxyConnector
except ImportError:  # show a friendly message instead of a console crash
    _r = tk.Tk()
    _r.withdraw()
    messagebox.showerror(
        "Missing libraries",
        "Please install the required libraries first:\n\n"
        "    pip install aiohttp aiohttp-socks",
    )
    sys.exit(1)

# ----------------------------------------------------------------------------
# Settings
# ----------------------------------------------------------------------------
CONCURRENCY = 350            # simultaneous connections (Semaphore)
TIMEOUT = 5                  # seconds per proxy
TEST_URL = "http://www.gstatic.com/generate_204"   # returns HTTP 204 when reached
TEST_OK_STATUS = (204,)
FETCH_TIMEOUT = 25           # seconds for downloading lists
MAX_REPOS_PER_QUERY = 10
MAX_FILES_PER_REPO = 6
MAX_FILE_SIZE = 8 * 1024 * 1024
USER_AGENT = "Mozilla/5.0 (Windows NT 6.1) socks5-checker/1.0"

SEARCH_QUERIES = ["socks5 proxy", "socks5 proxies list", "socks5 proxy-list"]

RAW_URLS = [
    "https://raw.githubusercontent.com/TheSpeedX/PROXY-List/master/socks5.txt",
    "https://raw.githubusercontent.com/hookzof/socks5_list/master/proxy.txt",
    "https://raw.githubusercontent.com/monosans/proxy-list/main/proxies/socks5.txt",
    "https://raw.githubusercontent.com/jetkai/proxy-list/main/online-proxies/txt/proxies-socks5.txt",
    "https://raw.githubusercontent.com/MuRongPIG/Proxy-Master/main/socks5.txt",
    "https://raw.githubusercontent.com/proxifly/free-proxy-list/main/proxies/protocols/socks5/data.txt",
    "https://raw.githubusercontent.com/roosterkid/openproxylist/main/SOCKS5_RAW.txt",
    "https://raw.githubusercontent.com/ShiftyTR/Proxy-List/master/socks5.txt",
    "https://raw.githubusercontent.com/vakhov/fresh-proxy-list/master/socks5.txt",
    "https://raw.githubusercontent.com/prxchk/proxy-list/main/socks5.txt",
    "https://raw.githubusercontent.com/Zaeem20/FREE_PROXIES_LIST/master/socks5.txt",
    "https://raw.githubusercontent.com/ErcinDedeoglu/proxies/main/proxies/socks5.txt",
    "https://raw.githubusercontent.com/officialputuid/KangProxy/KangProxy/socks5/socks5.txt",
    "https://raw.githubusercontent.com/zloi-user/hideip.me/main/socks5.txt",
    "https://raw.githubusercontent.com/sunny9577/proxy-scraper/master/generated/socks5_proxies.txt",
    "https://raw.githubusercontent.com/Anonym0usWork1221/Free-Proxies/main/proxy_files/socks5_proxies.txt",
]

# Strict IPv4:port extraction (ignores everything else in the line)
PROXY_RE = re.compile(
    r"(?<![\d.])"
    r"((?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)"
    r"(?:\.(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})"
    r":(\d{1,5})(?!\d)"
)

SCRIPT_DIR = os.path.dirname(os.path.abspath(sys.argv[0] if sys.argv and sys.argv[0] else __file__))
FILE_IP_PORT = "working_ip_port.txt"
FILE_SOCKS5 = "working_socks5.txt"


# ----------------------------------------------------------------------------
# Fetching
# ----------------------------------------------------------------------------
def extract_proxies(text):
    """Return an ordered, de-duplicated list of 'ip:port' strings found in text."""
    found = {}
    for ip, port in PROXY_RE.findall(text):
        port_i = int(port)
        if not 1 <= port_i <= 65535:
            continue
        try:
            if not ipaddress.ip_address(ip).is_global:
                continue
        except ValueError:
            continue
        found["%s:%d" % (ip, port_i)] = None
    return list(found.keys())


async def fetch_text(session, url, headers=None):
    """GET url and return text. Falls back to unverified SSL (without auth header)
    when an old Windows 7 certificate store cannot validate the server."""
    try:
        async with session.get(url, headers=headers) as resp:
            if resp.status != 200:
                raise RuntimeError("HTTP %d" % resp.status)
            if resp.content_length and resp.content_length > MAX_FILE_SIZE:
                raise RuntimeError("file too large")
            return await resp.text(errors="ignore")
    except (aiohttp.ClientSSLError, ssl.SSLError):
        clean = {k: v for k, v in (headers or {}).items() if k.lower() != "authorization"}
        async with session.get(url, headers=clean, ssl=False) as resp:
            if resp.status != 200:
                raise RuntimeError("HTTP %d" % resp.status)
            return await resp.text(errors="ignore")


def pick_files(tree_paths):
    """Choose the .txt files of a repo that most likely hold SOCKS5 lists."""
    socks, generic = [], []
    generic_names = {"proxy", "proxies", "proxy_list", "proxylist", "proxy-list",
                     "list", "working", "live", "alive", "valid", "checked"}
    for path in tree_paths:
        low = path.lower()
        if not low.endswith(".txt"):
            continue
        if any(bad in low for bad in ("http", "socks4", "readme", "license", "requirements")):
            continue
        base = low.rsplit("/", 1)[-1][:-4]
        if "socks5" in low:
            socks.append(path)
        elif "socks" in low:
            socks.append(path)
        elif base in generic_names:
            generic.append(path)
    chosen = socks if socks else generic
    return chosen[:MAX_FILES_PER_REPO]


async def discover_github_urls(session, log):
    """Use GitHub Search API to find recently pushed socks5 proxy repos -> raw file URLs."""
    token = os.environ.get("GITHUB_TOKEN", "").strip()
    api_headers = {"Accept": "application/vnd.github+json"}
    if token:
        api_headers["Authorization"] = "Bearer " + token

    repos = {}
    for days in (1, 7):          # last day first; widen only if nothing was found
        since = (datetime.datetime.utcnow() - datetime.timedelta(days=days)).strftime("%Y-%m-%d")
        for q in SEARCH_QUERIES:
            url = ("https://api.github.com/search/repositories?q=%s+pushed:>=%s"
                   "&sort=updated&order=desc&per_page=%d"
                   % (quote(q).replace("%20", "+"), since, MAX_REPOS_PER_QUERY))
            try:
                data = json.loads(await fetch_text(session, url, api_headers))
            except Exception as exc:
                log("GitHub search failed (%s): %s" % (q, exc))
                continue
            for item in data.get("items", []):
                repos[item["full_name"]] = item.get("default_branch", "main")
            await asyncio.sleep(1.0)   # be gentle with the search rate limit
        if repos:
            log("GitHub search: %d repos updated in the last %d day(s)" % (len(repos), days))
            break

    urls = []
    for full_name, branch in repos.items():
        tree_url = "https://api.github.com/repos/%s/git/trees/%s?recursive=1" % (full_name, quote(branch))
        try:
            data = json.loads(await fetch_text(session, tree_url, api_headers))
        except Exception as exc:
            log("  skip %s (%s)" % (full_name, exc))
            continue
        paths = [t["path"] for t in data.get("tree", [])
                 if t.get("type") == "blob" and t.get("size", 0) <= MAX_FILE_SIZE]
        files = pick_files(paths)
        for p in files:
            urls.append("https://raw.githubusercontent.com/%s/%s/%s"
                        % (full_name, quote(branch), quote(p)))
        if files:
            log("  %s -> %d file(s)" % (full_name, len(files)))
    return urls


async def fetch_all_proxies(log, stop_event):
    timeout = aiohttp.ClientTimeout(total=FETCH_TIMEOUT)
    async with aiohttp.ClientSession(timeout=timeout, headers={"User-Agent": USER_AGENT}) as session:
        log("Searching GitHub for fresh socks5 repositories...")
        try:
            gh_urls = await discover_github_urls(session, log)
        except Exception as exc:
            log("GitHub discovery error: %s" % exc)
            gh_urls = []

        urls = list(dict.fromkeys(RAW_URLS + gh_urls))     # merge, keep order, no dupes
        log("Downloading %d lists (%d known + %d from GitHub search)..."
            % (len(urls), len(RAW_URLS), len(urls) - len(RAW_URLS)))

        sem = asyncio.Semaphore(12)
        all_found = {}

        async def one(url):
            if stop_event.is_set():
                return
            async with sem:
                try:
                    text = await fetch_text(session, url)
                except Exception as exc:
                    log("  FAIL %s (%s)" % (url.split("githubusercontent.com/")[-1], exc))
                    return
            items = extract_proxies(text)
            for it in items:
                all_found[it] = None
            log("  OK   %5d  %s" % (len(items), url.split("githubusercontent.com/")[-1]))

        await asyncio.gather(*[one(u) for u in urls])
    return list(all_found.keys())


# ----------------------------------------------------------------------------
# Checking
# ----------------------------------------------------------------------------
async def check_proxy(proxy):
    """Return ping in ms if the SOCKS5 proxy relays an HTTP request, else None."""
    started = time.perf_counter()

    async def _run():
        connector = ProxyConnector.from_url("socks5://" + proxy, rdns=True)
        client_timeout = aiohttp.ClientTimeout(total=TIMEOUT)
        async with aiohttp.ClientSession(connector=connector, timeout=client_timeout) as session:
            async with session.get(TEST_URL, allow_redirects=False,
                                   headers={"User-Agent": USER_AGENT}) as resp:
                await resp.read()
                return resp.status in TEST_OK_STATUS

    try:
        ok = await asyncio.wait_for(_run(), timeout=TIMEOUT)
    except asyncio.CancelledError:
        raise
    except Exception:
        return None
    if not ok:
        return None
    return int((time.perf_counter() - started) * 1000)


async def scan_proxies(proxies, state, on_result, stop_event):
    """Check all proxies; at most CONCURRENCY run at once (Semaphore)."""
    sem = asyncio.Semaphore(CONCURRENCY)
    tasks = set()

    async def worker(p):
        try:
            ping = await check_proxy(p)
            state["done"] += 1
            if ping is not None:
                state["working"] += 1
                on_result(p, ping)
        finally:
            sem.release()

    for p in proxies:
        if stop_event.is_set():
            break
        await sem.acquire()
        if stop_event.is_set():
            sem.release()
            break
        t = asyncio.ensure_future(worker(p))
        tasks.add(t)
        t.add_done_callback(tasks.discard)

    if stop_event.is_set():
        for t in list(tasks):
            t.cancel()
    if tasks:
        await asyncio.gather(*list(tasks), return_exceptions=True)


# ----------------------------------------------------------------------------
# GUI
# ----------------------------------------------------------------------------
class App:
    def __init__(self, root):
        self.root = root
        root.title("SOCKS5 Proxy Fetcher & Checker")
        root.geometry("820x660")
        root.minsize(700, 520)

        self.ui_queue = queue.Queue()
        self.stop_event = threading.Event()
        self.thread = None
        self.running = False
        self.state = {"done": 0, "working": 0, "total": 0}
        self.pings = []        # sorted pings (parallel to self.results)
        self.results = []      # proxies sorted fastest -> slowest
        self.t_start = 0.0
        self.phase = "Idle"

        self._build()
        self.root.after(150, self._poll)
        self.root.protocol("WM_DELETE_WINDOW", self._on_close)

    # -- layout ---------------------------------------------------------------
    def _build(self):
        top = ttk.Frame(self.root, padding=(10, 10, 10, 4))
        top.pack(fill="x")

        self.btn_start = ttk.Button(top, text="Start (Fetch + Check)", command=self.start)
        self.btn_start.pack(side="left")
        self.btn_stop = ttk.Button(top, text="Stop", command=self.stop, state="disabled")
        self.btn_stop.pack(side="left", padx=6)

        self.lbl_phase = ttk.Label(top, text="Idle", font=("Segoe UI", 10, "bold"))
        self.lbl_phase.pack(side="right")

        prog = ttk.Frame(self.root, padding=(10, 0))
        prog.pack(fill="x")
        self.pbar = ttk.Progressbar(prog, mode="determinate", maximum=100)
        self.pbar.pack(fill="x")
        self.lbl_stats = ttk.Label(prog, text="Checked: 0 / 0    Working: 0    Speed: 0/s")
        self.lbl_stats.pack(anchor="w", pady=(4, 4))

        mid = ttk.Frame(self.root, padding=(10, 0))
        mid.pack(fill="both", expand=True)
        cols = ("proxy", "ping")
        self.tree = ttk.Treeview(mid, columns=cols, show="headings", height=14)
        self.tree.heading("proxy", text="Working SOCKS5 proxy (ip:port)")
        self.tree.heading("ping", text="Ping (ms)")
        self.tree.column("proxy", width=420, anchor="w")
        self.tree.column("ping", width=120, anchor="center")
        sb = ttk.Scrollbar(mid, orient="vertical", command=self.tree.yview)
        self.tree.configure(yscrollcommand=sb.set)
        self.tree.pack(side="left", fill="both", expand=True)
        sb.pack(side="right", fill="y")

        save = ttk.LabelFrame(self.root, text="Save results (available after the scan ends)", padding=8)
        save.pack(fill="x", padx=10, pady=8)
        self.btn_save1 = ttk.Button(save, text="Save  ip:port   ->  " + FILE_IP_PORT,
                                    command=lambda: self.save(False), state="disabled")
        self.btn_save1.pack(side="left", expand=True, fill="x", padx=(0, 5))
        self.btn_save2 = ttk.Button(save, text="Save  socks5://ip:port   ->  " + FILE_SOCKS5,
                                    command=lambda: self.save(True), state="disabled")
        self.btn_save2.pack(side="left", expand=True, fill="x", padx=(5, 0))

        logf = ttk.Frame(self.root, padding=(10, 0, 10, 10))
        logf.pack(fill="both")
        self.log_text = tk.Text(logf, height=8, wrap="none", state="disabled", font=("Consolas", 9))
        lsb = ttk.Scrollbar(logf, orient="vertical", command=self.log_text.yview)
        self.log_text.configure(yscrollcommand=lsb.set)
        self.log_text.pack(side="left", fill="both", expand=True)
        lsb.pack(side="right", fill="y")

    # -- actions --------------------------------------------------------------
    def start(self):
        if self.running:
            return
        self.stop_event.clear()
        self.state.update(done=0, working=0, total=0)
        self.pings, self.results = [], []
        self.tree.delete(*self.tree.get_children())
        self.pbar.configure(value=0)
        self.btn_start.configure(state="disabled")
        self.btn_stop.configure(state="normal")
        self.btn_save1.configure(state="disabled")
        self.btn_save2.configure(state="disabled")
        self._set_phase("Fetching lists...")
        self.running = True
        self.t_start = time.time()
        self.thread = threading.Thread(target=self._thread_main, daemon=True)
        self.thread.start()

    def stop(self):
        self.stop_event.set()
        self.btn_stop.configure(state="disabled")
        self._set_phase("Stopping...")

    def save(self, with_scheme):
        if not self.results:
            messagebox.showinfo("Nothing to save", "There are no working proxies yet.")
            return
        name = FILE_SOCKS5 if with_scheme else FILE_IP_PORT
        path = os.path.join(SCRIPT_DIR, name)
        lines = [("socks5://" + p) if with_scheme else p for p in self.results]
        try:
            with open(path, "w", encoding="utf-8") as fh:
                fh.write("\n".join(lines) + "\n")
        except OSError as exc:
            messagebox.showerror("Save failed", str(exc))
            return
        messagebox.showinfo("Saved", "%d proxies saved to:\n%s" % (len(lines), path))

    def _on_close(self):
        self.stop_event.set()
        self.root.destroy()

    # -- background thread ----------------------------------------------------
    def _log(self, msg):
        self.ui_queue.put(("log", msg))

    def _thread_main(self):
        loop = asyncio.new_event_loop()
        asyncio.set_event_loop(loop)
        try:
            loop.run_until_complete(self._async_main())
        except Exception as exc:
            self._log("Fatal error: %r" % (exc,))
        finally:
            try:
                loop.run_until_complete(loop.shutdown_asyncgens())
            except Exception:
                pass
            loop.close()
            self.ui_queue.put(("done", None))

    async def _async_main(self):
        proxies = await fetch_all_proxies(self._log, self.stop_event)
        if self.stop_event.is_set():
            return
        self._log("Unique proxies after de-duplication: %d" % len(proxies))
        if not proxies:
            self._log("No proxies found. Check your internet connection.")
            return
        random.shuffle(proxies)
        self.state["total"] = len(proxies)
        self.ui_queue.put(("phase", "Checking (%d concurrent, %ds timeout)..." % (CONCURRENCY, TIMEOUT)))
        self.t_start = time.time()
        await scan_proxies(proxies, self.state,
                           lambda p, ping: self.ui_queue.put(("result", (p, ping))),
                           self.stop_event)

    # -- UI polling -----------------------------------------------------------
    def _set_phase(self, text):
        self.phase = text
        self.lbl_phase.configure(text=text)

    def _add_result(self, proxy, ping):
        idx = bisect.bisect_right(self.pings, ping)
        self.pings.insert(idx, ping)
        self.results.insert(idx, proxy)
        self.tree.insert("", idx, values=(proxy, ping))

    def _poll(self):
        finished = False
        try:
            for _ in range(500):
                kind, data = self.ui_queue.get_nowait()
                if kind == "log":
                    self.log_text.configure(state="normal")
                    self.log_text.insert("end", data + "\n")
                    self.log_text.see("end")
                    self.log_text.configure(state="disabled")
                elif kind == "phase":
                    self._set_phase(data)
                elif kind == "result":
                    self._add_result(*data)
                elif kind == "done":
                    finished = True
        except queue.Empty:
            pass

        total, done, working = self.state["total"], self.state["done"], self.state["working"]
        if total:
            self.pbar.configure(value=done * 100.0 / total)
            elapsed = max(time.time() - self.t_start, 0.001)
            self.lbl_stats.configure(
                text="Checked: %d / %d    Working: %d    Speed: %d/s"
                     % (done, total, working, done / elapsed))

        if finished:
            self.running = False
            self.btn_start.configure(state="normal")
            self.btn_stop.configure(state="disabled")
            stopped = self.stop_event.is_set()
            self._set_phase("Stopped" if stopped else "Finished")
            self._log("%s. Working proxies: %d" % ("Stopped" if stopped else "Scan finished", len(self.results)))
            if self.results:
                self.btn_save1.configure(state="normal")
                self.btn_save2.configure(state="normal")
        self.root.after(150, self._poll)


def main():
    root = tk.Tk()
    App(root)
    root.mainloop()


if __name__ == "__main__":
    main()
