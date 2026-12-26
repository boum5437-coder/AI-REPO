using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AndroidBooster;

public class Adb
{
	public readonly string Exe;

	public string Serial;

	public Adb(string exe)
	{
		Exe = exe;
	}

	[DllImport("kernel32.dll")]
	private static extern uint SetErrorMode(uint mode);

	public static Adb Locate(string appDir)
	{
		try
		{
			SetErrorMode(32769u);
		}
		catch (Exception)
		{
		}
		string text = Path.Combine(Path.Combine(appDir, "adb"), "adb.exe");
		if (!File.Exists(text))
		{
			return null;
		}
		Adb adb = new Adb(text);
		try
		{
			AdbResult adbResult = adb.Exec("version", 15000);
			return (!adbResult.Ok || !adbResult.Output.Contains("Android Debug Bridge")) ? null : adb;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public void StartServer()
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Exe, "start-server");
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		using Process process = Process.Start(processStartInfo);
		process.WaitForExit(20000);
	}

	public AdbResult Exec(string arguments, int timeoutMs)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Exe, arguments);
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.RedirectStandardOutput = true;
		processStartInfo.RedirectStandardError = true;
		processStartInfo.StandardOutputEncoding = Encoding.UTF8;
		processStartInfo.StandardErrorEncoding = Encoding.UTF8;
		StringBuilder sb = new StringBuilder();
		AdbResult adbResult = new AdbResult();
		ManualResetEvent outDone = new ManualResetEvent(initialState: false);
		try
		{
			ManualResetEvent errDone = new ManualResetEvent(initialState: false);
			try
			{
				using Process process = new Process();
				process.StartInfo = processStartInfo;
				process.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
				{
					Collect(sb, e.Data, outDone);
				};
				process.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
				{
					Collect(sb, e.Data, errDone);
				};
				process.Start();
				process.BeginOutputReadLine();
				process.BeginErrorReadLine();
				if (!process.WaitForExit(timeoutMs))
				{
					adbResult.TimedOut = true;
					try
					{
						process.Kill();
					}
					catch (Exception)
					{
					}
					process.WaitForExit(3000);
				}
				outDone.WaitOne(2000, exitContext: false);
				errDone.WaitOne(2000, exitContext: false);
				adbResult.ExitCode = ((!adbResult.TimedOut) ? process.ExitCode : (-1));
				try
				{
					process.CancelOutputRead();
					process.CancelErrorRead();
				}
				catch (Exception)
				{
				}
			}
			finally
			{
				if (errDone != null)
				{
					((IDisposable)errDone).Dispose();
				}
			}
		}
		finally
		{
			if (outDone != null)
			{
				((IDisposable)outDone).Dispose();
			}
		}
		lock (sb)
		{
			adbResult.Output = sb.ToString().Trim();
			return adbResult;
		}
	}

	private static void Collect(StringBuilder sb, string line, ManualResetEvent done)
	{
		try
		{
			if (line == null)
			{
				done.Set();
				return;
			}
			lock (sb)
			{
				sb.Append(line.TrimEnd(new char[1] { '\r' })).Append('\n');
			}
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public virtual AdbResult Shell(string command, int timeoutMs)
	{
		AdbResult adbResult = Exec("-s " + Serial + " shell \"" + command + "\"", timeoutMs);
		if (!adbResult.Ok && Regex.IsMatch(adbResult.Output, "^(error|adb): .*(not found|offline|no devices|unauthorized|closed)"))
		{
			throw new InvalidOperationException("انقطع الاتصال بالهاتف. تأكد من الكابل ثم أعد المحاولة. (" + adbResult.Output + ")");
		}
		return adbResult;
	}

	public string Get(string command)
	{
		return Shell(command, 60000).Output;
	}

	public Dictionary<string, string> Devices()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = Exec("devices", 20000).Output.Split(new char[1] { '\n' });
		foreach (string text in array)
		{
			string[] array2 = text.Split(new char[1] { '\t' });
			if (array2.Length == 2)
			{
				dictionary[array2[0].Trim()] = array2[1].Trim();
			}
		}
		return dictionary;
	}
}
