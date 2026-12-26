using System.Collections.Generic;
using System.Text;

namespace AndroidBooster;

public class Contact
{
	public string Name = string.Empty;

	public string Source = string.Empty;

	public List<string[]> Phones = new List<string[]>();

	public List<string> Emails = new List<string>();

	public string Numbers
	{
		get
		{
			List<string> list = new List<string>();
			foreach (string[] phone in Phones)
			{
				list.Add(phone[1]);
			}
			return string.Join("  |  ", list.ToArray());
		}
	}

	public static string Digits(string number)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in number)
		{
			if (char.IsDigit(c) || c == '+' || c == '*' || c == '#')
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public void AddPhone(string type, string number)
	{
		foreach (string[] phone in Phones)
		{
			if (Digits(phone[1]) == Digits(number))
			{
				return;
			}
		}
		Phones.Add(new string[2] { type, number });
	}
}
