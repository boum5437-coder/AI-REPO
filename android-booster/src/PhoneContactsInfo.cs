using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AndroidBooster;

// Recovered from the released 'device info' and 'contacts' build.
public partial class Phone
{
	private delegate string Func(string key);

	public string ReadName()
	{
		return (adb.Get("getprop ro.product.manufacturer") + " " + adb.Get("getprop ro.product.model")).Trim();
	}

	private List<Dictionary<string, string>> Query(string uri, string projection, string[] columns)
	{
		string command = "content query --uri " + uri + ((projection.Length > 0) ? (" --projection " + projection) : string.Empty);
		AdbResult adbResult = adb.Shell(command, 300000);
		if (adbResult.TimedOut || (!adbResult.Output.StartsWith("Row:") && !adbResult.Output.StartsWith("No result found")))
		{
			return null;
		}
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		string[] array = Regex.Split(adbResult.Output, "(?m)^Row: \\d+ ");
		foreach (string text in array)
		{
			string text2 = ", " + text.TrimEnd(new char[1] { '\n' });
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int startIndex = 0;
			for (int j = 0; j < columns.Length; j++)
			{
				string text3 = ", " + columns[j] + "=";
				int num = text2.IndexOf(text3, startIndex, StringComparison.Ordinal);
				if (num >= 0)
				{
					num += text3.Length;
					int num2 = -1;
					if (j + 1 < columns.Length)
					{
						num2 = text2.IndexOf(", " + columns[j + 1] + "=", num, StringComparison.Ordinal);
					}
					if (num2 < 0)
					{
						num2 = text2.Length;
					}
					string text4 = text2.Substring(num, num2 - num);
					dictionary[columns[j]] = ((text4 == "NULL") ? string.Empty : text4);
					startIndex = num2;
				}
			}
			if (dictionary.Count > 0)
			{
				list.Add(dictionary);
			}
		}
		return list;
	}

	private static string Value(Dictionary<string, string> row, string key)
	{
		if (!row.TryGetValue(key, out var value))
		{
			return string.Empty;
		}
		return value.Trim();
	}

	public List<Contact> PhoneContacts()
	{
		string[] array = new string[5] { "contact_id", "mimetype", "display_name", "data2", "data1" };
		List<Dictionary<string, string>> list = Query("content://com.android.contacts/data", string.Join(":", array), array);
		if (list == null)
		{
			return null;
		}
		Dictionary<string, Contact> dictionary = new Dictionary<string, Contact>();
		foreach (Dictionary<string, string> item in list)
		{
			string text = Value(item, "mimetype");
			string text2 = Value(item, "data1");
			bool flag = text.EndsWith("/phone_v2");
			if (text2.Length != 0 && (flag || text.EndsWith("/email_v2")))
			{
				if (!dictionary.TryGetValue(Value(item, "contact_id"), out var value))
				{
					value = new Contact();
					value.Name = Value(item, "display_name");
					value.Source = "الهاتف";
					dictionary[Value(item, "contact_id")] = value;
				}
				if (flag)
				{
					string text3 = Value(item, "data2");
					value.AddPhone((text3 == "1") ? "HOME" : ((text3 == "3") ? "WORK" : "CELL"), text2);
				}
				else if (!value.Emails.Contains(text2))
				{
					value.Emails.Add(text2);
				}
			}
		}
		List<Contact> list2 = new List<Contact>();
		foreach (Contact value2 in dictionary.Values)
		{
			if (value2.Phones.Count > 0)
			{
				list2.Add(value2);
			}
		}
		return list2;
	}

	public List<Contact> SimContacts()
	{
		List<Contact> list = null;
		string[] array = new string[4] { "content://icc/adn", "content://icc/adn/subId/1", "content://icc/adn/subId/2", "content://icc/adn/subId/3" };
		foreach (string uri in array)
		{
			List<Dictionary<string, string>> list2 = Query(uri, string.Empty, new string[4] { "name", "number", "emails", "_id" });
			if (list2 == null)
			{
				continue;
			}
			if (list == null)
			{
				list = new List<Contact>();
			}
			foreach (Dictionary<string, string> item in list2)
			{
				string text = Value(item, "number");
				if (text.Length != 0)
				{
					Contact contact = new Contact();
					contact.Name = Value(item, "name");
					contact.Source = "SIM";
					contact.AddPhone("CELL", text);
					list.Add(contact);
				}
			}
		}
		return list;
	}

	public bool SendContacts(string localPath, string remoteName, out bool opened)
	{
		opened = false;
		string text = "/sdcard/Download/" + remoteName;
		AdbResult adbResult = adb.Exec("-s " + adb.Serial + " push \"" + localPath + "\" " + text, 180000);
		if (!adbResult.Ok)
		{
			log("تعذر نسخ الملف إلى الهاتف: " + adbResult.Output);
			return false;
		}
		AdbResult adbResult2 = adb.Shell("am start -a android.intent.action.VIEW -d file://" + text + " -t text/x-vcard", 30000);
		opened = adbResult2.Ok && !adbResult2.Output.Contains("Error");
		return true;
	}

	private static void Item(List<string[]> list, string name, string value)
	{
		list.Add(new string[2]
		{
			name,
			(string.IsNullOrEmpty(value) || value.Trim().Length == 0) ? "غير متوفر" : value.Trim()
		});
	}

	private static string Match1(string text, string pattern)
	{
		Match match = Regex.Match(text, pattern);
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Groups[1].Value;
	}

