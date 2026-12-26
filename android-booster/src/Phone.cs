using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AndroidBooster;

public partial class Phone
{
	public static readonly string[] AnimationKeys = new string[3] { "window_animation_scale", "transition_animation_scale", "animator_duration_scale" };

	private static readonly string[] Core = new string[29]
	{
		"android", "com.android.systemui", "com.android.settings", "com.android.phone", "com.android.shell", "com.android.vending", "com.google.android.gms", "com.google.android.gsf", "com.google.android.webview", "com.android.webview",
		"com.android.packageinstaller", "com.google.android.packageinstaller", "com.android.permissioncontroller", "com.google.android.permissioncontroller", "com.android.providers.settings", "com.android.providers.media", "com.android.providers.downloads", "com.android.providers.contacts", "com.android.providers.telephony", "com.android.server.telecom",
		"com.android.bluetooth", "com.android.nfc", "com.android.documentsui", "com.android.externalstorage", "com.android.keychain", "com.android.inputdevices", "com.miui.securitycenter", "com.miui.home", "com.sec.android.app.launcher"
	};

	private static readonly Regex PackageName = new Regex("^[A-Za-z0-9_\\.]+$");

	private static readonly Regex Essential = new Regex("launcher|inputmethod|keyboard|dialer|\\.home", RegexOptions.IgnoreCase);

	private readonly Adb adb;

	private readonly Journal journal;

	private readonly Logger log;

	private int sdk = -1;

	private readonly ICollection<string> neverDisable;

	public Journal Journal => journal;

	public int Sdk
	{
		get
		{
			if (sdk < 0)
			{
				if (!int.TryParse(adb.Get("getprop ro.build.version.sdk"), out var result))
				{
					throw new InvalidOperationException("تعذر قراءة إصدار أندرويد. تأكد من توصيل الهاتف.");
				}
				sdk = result;
			}
			return sdk;
		}
	}

	private string BackgroundOp => (Sdk < 28) ? "RUN_IN_BACKGROUND" : "RUN_ANY_IN_BACKGROUND";

	public Phone(Adb adb, Journal journal, Logger log, ICollection<string> neverDisable)
	{
		this.neverDisable = neverDisable;
		this.adb = adb;
		this.journal = journal;
		this.log = log;
	}

	public DeviceInfo ReadInfo()
	{
		DeviceInfo deviceInfo = new DeviceInfo();
		deviceInfo.Sdk = Sdk;
		deviceInfo.Name = (adb.Get("getprop ro.product.manufacturer") + " " + adb.Get("getprop ro.product.model")).Trim();
		deviceInfo.Android = adb.Get("getprop ro.build.version.release");
		string text = adb.Get("cat /proc/meminfo");
		deviceInfo.RamTotalGb = (double)Kb(text, "MemTotal:\\s+(\\d+)") / 1048576.0;
		long num = Kb(text, "MemAvailable:\\s+(\\d+)");
		if (num == 0)
		{
			num = Kb(text, "MemFree:\\s+(\\d+)") + Kb(text, "\\nCached:\\s+(\\d+)");
		}
		deviceInfo.RamFreeGb = (double)num / 1048576.0;
		ReadDisk(out deviceInfo.DiskTotalGb, out deviceInfo.DiskFreeGb);
		string text2 = adb.Get("dumpsys battery");
		deviceInfo.BatteryTemp = (double)Kb(text2, "temperature:\\s+(\\d+)") / 10.0;
		deviceInfo.BatteryHealth = (int)Kb(text2, "health:\\s+(\\d+)");
		deviceInfo.TopMemory = ParseTopMemory(adb.Shell("dumpsys -t 120 meminfo", 150000).Output, 8);
		if (deviceInfo.TopMemory.Count == 0)
		{
			deviceInfo.TopMemory = ParseTopMemory(adb.Shell("dumpsys meminfo", 150000).Output, 8);
		}
		return deviceInfo;
	}

