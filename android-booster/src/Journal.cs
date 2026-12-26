using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AndroidBooster;

public class Journal
{
	private readonly string path;

	private readonly List<string> lines = new List<string>();

	public int Count => lines.Count;

	public string[] Entries => lines.ToArray();

	public Journal(string dataDir, string serial)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in serial)
		{
			stringBuilder.Append((!char.IsLetterOrDigit(c) && c != '-') ? '_' : c);
		}
		Directory.CreateDirectory(dataDir);
		path = Path.Combine(dataDir, string.Concat("backup_", stringBuilder, ".txt"));
		if (!File.Exists(path) && File.Exists(path + ".tmp"))
		{
			File.Move(path + ".tmp", path);
		}
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path, Encoding.UTF8);
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				lines.Add(text.Trim());
			}
		}
	}

	private static string Id(string entry)
	{
		string[] array = entry.Split(new char[1] { '|' });
		return (array.Length <= 2 || "BRAN".IndexOf(array[0], StringComparison.Ordinal) < 0) ? (array[0] + "|" + array[1] + "|") : (array[0] + "|" + array[1] + "|" + array[2] + "|");
	}

	public void Add(string entry)
	{
		string text = Id(entry);
		foreach (string line in lines)
		{
			if (Id(line) == text)
			{
				return;
			}
		}
		lines.Add(entry);
		Save();
	}

	public void Remove(string entry)
	{
		if (lines.Remove(entry))
		{
			Save();
		}
	}

	public void Forget(string kind, string package)
	{
		string prefix = kind + "|" + package;
		if (lines.RemoveAll((string l) => l == prefix || l.StartsWith(prefix + "|")) > 0)
		{
			Save();
		}
	}

	private void Save()
	{
		string sourceFileName = path + ".tmp";
		File.WriteAllLines(sourceFileName, lines.ToArray(), Encoding.UTF8);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Move(sourceFileName, path);
	}
}
