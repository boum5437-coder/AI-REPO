using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace AndroidBooster;

public static class VCard
{
	private static string Escape(string s)
	{
		return s.Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,")
			.Replace("\r", "")
			.Replace("\n", "\\n");
	}

	private static string Unescape(string s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '\\' && i + 1 < s.Length)
			{
				i++;
				stringBuilder.Append((s[i] == 'n' || s[i] == 'N') ? ' ' : s[i]);
			}
			else
			{
				stringBuilder.Append(s[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public static void Save(string path, List<Contact> contacts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Contact contact in contacts)
		{
			stringBuilder.Append("BEGIN:VCARD\r\nVERSION:3.0\r\n");
			stringBuilder.Append("N:;" + Escape(contact.Name) + ";;;\r\n");
			stringBuilder.Append("FN:" + Escape(contact.Name) + "\r\n");
			foreach (string[] phone in contact.Phones)
			{
				stringBuilder.Append("TEL;TYPE=" + phone[0] + ":" + Escape(phone[1]) + "\r\n");
			}
			foreach (string email in contact.Emails)
			{
				stringBuilder.Append("EMAIL:" + Escape(email) + "\r\n");
			}
			stringBuilder.Append("END:VCARD\r\n");
		}
		File.WriteAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static string QuotedPrintable(string s)
	{
		List<byte> list = new List<byte>();
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '=' && i + 2 < s.Length && int.TryParse(s.Substring(i + 1, 2), NumberStyles.HexNumber, null, out var result))
			{
				list.Add((byte)result);
				i += 2;
			}
			else
			{
				list.AddRange(Encoding.UTF8.GetBytes(s[i].ToString()));
			}
		}
		return Encoding.UTF8.GetString(list.ToArray());
	}

	public static List<Contact> Load(string path)
	{
		List<string> list = new List<string>();
		bool flag = false;
		string[] array = File.ReadAllLines(path, Encoding.UTF8);
		foreach (string text in array)
		{
			if (flag)
			{
				string text2 = list[list.Count - 1];
				list[list.Count - 1] = text2.Substring(0, text2.Length - 1) + text;
			}
			else if (list.Count > 0 && (text.StartsWith(" ") || text.StartsWith("\t")))
			{
				list[list.Count - 1] += text.Substring(1);
			}
			else
			{
				list.Add(text);
			}
			string text3 = list[list.Count - 1];
			flag = text3.EndsWith("=") && text3.ToUpperInvariant().Contains("QUOTED-PRINTABLE");
		}
		List<Contact> list2 = new List<Contact>();
		Contact contact = null;
		foreach (string item in list)
		{
			int num = item.IndexOf(':');
			if (num < 0)
			{
				continue;
			}
			string text4 = item.Substring(0, num).ToUpperInvariant();
			string text5 = item.Substring(num + 1);
			string text6 = text4.Split(new char[1] { ';' })[0];
			text6 = text6.Substring(text6.LastIndexOf('.') + 1);
			if (text4.Contains("QUOTED-PRINTABLE"))
			{
				text5 = QuotedPrintable(text5);
			}
			if (text6 == "BEGIN" && text5.Trim().ToUpperInvariant() == "VCARD")
			{
				contact = new Contact();
			}
			else
			{
				if (contact == null)
				{
					continue;
				}
				switch (text6)
				{
				case "END":
					list2.Add(contact);
					contact = null;
					continue;
				case "FN":
					contact.Name = Unescape(text5);
					continue;
				case "N":
					if (contact.Name.Length == 0)
					{
						contact.Name = Unescape(text5.Replace(';', ' ')).Trim();
						continue;
					}
					break;
				}
				if (text6 == "TEL")
				{
					contact.AddPhone(text4.Contains("WORK") ? "WORK" : (text4.Contains("HOME") ? "HOME" : "CELL"), Unescape(text5));
				}
				else if (text6 == "EMAIL")
				{
					contact.Emails.Add(Unescape(text5));
				}
			}
		}
		return list2;
	}

	public static void SaveCsv(string path, List<Contact> contacts)
	{
		StringBuilder stringBuilder = new StringBuilder("Name,Phone,Source\r\n");
		foreach (Contact contact in contacts)
		{
			foreach (string[] phone in contact.Phones)
			{
				stringBuilder.Append(Cell(contact.Name) + "," + Cell(phone[1]) + "," + Cell(contact.Source) + "\r\n");
			}
		}
		File.WriteAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	private static string Cell(string s)
	{
		if (s.StartsWith("=") || s.StartsWith("@"))
		{
			s = "'" + s;
		}
		return "\"" + s.Replace("\"", "\"\"") + "\"";
	}
}