	public static List<string> Advice(DeviceInfo d)
	{
		List<string> list = new List<string>();
		if (d.DiskTotalGb > 0.0 && d.DiskFreeGb / d.DiskTotalGb < 0.15)
		{
			list.Add("التخزين شبه ممتلئ، وهذا من أكبر أسباب البطء والتعليق. انقل الصور والفيديوهات إلى الحاسوب واحذف ما لا تحتاجه.");
		}
		if (d.RamTotalGb > 0.0 && d.RamTotalGb < 3.2)
		{
			list.Add("ذاكرة RAM صغيرة. قل\u0651ل التطبيقات المثبتة واستعمل النسخ الخفيفة (Lite). لا يمكن لأي برنامج زيادتها.");
		}
		if (d.BatteryTemp >= 40.0)
		{
			list.Add("البطارية ساخنة، والحرارة تجعل المعالج يبطئ. اترك الهاتف يبرد بعيدا\u064b عن الشاحن والشمس.");
		}
		if (d.BatteryHealth > 2)
		{
			list.Add("أندرويد يبل\u0651غ أن البطارية ليست بحالة جيدة، وقد تسبب البطء أو الإطفاء المفاجئ.");
		}
		if (d.Sdk < 26)
		{
			list.Add("إصدار أندرويد قديم، وبعض التحسينات لن تعمل عليه.");
		}
		if (list.Count == 0)
		{
			list.Add("لا توجد مشكلة واضحة في التخزين أو الذاكرة أو الحرارة.");
		}
		return list;
	}