	private static string Gb(double value)
	{
		return value.ToString("0.0", CultureInfo.InvariantCulture) + " GB";
	}

	private static int Advertised(double gb, int[] sizes)
	{
		foreach (int num in sizes)
		{
			if (gb <= (double)num)
			{
				return num;
			}
		}
		return (int)Math.Ceiling(gb);
	}

	public List<string[]> FullInfo()
	{
		Dictionary<string, string> prop = new Dictionary<string, string>();
		foreach (Match item in Regex.Matches(adb.Get("getprop"), "(?m)^\\[([^\\]]+)\\]: \\[([^\\]\\n]*)\\]"))
		{
			prop[item.Groups[1].Value] = item.Groups[2].Value;
		}
		string value;
		Func func = (string key) => (!prop.TryGetValue(key, out value)) ? string.Empty : value;
		List<string[]> list = new List<string[]>();
		Item(list, "الشركة المصنعة", func("ro.product.manufacturer"));
		Item(list, "العلامة التجارية", func("ro.product.brand"));
		Item(list, "الطراز (Model)", func("ro.product.model"));
		string text = func("ro.product.marketname");
		if (text.Length > 0)
		{
			Item(list, "الاسم التجاري", text);
		}
		Item(list, "الاسم الرمزي", func("ro.product.device"));
		Item(list, "الرقم التسلسلي", adb.Serial);
		Item(list, "إصدار أندرويد", func("ro.build.version.release") + "  (SDK " + func("ro.build.version.sdk") + ")");
		Item(list, "تحديث الأمان", func("ro.build.version.security_patch"));
		Item(list, "رقم الإصدار", func("ro.build.display.id"));
		string text2 = adb.Get("cat /proc/cpuinfo");
		string text3 = (func("ro.soc.manufacturer") + " " + func("ro.soc.model")).Trim();
		if (text3.Length == 0)
		{
			text3 = Match1(text2, "(?m)^Hardware\\s*:\\s*(.+)$");
		}
		if (text3.Length == 0)
		{
			text3 = func("ro.board.platform");
		}
		Item(list, "المعالج", text3);
		Item(list, "المنصة", func("ro.board.platform"));
		string text4 = Match1(adb.Get("cat /sys/devices/system/cpu/present"), "^0-(\\d+)");
		Item(list, "عدد الأنوية", (text4.Length > 0) ? (int.Parse(text4) + 1).ToString() : string.Empty);
		long num = 0L;
		string[] array = adb.Get("cat /sys/devices/system/cpu/cpu*/cpufreq/cpuinfo_max_freq").Split(new char[1] { '\n' });
		for (int i = 0; i < array.Length; i++)
		{
			if (long.TryParse(array[i].Trim(), out var result) && result > num)
			{
				num = result;
			}
		}
		Item(list, "أقصى تردد", (num > 0) ? (((double)num / 1000000.0).ToString("0.00", CultureInfo.InvariantCulture) + " GHz") : string.Empty);
		Item(list, "المعمارية", func("ro.product.cpu.abi"));
		string text5 = adb.Get("cat /proc/meminfo");
		double num2 = (double)Kb(text5, "MemTotal:\\s+(\\d+)") / 1048576.0;
		double num3 = (double)Kb(text5, "MemAvailable:\\s+(\\d+)") / 1048576.0;
		if (num2 > 0.0)
		{
			Item(list, "الذاكرة RAM", Advertised(num2, new int[9] { 1, 2, 3, 4, 6, 8, 12, 16, 24 }) + " GB تقريبا\u064b  (يراها النظام " + Gb(num2) + ")");
			Item(list, "RAM المتاحة الآن", (num3 > 0.0) ? Gb(num3) : string.Empty);
		}
		ReadDisk(out var totalGb, out var freeGb);
		if (totalGb > 0.0)
		{
			Item(list, "سعة التخزين", Advertised(totalGb, new int[8] { 8, 16, 32, 64, 128, 256, 512, 1024 }) + " GB تقريبا\u064b");
			Item(list, "مساحة البيانات", Gb(totalGb));
			Item(list, "التخزين المستعمل", Gb(totalGb - freeGb) + "  (" + ((totalGb - freeGb) * 100.0 / totalGb).ToString("0") + "%)");
			Item(list, "التخزين المتاح", Gb(freeGb));
		}
		Item(list, "دقة الشاشة", Match1(adb.Get("wm size"), "(\\d+x\\d+)"));
		Item(list, "كثافة الشاشة (DPI)", Match1(adb.Get("wm density"), "(\\d+)"));
		string text6 = adb.Get("dumpsys battery");
		string text7 = Match1(text6, "level:\\s+(\\d+)");
		Item(list, "شحن البطارية", (text7.Length > 0) ? (text7 + "%") : string.Empty);
		long num4 = Kb(text6, "temperature:\\s+(\\d+)");
		Item(list, "حرارة البطارية", (num4 > 0) ? (((double)num4 / 10.0).ToString("0.0", CultureInfo.InvariantCulture) + " °C") : string.Empty);
		Item(list, "صحة البطارية", Kb(text6, "health:\\s+(\\d+)") switch
		{
			4L => "تالفة", 
			3L => "ساخنة جدا\u064b", 
			2L => "جيدة", 
			_ => string.Empty, 
		});
		Item(list, "شبكة الاتصال", func("gsm.operator.alpha").Trim(',', ' '));
		return list;
	}
}
