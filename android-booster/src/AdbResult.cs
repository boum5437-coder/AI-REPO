namespace AndroidBooster;

public class AdbResult
{
	public int ExitCode;

	public string Output = string.Empty;

	public bool TimedOut;

	public bool Ok => !TimedOut && ExitCode == 0;
}
