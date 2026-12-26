using System.Collections.Generic;

namespace AndroidBooster;

public class DeviceInfo
{
	public string Name = "?";

	public string Android = "?";

	public int Sdk;

	public double RamTotalGb;

	public double RamFreeGb;

	public double DiskTotalGb;

	public double DiskFreeGb;

	public double BatteryTemp;

	public int BatteryHealth;

	public List<string> TopMemory = new List<string>();
}
