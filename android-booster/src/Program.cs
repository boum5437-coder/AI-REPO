using System;
using System.Threading;
using System.Windows.Forms;

namespace AndroidBooster;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		bool createdNew;
		using (new Mutex(initiallyOwned: true, "AndroidBoosterPortable", out createdNew))
		{
			if (createdNew)
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run((Form)(object)new MainForm());
			}
		}
	}
}
