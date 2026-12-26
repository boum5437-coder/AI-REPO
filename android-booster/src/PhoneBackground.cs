using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AndroidBooster;

// Auto-start blocking and battery optimisation. Every change is journaled so it can be undone.
public partial class Phone
{
	// Xiaomi's private "autostart" app-op. Other vendors expose nothing comparable over adb.
	private const string MiuiAutoStartOp = "10008";

	private bool IsXiaomi()
	{
		string maker = adb.Get("getprop ro.product.manufacturer").ToLowerInvariant();
		return maker.Contains("xiaomi") || maker.Contains("redmi") || maker.Contains("poco");
	}

	private bool IgnoreOp(string package, string op)
	{
		string previous = OpMode(package, op);
		if (previous == "ignore")
		{
			return true;
		}
		string entry = "B|" + package + "|" + op + "|" + previous;
		journal.Add(entry);
		adb.Shell("cmd appops set " + package + " " + op + " ignore", 30000);
		if (OpMode(package, op) == "ignore")
		{
			return true;
		}
		journal.Remove(entry);
		return false;
	}

	public bool StopAutoStart(string package, Dictionary<string, bool> guarded)
	{
		Check(package);
		if (Sdk < 26)
		{
			log("إيقاف التشغيل التلقائي يحتاج أندرويد 8 أو أحدث.");
			return false;
		}
		if (guarded.ContainsKey(package))
		{
			log("محمي، لن يتم تقييده: " + package);
			return false;
		}
		bool ok = IgnoreOp(package, "RUN_IN_BACKGROUND");
		if (Sdk >= 28)
		{
			ok = IgnoreOp(package, "RUN_ANY_IN_BACKGROUND") && ok;
		}
		if (!ok)
		{
			log("رفض الهاتف تقييد " + package);
			return false;
		}
		if (IsXiaomi() && !IgnoreOp(package, MiuiAutoStartOp))
		{
			log("أطفئ \"التشغيل التلقائي\" يدويا\u064b لهذا التطبيق: " + package);
		}
		adb.Shell("am force-stop " + package, 30000);
		log("تم إيقاف التشغيل التلقائي والعمل بالخلفية: " + package);
		return true;
	}

	// Packages on the user's "not optimised" (Doze exempt) list.
	public Dictionary<string, bool> BatteryExempt()
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		foreach (Match m in Regex.Matches(adb.Get("dumpsys deviceidle whitelist"), "(?m)^user,([A-Za-z0-9_.]+),"))
		{
			result[m.Groups[1].Value] = true;
		}
		return result;
	}

	private int Bucket(string package)
	{
		int value;
		return int.TryParse(adb.Get("am get-standby-bucket " + package).Trim(), out value) ? value : -1;
	}

	public bool OptimizeBattery(string package, Dictionary<string, bool> guarded)
	{
		Check(package);
		if (Sdk < 28)
		{
			log("تحسين البطارية من الحاسوب يحتاج أندرويد 9 أو أحدث.");
			return false;
		}
		if (guarded.ContainsKey(package))
		{
			log("محمي، لن يتم تغييره: " + package);
			return false;
		}
		if (BatteryExempt().ContainsKey(package))
		{
			string entry = "W|" + package;
			journal.Add(entry);
			adb.Shell("dumpsys deviceidle whitelist -" + package, 30000);
			if (BatteryExempt().ContainsKey(package))
			{
				journal.Remove(entry);
				log("تعذر إلغاء استثناء البطارية: " + package);
				return false;
			}
		}
		int previous = Bucket(package);
		if (previous < 0)
		{
			log("تعذرت قراءة حالة البطارية: " + package);
			return false;
		}
		// 40 = rare, 45 = restricted: never loosen an already stricter state.
		if (previous < 40)
		{
			string entry = "K|" + package + "|" + previous;
			journal.Add(entry);
			adb.Shell("am set-standby-bucket " + package + " rare", 30000);
			if (Bucket(package) < 40)
			{
				journal.Remove(entry);
				log("رفض الهاتف تجميد " + package);
				return false;
			}
		}
		log("تم تفعيل تحسين البطارية: " + package);
		return true;
	}

	private bool UndoBattery(string[] entry)
	{
		string package = entry[1];
		if (!PackageName.IsMatch(package))
		{
			return false;
		}
		if (entry[0] == "W")
		{
			adb.Shell("dumpsys deviceidle whitelist +" + package, 30000);
			return BatteryExempt().ContainsKey(package);
		}
		int previous;
		if (!int.TryParse(entry[2], out previous))
		{
			return false;
		}
		// The shell may only assign active..rare; anything else goes back to active.
		if (previous != 10 && previous != 20 && previous != 30)
		{
			previous = 10;
		}
		adb.Shell("am set-standby-bucket " + package + " " + previous, 30000);
		int now = Bucket(package);
		return now >= 0 && now < 40;
	}

	// Puts one app back the way it was before this program touched its background settings.
	public bool RestorePackage(string package, bool appOpsOnly)
	{
		Check(package);
		bool ok = true;
		string[] entries = journal.Entries;
		for (int i = entries.Length - 1; i >= 0; i--)
		{
			string[] p = entries[i].Split('|');
			if (p.Length < 2 || p[1] != package)
			{
				continue;
			}
			bool done;
			if (p[0] == "B" && p.Length == 4 && PackageName.IsMatch(p[2]) && PackageName.IsMatch(p[3]))
			{
				adb.Shell("cmd appops set " + package + " " + p[2] + " " + p[3], 30000);
				done = OpMode(package, p[2]) != "ignore";
			}
			else if (!appOpsOnly && ((p[0] == "W" && p.Length == 2) || (p[0] == "K" && p.Length == 3)))
			{
				done = UndoBattery(p);
			}
			else
			{
				continue;
			}
			if (done)
			{
				journal.Remove(entries[i]);
			}
			else
			{
				ok = false;
			}
		}
		return ok;
	}

	private Dictionary<string, bool> IgnoredFor(string op)
	{
		Dictionary<string, bool> result = new Dictionary<string, bool>();
		foreach (string line in adb.Get("cmd appops query-op " + op + " ignore").Split('\n'))
		{
			string name = line.Trim();
			if (PackageName.IsMatch(name))
			{
				result[name] = true;
			}
		}
		return result;
	}

	public Dictionary<string, bool> AutoStartStopped()
	{
		if (Sdk < 26)
		{
			return new Dictionary<string, bool>();
		}
		return IgnoredFor(Sdk < 28 ? "RUN_IN_BACKGROUND" : "RUN_ANY_IN_BACKGROUND");
	}

	public Dictionary<string, int> Buckets()
	{
		Dictionary<string, int> result = new Dictionary<string, int>();
		if (Sdk < 28)
		{
			return result;
		}
		foreach (Match m in Regex.Matches(adb.Get("am get-standby-bucket"), "(?m)^([A-Za-z0-9_.]+):\\s*(\\d+)"))
		{
			result[m.Groups[1].Value] = int.Parse(m.Groups[2].Value);
		}
		return result;
	}

	public void OpenAppSettings(string package)
	{
		Check(package);
		adb.Shell("am start -a android.settings.APPLICATION_DETAILS_SETTINGS -d package:" + package, 30000);
	}
}
