using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AndroidBooster;

public class BloatList
{
	private readonly Dictionary<string, BloatInfo> all = new Dictionary<string, BloatInfo>();

	public readonly Dictionary<string, string> SafeAds = new Dictionary<string, string>();

	public readonly List<string> Unsafe = new List<string>();

	public int Count => all.Count;

	public BloatList(string dataDir)
	{
		string path = Path.Combine(dataDir, "uad.tsv");
		if (File.Exists(path))
		{
			string[] array = File.ReadAllLines(path, Encoding.UTF8);
			foreach (string text in array)
			{
				string[] array2 = text.Split(new char[1] { '\t' });
				if (array2.Length == 4)
				{
					BloatInfo bloatInfo = new BloatInfo
					{
						Removal = array2[1],
						Description = array2[3].Replace("\\n", "\r\n")
					};
					all[array2[0]] = bloatInfo;
					if (bloatInfo.Removal == "Unsafe")
					{
						Unsafe.Add(array2[0]);
					}
				}
			}
		}
		string path2 = Path.Combine(dataDir, "safe_ads.txt");
		if (!File.Exists(path2))
		{
			return;
		}
		string[] array3 = File.ReadAllLines(path2, Encoding.UTF8);
		foreach (string text2 in array3)
		{
			string[] array4 = text2.Trim().Split(new char[1] { '|' });
			if (array4.Length == 2 && !array4[0].StartsWith("#"))
			{
				SafeAds[array4[0].Trim()] = array4[1].Trim();
			}
		}
	}

	public BloatInfo Find(string package)
	{
		BloatInfo value;
		return (!all.TryGetValue(package, out value)) ? null : value;
	}
}
