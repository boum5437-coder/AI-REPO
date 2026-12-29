#!/usr/bin/env python3
"""
Rewrite PE import descriptor DLL names so that binaries needing Win8+/Win10
APIs or DLLs absent from Windows 7 load our shim DLLs instead.

  KERNEL32.dll              -> w7k32.dll   (AddDllDirectory, CopyFile2, Pss*, ...)
  USER32.dll                -> w7u32.dll   (DPI / pointer APIs)
  dxgi.dll                  -> w7dx.dll    (CreateDXGIFactory2)
  dnsapi.dll                -> w7dns.dll   (DnsQueryEx, ...)
  iphlpapi.dll              -> w7iphl.dll  (GetIfTable2Ex, if_nametoindex, ...)
  UIAutomationCore.dll      -> w7uia.dll   (UiaRaiseNotificationEvent)
"""
import os, sys, struct

# (original dll name lower) -> shim file name
RENAME = {
    'kernel32.dll': 'w7k32.dll',
    'user32.dll': 'w7u32.dll',
    'dxgi.dll': 'w7dx.dll',
    'dnsapi.dll': 'w7dns.dll',
    'iphlpapi.dll': 'w7iphl.dll',
    'uiautomationcore.dll': 'w7uia.dll',
}
# only these binaries are switched to the shims (they use Win8+ exports)
APPLY = {
    'kernel32.dll': {'python312.dll', 'qt6core.dll', 'qt6pdf.dll', 'qt6gui.dll', 'qt6widgets.dll'},
    'user32.dll': {'qt6core.dll', 'qt6gui.dll', 'qt6widgets.dll',
                   'qwindows.dll', 'qdirect2d.dll'},
    'dxgi.dll': {'qt6gui.dll'},
    'dnsapi.dll': {'qt6network.dll'},
    'iphlpapi.dll': {'_socket.pyd', '_psutil_windows.pyd', 'qt6network.dll'},
    'uiautomationcore.dll': {'qwindows.dll', 'qdirect2d.dll'},
}


def rva_to_off(pe, rva):
    for s in pe.sections:
        va, vs, raw, rsz = s.VirtualAddress, s.Misc_VirtualSize, s.PointerToRawData, s.SizeOfRawData
        if va <= rva < va + max(vs, rsz):
            return raw + (rva - va)
    return None


def patch_file(path, fname):
    data = bytearray(open(path, 'rb').read())
    if data[:2] != b'MZ':
        return 0
    e = struct.unpack_from('<I', data, 0x3c)[0]
    if data[e:e+4] != b'PE\0\0':
        return 0
    nsec = struct.unpack_from('<H', data, e + 6)[0]
    optsz = struct.unpack_from('<H', data, e + 20)[0]
    opt = e + 24
    magic = struct.unpack_from('<H', data, opt)[0]
    dd = opt + (0x70 if magic == 0x20b else 0x60)
    imp_rva, imp_sz = struct.unpack_from('<II', data, dd + 8)
    if not imp_rva:
        return 0
    secs = []
    so = opt + optsz
    for i in range(nsec):
        vs, va, rsz, raw = struct.unpack_from('<IIII', data, so + 8)
        secs.append((va, vs, raw, rsz))
        so += 40

    def off_of(rva):
        for va, vs, raw, rsz in secs:
            if va <= rva < va + max(vs, rsz):
                return raw + (rva - va)
        return None

    changed = 0
    o = off_of(imp_rva)
    if o is None:
        return 0
    while True:
        ilt, ts, fc, name_rva, iat = struct.unpack_from('<IIIII', data, o)
        if name_rva == 0:
            break
        no = off_of(name_rva)
        if no is None:
            break
        end = data.index(b'\0', no)
        cur = data[no:end].decode('latin1')
        low = cur.lower()
        if low in RENAME and fname.lower() in APPLY[low]:
            new = RENAME[low].encode('ascii')
            old_len = end - no
            if len(new) + 1 <= old_len + 1:
                data[no:no + len(new)] = new
                for k in range(no + len(new), end):
                    data[k] = 0
                changed += 1
        o += 20
    if changed:
        open(path, 'wb').write(bytes(data))
    return changed


def main(src_dir):
    n = 0
    for root, dirs, files in os.walk(src_dir):
        for f in files:
            if f.lower().endswith(('.dll', '.pyd', '.exe')):
                p = os.path.join(root, f)
                c = patch_file(p, f)
                if c:
                    print('patched', os.path.relpath(p, src_dir), c)
                    n += 1
    print('files patched:', n)


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'build/app')
