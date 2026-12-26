using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AndroidBooster;

// Spyware / adware scanning and removal. Everything except uninstall and file deletion is journaled.
public partial class Phone
{
	private delegate void Rule(bool on, int points, string text);

	private delegate void Note(string package, int level, string reason);

	private const string OverlayOp = "SYSTEM_ALERT_WINDOW";

	private static readonly Regex ApkPath = new Regex("^/[A-Za-z0-9_./~=+\\-]+\\.apk$");

	private static readonly Regex Component = new Regex("^[A-Za-z0-9_.$]+/[A-Za-z0-9_.$]+$");

	private static readonly string[] Stores = new string[9]
	{
		"com.android.vending", "com.sec.android.app.samsungapps", "com.huawei.appmarket", "com.xiaomi.mipicks", "com.xiaomi.market",
		"com.heytap.market", "com.oppo.market", "com.vivo.appstore", "com.amazon.venezia"
	};

	private Dictionary<string, bool> SecureComponents(string key)
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		foreach (string part in adb.Get("settings get secure " + key).Split(':'))
		{
			if (Component.IsMatch(part.Trim()))
			{
				result[part.Trim()] = true;
			}
		}
		return result;
	}

	private static Dictionary<string, bool> PackagesOf(Dictionary<string, bool> components)
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		foreach (string c in components.Keys)
		{
			result[c.Substring(0, c.IndexOf('/'))] = true;
		}
		return result;
	}

	public Dictionary<string, bool> DeviceAdmins()
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		bool inside = false;
		foreach (string line in adb.Get("dumpsys device_policy").Split('\n'))
		{
			if (line.Contains("Enabled Device Admins"))
			{
				inside = true;
				continue;
			}
			// An admin entry is "    package/class:" and its details are indented further.
			Match m = Regex.Match(line, "^\\s{2,6}([A-Za-z0-9_.]+)/[A-Za-z0-9_.$]+:\\s*$");
			if (inside && m.Success)
			{
				result[m.Groups[1].Value] = true;
			}
		}
		return result;
	}

	private Dictionary<string, bool> LauncherIcons()
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		string output = adb.Get("cmd package query-activities --brief -a android.intent.action.MAIN -c android.intent.category.LAUNCHER");
		foreach (Match m in Regex.Matches(output, "(?m)^\\s*([A-Za-z0-9_.]+)/"))
		{
			result[m.Groups[1].Value] = true;
		}
		return result;
	}

	private string ApkOf(string package)
	{
		foreach (string line in adb.Get("pm path " + package).Split('\n'))
		{
			string path = line.StartsWith("package:") ? line.Substring(8).Trim() : string.Empty;
			// Split APKs are listed too; the base one identifies the app.
			if (ApkPath.IsMatch(path))
			{
				return path;
			}
		}
		return string.Empty;
	}

	private string Sha256(string path)
	{
		Match m = Regex.Match(adb.Shell("sha256sum '" + path + "'", 300000).Output, "(?m)^([0-9a-f]{64})\\s");
		return m.Success ? m.Groups[1].Value : string.Empty;
	}

	// virus = true: known signatures + spyware behaviour. false: ads and hidden apps.
	public List<Finding> Scan(Signatures signatures, bool virus, ICollection<string> trusted, out int checkedApps, out int unread)
	{
		Dictionary<string, bool> all = List("-u");
		foreach (string key in List(string.Empty).Keys)
		{
			all[key] = true;
		}
		if (all.Count == 0)
		{
			throw new InvalidOperationException("تعذر قراءة قائمة التطبيقات من الهاتف.");
		}
		Dictionary<string, bool> user = List("-3");
		Dictionary<string, bool> disabled = List("-d");
		Dictionary<string, bool> icons = LauncherIcons();
		Dictionary<string, bool> admins = DeviceAdmins();
		Dictionary<string, bool> access = PackagesOf(SecureComponents("enabled_accessibility_services"));
		Dictionary<string, bool> listeners = PackagesOf(SecureComponents("enabled_notification_listeners"));
		List<Finding> result = new List<Finding>();
		checkedApps = 0;
		unread = 0;
		List<string> names = new List<string>(all.Keys);
		names.Sort(string.CompareOrdinal);
		foreach (string package in names)
		{
			Finding f = new Finding();
			f.Package = package;
			f.System = !user.ContainsKey(package);
			f.Disabled = disabled.ContainsKey(package);
			string family;
			if (virus && signatures.Packages.TryGetValue(package, out family))
			{
				// Some spyware borrows system-like names, so a preinstalled match is only a hint.
				f.Add(f.System ? Finding.Review : Finding.Danger, "اسم الحزمة مطابق لبرنامج تجسس معروف: " + family + (f.System ? " (مثبت مع النظام، قد يكون تشابه أسماء)" : string.Empty));
			}
			if (!virus && all.ContainsKey(package) && signatures.Ads.TryGetValue(package, out family))
			{
				f.Add(Finding.Suspicious, "تطبيق إعلانات أو تتبع معروف: " + family);
			}
			if (!f.System)
			{
				checkedApps++;
				if (checkedApps % 10 == 0)
				{
					log("تم فحص " + checkedApps + " من " + user.Count + "...");
				}
				if (virus)
				{
					string path = ApkOf(package);
					f.Hash = path.Length > 0 ? Sha256(path) : string.Empty;
					if (f.Hash.Length == 0)
					{
						unread++;
					}
					else if (signatures.Hashes.TryGetValue(f.Hash, out family))
					{
						f.Add(Finding.Danger, "بصمة الملف مطابقة لعينة خبيثة معروفة: " + family);
					}
				}
				Judge(f, virus, trusted.Contains(package), !icons.ContainsKey(package), admins.ContainsKey(package), access.ContainsKey(package), listeners.ContainsKey(package));
			}
			if (f.Level > 0)
			{
				result.Add(f);
			}
		}
		if (virus)
		{
			ScanFiles(signatures, result);
		}
		result.Sort((Finding x, Finding y) => y.Level != x.Level ? y.Level.CompareTo(x.Level) : string.CompareOrdinal(x.Package, y.Package));
		return result;
	}

	// Behaviour indicators. These are reasons to look at an app, not proof that it is malicious.
	private void Judge(Finding f, bool virus, bool trusted, bool hidden, bool admin, bool accessibility, bool listener)
	{
		string dump = adb.Get("dumpsys package " + f.Package);
		Match m = Regex.Match(dump, "installerPackageName=(\\S+)");
		bool fromStore = m.Success && Array.IndexOf(Stores, m.Groups[1].Value) >= 0;
		if (trusted && fromStore)
		{
			return;
		}
		bool overlay = dump.Contains("android.permission." + OverlayOp) && OpMode(f.Package, OverlayOp) == "allow";
		bool boot = dump.Contains("android.permission.RECEIVE_BOOT_COMPLETED");
		bool sms = Regex.IsMatch(dump, "android\\.permission\\.(READ_SMS|RECEIVE_SMS): granted=true");
		bool installs = dump.Contains("android.permission.REQUEST_INSTALL_PACKAGES");
		List<string> why = new List<string>();
		int score = 0;
		Rule rule = delegate(bool on, int points, string text)
		{
			if (on)
			{
				score += points;
				why.Add(text);
			}
		};
		rule(hidden, 3, "مخفي: لا توجد له أيقونة في قائمة التطبيقات");
		rule(!fromStore, 1, "ليس من متجر رسمي معروف");
		if (virus)
		{
			rule(accessibility, 3, "يملك خدمة إمكانية الوصول (يقرأ الشاشة ويضغط بدلا عنك)");
			rule(admin, 2, "مسؤول جهاز (يقاوم الحذف)");
			rule(sms, 2, "يقرأ رسائل SMS");
			rule(listener, 1, "يقرأ الإشعارات");
		}
		else
		{
			rule(overlay, 3, "يظهر فوق التطبيقات الأخرى (طريقة الإعلانات المفاجئة)");
			rule(boot, 1, "يشتغل عند تشغيل الهاتف");
			rule(installs, 1, "يستطيع طلب تثبيت تطبيقات أخرى");
			rule(accessibility, 2, "يملك خدمة إمكانية الوصول");
		}
		// Store apps need stronger evidence; one weak sign alone is never reported.
		if (score < 3)
		{
			return;
		}
		int level = score >= 5 ? Finding.Suspicious : Finding.Review;
		foreach (string text in why)
		{
			f.Add(level, text);
		}
	}

	private void ScanFiles(Signatures signatures, List<Finding> result)
	{
		string output = adb.Shell("find /sdcard/ -iname '*.apk' -type f -exec sha256sum {} + 2>/dev/null", 600000).Output;
		foreach (Match m in Regex.Matches(output, "(?m)^([0-9a-f]{64})\\s+(/sdcard/.+)$"))
		{
			string family;
			if (signatures.Hashes.TryGetValue(m.Groups[1].Value, out family))
			{
				Finding f = new Finding();
				f.Hash = m.Groups[1].Value;
				f.FilePath = m.Groups[2].Value.Trim();
				f.Add(Finding.Danger, "ملف تثبيت خبيث معروف: " + family);
				result.Add(f);
			}
		}
	}

	// Run while an advert is on screen: who owns the front screen and the floating windows?
	public List<Finding> WhoIsShowing()
	{
		Dictionary<string, bool> user = List("-3");
		Dictionary<string, Finding> found = new Dictionary<string, Finding>();
		List<Finding> result = new List<Finding>();
		Note note = delegate(string package, int level, string reason)
		{
			Finding f;
			if (!found.TryGetValue(package, out f))
			{
				f = new Finding();
				f.Package = package;
				f.System = !user.ContainsKey(package);
				found[package] = f;
				result.Add(f);
			}
			if (!f.Reasons.Contains(reason))
			{
				f.Add(level, reason);
			}
		};
		foreach (Match m in Regex.Matches(adb.Get("dumpsys window windows"), "package=([A-Za-z0-9_.]+) appop=" + OverlayOp))
		{
			string package = m.Groups[1].Value;
			note(package, user.ContainsKey(package) ? Finding.Suspicious : Finding.Review, "له نافذة عائمة على الشاشة الآن");
		}
		Match front = Regex.Match(adb.Get("dumpsys activity activities"), "(?:mResumedActivity|topResumedActivity)[:=]\\s*ActivityRecord\\{\\S+ \\S+ ([A-Za-z0-9_.]+)/");
		if (front.Success)
		{
			note(front.Groups[1].Value, Finding.Review, "هو صاحب الشاشة الظاهرة الآن");
		}
		return result;
	}

	// Third-party apps may be disabled even if they made themselves launcher or keyboard.
	private Dictionary<string, bool> CoreOnly()
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		foreach (string key in Core)
		{
			result[key] = true;
		}
		foreach (string key in neverDisable)
		{
			result[key] = true;
		}
		return result;
	}

	private bool IsUserApp(string package)
	{
		return List("-3 " + package).ContainsKey(package) && !CoreOnly().ContainsKey(package);
	}

	private void DropComponents(string package, string key, string kind)
	{
		Dictionary<string, bool> current = SecureComponents(key);
		foreach (string c in new List<string>(current.Keys))
		{
			if (!c.StartsWith(package + "/"))
			{
				continue;
			}
			journal.Add(kind + "|" + package + "|" + c);
			SetComponent(key, c, false);
			bool gone = !SecureComponents(key).ContainsKey(c);
			if (!gone)
			{
				journal.Remove(kind + "|" + package + "|" + c);
			}
			log((gone ? "تم سحب الصلاحية الخاصة من " : "تعذر سحب الصلاحية الخاصة من ") + package);
		}
	}

	private void SetComponent(string key, string component, bool on)
	{
		if (key == "enabled_notification_listeners")
		{
			adb.Shell("cmd notification " + (on ? "allow_listener" : "disallow_listener") + " '" + component + "'", 30000);
			return;
		}
		Dictionary<string, bool> set = SecureComponents(key);
		if (on)
		{
			set[component] = true;
		}
		else
		{
			set.Remove(component);
		}
		if (set.Count == 0)
		{
			adb.Shell("settings delete secure " + key, 30000);
		}
		else
		{
			adb.Shell("settings put secure " + key + " '" + string.Join(":", new List<string>(set.Keys).ToArray()) + "'", 30000);
		}
		if (on)
		{
			adb.Shell("settings put secure accessibility_enabled 1", 30000);
		}
	}

	private bool DenyOp(string package, string op)
	{
		string previous = OpMode(package, op);
		if (previous == "ignore")
		{
			return true;
		}
		string entry = "R|" + package + "|" + op + "|" + previous;
		journal.Add(entry);
		adb.Shell("cmd appops set " + package + " " + op + " ignore", 30000);
		if (OpMode(package, op) == "ignore")
		{
			return true;
		}
		journal.Remove(entry);
		return false;
	}

	// Only Android 13+ lets the computer withdraw notifications (as a runtime permission).
	private bool RevokeNotifications(string package)
	{
		const string Granted = "android.permission.POST_NOTIFICATIONS: granted=true";
		if (Sdk < 33)
		{
			return false;
		}
		if (!adb.Get("dumpsys package " + package).Contains(Granted))
		{
			return true;
		}
		journal.Add("P|" + package);
		adb.Shell("pm revoke " + package + " android.permission.POST_NOTIFICATIONS", 30000);
		if (!adb.Get("dumpsys package " + package).Contains(Granted))
		{
			return true;
		}
		journal.Remove("P|" + package);
		return false;
	}

	// Takes away the means of advertising without removing the app.
	public bool BlockAds(string package)
	{
		Check(package);
		if (!IsUserApp(package))
		{
			log("تطبيق نظام أو محمي، لم يتغير: " + package);
			return false;
		}
		bool overlay = DenyOp(package, OverlayOp);
		bool notify = RevokeNotifications(package);
		DropComponents(package, "enabled_accessibility_services", "A");
		adb.Shell("am force-stop " + package, 30000);
		log(package + ": النوافذ العائمة " + (overlay ? "ممنوعة" : "لم يمنعها الهاتف"));
		log(notify ? package + ": الإشعارات ممنوعة" : package + ": أوقف إشعاراته من الهاتف (زر \"إعدادات التطبيق\" ثم الإشعارات).");
		return overlay;
	}

	public bool Quarantine(string package)
	{
		Check(package);
		if (!IsUserApp(package))
		{
			return Disable(package, ProtectedPackages());
		}
		DropComponents(package, "enabled_accessibility_services", "A");
		DropComponents(package, "enabled_notification_listeners", "N");
		adb.Shell("am force-stop " + package, 30000);
		bool done = Disable(package, CoreOnly());
		if (!done && DeviceAdmins().ContainsKey(package))
		{
			log("هذا التطبيق مسؤول جهاز. ألغ تفعيله من الهاتف (زر \"مسؤولو الجهاز\") ثم أعد المحاولة: " + package);
		}
		return done;
	}

	public bool Uninstall(string package)
	{
		Check(package);
		if (!IsUserApp(package))
		{
			log("تطبيق نظام أو محمي، لا يحذف. استعمل التعطيل: " + package);
			return false;
		}
		if (DeviceAdmins().ContainsKey(package))
		{
			log("هذا التطبيق مسؤول جهاز. ألغ تفعيله من الهاتف (زر \"مسؤولو الجهاز\") ثم أعد المحاولة: " + package);
			return false;
		}
		DropComponents(package, "enabled_accessibility_services", "A");
		AdbResult r = adb.Shell("pm uninstall --user 0 " + package, 120000);
		if (Has(string.Empty, package))
		{
			log("تعذر حذف " + package + ": " + r.Output);
			return false;
		}
		foreach (string kind in new string[7] { "D", "B", "R", "A", "N", "K", "P" })
		{
			journal.Forget(kind, package);
		}
		journal.Forget("W", package);
		log("تم حذف " + package);
		return true;
	}

	public bool DeleteFile(string path)
	{
		if (!path.StartsWith("/sdcard/") || path.IndexOfAny(new char[6] { '\'', '"', '\\', '\n', '`', '$' }) >= 0)
		{
			log("اسم الملف فيه رموز خاصة، احذفه من الهاتف: " + path);
			return false;
		}
		adb.Shell("rm -f '" + path + "'", 30000);
		bool gone = adb.Get("ls '" + path + "' 2>/dev/null").Length == 0;
		log((gone ? "تم حذف الملف " : "تعذر حذف الملف ") + path);
		return gone;
	}

	public void OpenAdminSettings()
	{
		adb.Shell("am start -a android.settings.SECURITY_SETTINGS", 30000);
	}

	// Journal kinds written by this file: R (app-op), A (accessibility), N (notification access), P (notification permission).
	private bool UndoSecurity(string[] e)
	{
		if (e.Length == 4 && e[0] == "R" && PackageName.IsMatch(e[1]) && PackageName.IsMatch(e[2]) && PackageName.IsMatch(e[3]))
		{
			adb.Shell("cmd appops set " + e[1] + " " + e[2] + " " + e[3], 30000);
			return OpMode(e[1], e[2]) != "ignore";
		}
		if (e.Length == 2 && e[0] == "P" && PackageName.IsMatch(e[1]))
		{
			adb.Shell("pm grant " + e[1] + " android.permission.POST_NOTIFICATIONS", 30000);
			return adb.Get("dumpsys package " + e[1]).Contains("android.permission.POST_NOTIFICATIONS: granted=true");
		}
		if (e.Length == 3 && (e[0] == "A" || e[0] == "N") && Component.IsMatch(e[2]))
		{
			string key = e[0] == "A" ? "enabled_accessibility_services" : "enabled_notification_listeners";
			SetComponent(key, e[2], true);
			return SecureComponents(key).ContainsKey(e[2]);
		}
		return false;
	}
}