	public void ReadDisk(out double totalGb, out double freeGb)
	{
		totalGb = (freeGb = 0.0);
		Match match = Regex.Match(adb.Get("df /data"), "\\s(\\d+)\\s+(\\d+)\\s+(\\d+)\\s+\\d+%");
		if (match.Success)
		{
			totalGb = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) / 1048576.0;
			freeGb = double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture) / 1048576.0;
		}
	}

	private static long Kb(string text, string pattern)
	{
		Match match = Regex.Match(text, pattern);
		return (!match.Success) ? 0 : long.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
	}

	public static List<string> ParseTopMemory(string dump, int count)
	{
		List<string> list = new List<string>();
		bool flag = false;
		string[] array = dump.Split(new char[1] { '\n' });
		foreach (string text in array)
		{
			if (text.StartsWith("Total PSS by process"))
			{
				flag = true;
			}
			else if (flag)
			{
				Match match = Regex.Match(text, "^\\s*([\\d,]+)\\s*[Kk]B?:\\s+(\\S+)");
				if (!match.Success)
				{
					break;
				}
				long num = long.Parse(match.Groups[1].Value.Replace(",", string.Empty), CultureInfo.InvariantCulture);
				list.Add(num / 1024 + " MB   " + match.Groups[2].Value);
				if (list.Count == count)
				{
					break;
				}
			}
		}
		return list;
	}

	private Dictionary<string, bool> List(string flags)
	{
		AdbResult adbResult = adb.Shell("pm list packages --user 0 " + flags, 60000);
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		string[] array = adbResult.Output.Split(new char[1] { '\n' });
		foreach (string text in array)
		{
			if (text.StartsWith("package:"))
			{
				string text2 = text.Substring(8).Trim();
				if (PackageName.IsMatch(text2))
				{
					dictionary[text2] = true;
				}
			}
		}
		return dictionary;
	}

	public Dictionary<string, bool> ProtectedPackages()
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		string[] core = Core;
		foreach (string key in core)
		{
			dictionary[key] = true;
		}
		foreach (string item in neverDisable)
		{
			dictionary[item] = true;
		}
		string[] array = new string[6] { "cmd package query-activities --brief -a android.intent.action.MAIN -c android.intent.category.HOME", "settings get secure default_input_method", "settings get secure enabled_input_methods", "settings get secure sms_default_application", "settings get secure dialer_default_application", "cmd telecom get-default-dialer" };
		string[] array2 = array;
		foreach (string command in array2)
		{
			string[] array3 = adb.Get(command).Split('\n', ':', ';', ' ');
			foreach (string text in array3)
			{
				string text2 = text.Split(new char[1] { '/' })[0].Trim();
				if (text2.IndexOf('.') > 0 && PackageName.IsMatch(text2))
				{
					dictionary[text2] = true;
				}
			}
		}
		return dictionary;
	}

	public List<AppEntry> Apps()
	{
		Dictionary<string, bool> dictionary = List(string.Empty);
		if (dictionary.Count == 0)
		{
			throw new InvalidOperationException("تعذر قراءة قائمة التطبيقات من الهاتف.");
		}
		Dictionary<string, bool> dictionary2 = List("-u");
		Dictionary<string, bool> dictionary3 = List("-s -u");
		Dictionary<string, bool> dictionary4 = List("-d");
		Dictionary<string, bool> dictionary5 = ProtectedPackages();
		foreach (string key in dictionary.Keys)
		{
			dictionary2[key] = true;
		}
		List<AppEntry> list = new List<AppEntry>();
		foreach (string key2 in dictionary2.Keys)
		{
			AppEntry appEntry = new AppEntry();
			appEntry.Package = key2;
			appEntry.System = dictionary3.ContainsKey(key2);
			appEntry.Removed = !dictionary.ContainsKey(key2);
			appEntry.Disabled = dictionary4.ContainsKey(key2);
			appEntry.Protected = dictionary5.ContainsKey(key2);
			list.Add(appEntry);
		}
		list.Sort((AppEntry x, AppEntry y) => string.CompareOrdinal(x.Package, y.Package));
		return list;
	}

	private bool Has(string flags, string package)
	{
		return List(flags + " " + package).ContainsKey(package);
	}

	private static void Check(string package)
	{
		if (!PackageName.IsMatch(package))
		{
			throw new ArgumentException("اسم حزمة غير صالح: " + package);
		}
	}

	public bool Disable(string package, Dictionary<string, bool> guarded)
	{
		Check(package);
		if (guarded.ContainsKey(package) || (Sdk < 24 && Essential.IsMatch(package)))
		{
			log("محمي، لن يتم تعطيله: " + package);
			return false;
		}
		if (!Has(string.Empty, package))
		{
			log("غير مثبت: " + package);
			return false;
		}
		if (Has("-d", package))
		{
			log("معط\u0651ل مسبقا\u064b: " + package);
			return false;
		}
		string entry = "D|" + package;
		journal.Add(entry);
		adb.Shell("pm disable-user --user 0 " + package, 60000);
		if (Has("-d", package))
		{
			log("تم تعطيل " + package);
			return true;
		}
		journal.Remove(entry);
		if (Sdk >= 26 && Has("-s", package))
		{
			entry = "U|" + package;
			journal.Add(entry);
			AdbResult adbResult = adb.Shell("pm uninstall -k --user 0 " + package, 60000);
			if (!Has(string.Empty, package))
			{
				log("تمت إزالة (للمستخدم فقط) " + package);
				return true;
			}
			journal.Remove(entry);
			log("رفض الهاتف تعطيل " + package + ": " + adbResult.Output);
			return false;
		}
		log("رفض الهاتف تعطيل " + package);
		return false;
	}

	public bool Enable(string package)
	{
		Check(package);
		if (!Has(string.Empty, package))
		{
			adb.Shell("cmd package install-existing --user 0 " + package, 60000);
			if (!Has(string.Empty, package))
			{
				log("تعذرت استعادة " + package);
				return false;
			}
		}
		if (Has("-d", package))
		{
			adb.Shell("pm enable " + package, 60000);
			if (Has("-d", package))
			{
				log("تعذر تفعيل " + package);
				return false;
			}
		}
		journal.Forget("D", package);
		journal.Forget("U", package);
		log("تم تفعيل " + package);
		return true;
	}

	private string OpMode(string package, string op)
	{
		Match match = Regex.Match(adb.Get("cmd appops get " + package + " " + op), op + "\\)?:\\s*(\\w+)");
		return (!match.Success) ? "default" : match.Groups[1].Value;
	}

	public bool RestrictBackground(string package, Dictionary<string, bool> guarded)
	{
		Check(package);
		if (Sdk < 26)
		{
			log("تقييد الخلفية يحتاج أندرويد 8 أو أحدث.");
			return false;
		}
		if (guarded.ContainsKey(package))
		{
			log("محمي، لن يتم تقييده: " + package);
			return false;
		}
		string backgroundOp = BackgroundOp;
		string text = OpMode(package, backgroundOp);
		if (text == "ignore")
		{
			log("مقي\u0651د مسبقا\u064b: " + package);
			return false;
		}
		string entry = "B|" + package + "|" + backgroundOp + "|" + text;
		journal.Add(entry);
		adb.Shell("cmd appops set " + package + " " + backgroundOp + " ignore", 30000);
		if (OpMode(package, backgroundOp) == "ignore")
		{
			log("تم تقييد الخلفية: " + package);
			return true;
		}
		journal.Remove(entry);
		log("تعذر تقييد " + package);
		return false;
	}

	public bool AllowBackground(string package)
	{
		Check(package);
		if (Sdk < 26)
		{
			return false;
		}
		// Also lifts the extra restrictions added by "stop auto-start".
		RestorePackage(package, true);
		string backgroundOp = BackgroundOp;
		adb.Shell("cmd appops set " + package + " " + backgroundOp + " allow", 30000);
		if (OpMode(package, backgroundOp) == "ignore")
		{
			log("تعذر السماح لـ " + package);
			return false;
		}
		journal.Forget("B", package);
		log("س\u064fمح بالعمل في الخلفية: " + package);
		return true;
	}

	private bool PutSetting(string key, string value)
	{
		if (value == "null")
		{
			adb.Shell("settings delete global " + key, 30000);
		}
		else
		{
			adb.Shell("settings put global " + key + " " + value, 30000);
		}
		return adb.Get("settings get global " + key) == value;
	}

	public bool SetAnimations(string scale)
	{
		bool flag = true;
		string[] animationKeys = AnimationKeys;
		foreach (string text in animationKeys)
		{
			string text2 = adb.Get("settings get global " + text);
			if (text2 != "null" && !Regex.IsMatch(text2, "^\\d+(\\.\\d+)?$"))
			{
				flag = false;
			}
			else if (!(text2 != "null") || !(double.Parse(text2, CultureInfo.InvariantCulture) <= double.Parse(scale, CultureInfo.InvariantCulture)))
			{
				journal.Add("S|" + text + "|" + text2);
				if (!PutSetting(text, scale))
				{
					flag = false;
				}
			}
		}
		log((!flag) ? "الهاتف رفض تغيير الحركات. في هواتف شاومي فع\u0651ل (تصحيح USB - إعدادات الأمان)." : ("تم ضبط سرعة الحركات على \u200e" + scale + "x"));
		return flag;
	}

	public void TrimCaches()
	{
		ReadDisk(out var totalGb, out var freeGb);
		AdbResult adbResult = adb.Shell("pm trim-caches 999G", 600000);
		ReadDisk(out totalGb, out var freeGb2);
		if (!adbResult.Ok)
		{
			log("تعذر مسح الملفات المؤقتة: " + adbResult.Output);
		}
		else
		{
			log($"تم مسح الملفات المؤقتة. تحررت {Math.Max(0.0, freeGb2 - freeGb) * 1024.0:0} ميجابايت");
		}
	}

	public void Compile()
	{
		if (Sdk < 24)
		{
			log("تحسين ART يحتاج أندرويد 7 أو أحدث.");
			return;
		}
		log("جار\u064d تحسين التطبيقات (ART). قد يستغرق من 5 إلى 30 دقيقة، لا تفصل الهاتف...");
		AdbResult adbResult = adb.Shell("cmd package compile -m speed-profile -a", 3600000);
		if (adbResult.TimedOut)
		{
			log("استغرق التحسين وقتا\u064b طويلا\u064b جدا\u064b وتم إيقاف الانتظار.");
		}
		else if (adbResult.Ok && !adbResult.Output.Contains("Failure"))
		{
			log("اكتمل تحسين التطبيقات.");
		}
		else
		{
			log("اكتمل التحسين مع أخطاء في بعض التطبيقات: " + Tail(adbResult.Output, 300));
		}
	}

	private static string Tail(string s, int n)
	{
		return (s.Length > n) ? s.Substring(s.Length - n) : s;
	}

	public int UndoAll()
	{
		int num = 0;
		string[] entries = journal.Entries;
		for (int num2 = entries.Length - 1; num2 >= 0; num2--)
		{
			string[] array = entries[num2].Split(new char[1] { '|' });
			bool flag = false;
			if (array[0] == "S" && array.Length == 3 && Array.IndexOf(AnimationKeys, array[1]) >= 0 && Regex.IsMatch(array[2], "^(null|\\d+(\\.\\d+)?)$"))
			{
				flag = PutSetting(array[1], array[2]);
				if (flag)
				{
					log("أ\u064fعيد " + array[1] + " إلى " + ((!(array[2] == "null")) ? array[2] : "الافتراضي"));
				}
			}
			else if ((array[0] == "D" || array[0] == "U") && array.Length == 2)
			{
				flag = Enable(array[1]);
			}
			else if (array[0] == "B" && array.Length == 4 && PackageName.IsMatch(array[1]) && PackageName.IsMatch(array[2]) && PackageName.IsMatch(array[3]))
			{
				adb.Shell("cmd appops set " + array[1] + " " + array[2] + " " + array[3], 30000);
				flag = OpMode(array[1], array[2]) != "ignore";
				if (flag)
				{
					log("أ\u064fلغي تقييد الخلفية: " + array[1]);
				}
			}
			else if ((array[0] == "W" && array.Length == 2) || (array[0] == "K" && array.Length == 3))
			{
				flag = UndoBattery(array);
			}
			else
			{
				flag = UndoSecurity(array);
			}
			if (flag)
			{
				journal.Remove(entries[num2]);
			}
			else
			{
				num++;
				log("تعذرت استعادة: " + entries[num2]);
			}
		}
		return num;
	}

	public void Reboot()
	{
		adb.Exec("-s " + adb.Serial + " reboot", 30000);
	}
}
