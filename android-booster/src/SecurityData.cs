using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AndroidBooster;

// Known spyware package names and APK fingerprints (data/spyware.tsv + data/extra_hashes.txt).
public class Signatures
{
	public readonly Dictionary<string, string> Packages = new Dictionary<string, string>();

	public readonly Dictionary<string, string> Hashes = new Dictionary<string, string>();

	// Known advert / tracking packages, the same list the safe boost button uses.
	public readonly Dictionary<string, string> Ads = new Dictionary<string, string>();

	public Signatures(string dataDir)
	{
		string path = Path.Combine(dataDir, "spyware.tsv");
		if (File.Exists(path))
		{
			foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
			{
				string[] p = line.Split('\t');
				if (p.Length == 3 && p[0] == "P")
				{
					Packages[p[1]] = p[2];
				}
				else if (p.Length == 3 && p[0] == "H")
				{
					Hashes[p[1]] = p[2];
				}
			}
		}
		path = Path.Combine(dataDir, "safe_ads.txt");
		if (File.Exists(path))
		{
			foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
			{
				string[] p = line.Trim().Split('|');
				if (p.Length == 2 && !p[0].StartsWith("#"))
				{
					Ads[p[0].Trim()] = p[1].Trim();
				}
			}
		}
		path = Path.Combine(dataDir, "extra_hashes.txt");
		if (File.Exists(path))
		{
			foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
			{
				string[] p = line.Trim().Split('|');
				if (p.Length == 2 && p[0].Trim().Length == 64)
				{
					Hashes[p[0].Trim().ToLowerInvariant()] = p[1].Trim();
				}
			}
		}
	}
}

public class Finding
{
	public const int Review = 1;

	public const int Suspicious = 2;

	public const int Danger = 3;

	// Empty for an APK file lying in the phone's storage.
	public string Package = string.Empty;

	public string FilePath = string.Empty;

	public string Hash = string.Empty;

	public int Level;

	public bool System;

	public bool Disabled;

	public readonly List<string> Reasons = new List<string>();

	public void Add(int level, string reason)
	{
		if (level > Level)
		{
			Level = level;
		}
		Reasons.Add(reason);
	}
}
