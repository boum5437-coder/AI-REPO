using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AndroidBooster;

public partial class MainForm
{
	private ComboBox bgMode;

	private TextBox bgSearch;

	private CheckBox bgSystem;

	private ListView bgList;

	private Label bgHint;

	private Label bgCount;

	private Button bgApply;

	private TabPage bgPage;

	// Kept apart from the list items so that ticks survive searching and filtering.
	private readonly Dictionary<string, bool> bgChosen = new Dictionary<string, bool>();

	private List<AppEntry> bgApps = new List<AppEntry>();

	private Dictionary<string, bool> bgStopped = new Dictionary<string, bool>();

	private Dictionary<string, bool> bgExempt = new Dictionary<string, bool>();

	private Dictionary<string, int> bgBuckets = new Dictionary<string, int>();

	private bool bgFilling;

	private bool BatteryMode
	{
		get { return bgMode.SelectedIndex == 1; }
	}

	private TabPage BackgroundTab()
	{
		bgPage = new TabPage("الخلفية والتشغيل التلقائي");

		FlowLayoutPanel top = Row(DockStyle.Top);
		Label pick = new Label();
		pick.Text = "الخيار:";
		pick.AutoSize = true;
		pick.Margin = new Padding(4, 7, 2, 0);
		top.Controls.Add(pick);
		bgMode = new ComboBox();
		bgMode.DropDownStyle = ComboBoxStyle.DropDownList;
		bgMode.Width = 330;
		bgMode.Items.AddRange(new object[] { "1. إيقاف التشغيل التلقائي (Auto-launch)", "2. تجميد التطبيقات الخاملة (تحسين البطارية)" });
		bgMode.SelectedIndex = 0;
		bgMode.SelectedIndexChanged += delegate
		{
			bgChosen.Clear();
			ModeChanged();
		};
		top.Controls.Add(bgMode);
		actions.Add(bgMode);
		MakeButton(top, "تحميل / تحديث القائمة", delegate { LoadBackground(); });

		FlowLayoutPanel find = Row(DockStyle.Top);
		Label find1 = new Label();
		find1.Text = "ابحث عن تطبيق:";
		find1.AutoSize = true;
		find1.Margin = new Padding(4, 7, 2, 0);
		find.Controls.Add(find1);
		bgSearch = new TextBox();
		bgSearch.Width = 220;
		bgSearch.Margin = new Padding(4, 5, 4, 0);
		bgSearch.TextChanged += delegate { FillBackground(); };
		find.Controls.Add(bgSearch);
		actions.Add(bgSearch);
		bgSystem = Option(find, "إظهار تطبيقات النظام", false);
		bgSystem.CheckedChanged += delegate { FillBackground(); };

		bgHint = new Label();
		bgHint.Dock = DockStyle.Top;
		bgHint.Height = 38;
		bgHint.Padding = new Padding(6, 2, 6, 2);
		bgHint.ForeColor = Color.FromArgb(120, 70, 0);

		bgList = new ListView();
		bgList.Dock = DockStyle.Fill;
		bgList.View = View.Details;
		bgList.CheckBoxes = true;
		bgList.FullRowSelect = true;
		bgList.HideSelection = false;
		bgList.RightToLeftLayout = true;
		bgList.Columns.Add("التطبيق", 220);
		bgList.Columns.Add("الحزمة", 340);
		bgList.Columns.Add("الحالة", 220);
		bgList.ItemChecked += delegate(object s, ItemCheckedEventArgs e)
		{
			if (bgFilling)
			{
				return;
			}
			string package = ((AppEntry)e.Item.Tag).Package;
			if (e.Item.Checked)
			{
				bgChosen[package] = true;
			}
			else
			{
				bgChosen.Remove(package);
			}
			ShowCount();
		};
		actions.Add(bgList);

		FlowLayoutPanel bottom = Row(DockStyle.Bottom);
		bgApply = MakeButton(bottom, "", delegate { ApplyBackground(); });
		bgApply.FlatStyle = FlatStyle.Flat;
		bgApply.UseVisualStyleBackColor = false;
		bgApply.BackColor = Color.FromArgb(40, 150, 70);
		bgApply.ForeColor = Color.White;
		MakeButton(bottom, "استعادة المحدد", delegate { RestoreBackground(); });
		MakeButton(bottom, "حدد التطبيقات الثقيلة", delegate { TickHeavy(); });
		MakeButton(bottom, "إلغاء التحديد", delegate
		{
			bgChosen.Clear();
			FillBackground();
		});
		MakeButton(bottom, "فتح إعدادات التطبيق في الهاتف", delegate { OpenOnPhone(); });
		bgCount = new Label();
		bgCount.AutoSize = true;
		bgCount.Margin = new Padding(8, 11, 8, 0);
		bottom.Controls.Add(bgCount);

		bgPage.Controls.Add(bgList);
		bgPage.Controls.Add(bgHint);
		bgPage.Controls.Add(find);
		bgPage.Controls.Add(top);
		bgPage.Controls.Add(bottom);

		// Opening the tab loads the list straight away.
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedTab == bgPage && bgApps.Count == 0 && adb != null)
			{
				LoadBackground();
			}
		};
		ModeChanged();
		return bgPage;
	}

	private void ModeChanged()
	{
		bgApply.Text = BatteryMode ? "تفعيل تحسين البطارية للمحدد" : "إيقاف التشغيل التلقائي للمحدد";
		bgHint.Text = BatteryMode
			? "للتطبيقات الثقيلة مثل فيسبوك وتيك توك: يلغي استثناءها من توفير البطارية ويجمدها. تعود للنشاط عندما تفتحها."
			: "علم التطبيقات غير الضرورية واترك تطبيقات المراسلة. في أوبو وريلمي وفيفو أطفئ أيضا\u064b مفتاح Auto-launch من زر \"فتح إعدادات التطبيق\".";
		FillBackground();
	}

	private void ShowCount()
	{
		bgCount.Text = "المحدد: " + bgChosen.Count;
	}

	private static string AppName(string package)
	{
		string name;
		if (KnownApps.Names.TryGetValue(package, out name))
		{
			return name;
		}
		string[] parts = package.Split('.');
		return parts[parts.Length - 1];
	}

	private string BackgroundState(string package)
	{
		if (!BatteryMode)
		{
			return bgStopped.ContainsKey(package) ? "موقوف" : "مسموح";
		}
		if (bgExempt.ContainsKey(package))
		{
			return "بدون تحسين (مستثنى)";
		}
		int bucket;
		if (!bgBuckets.TryGetValue(package, out bucket))
		{
			return "تلقائي";
		}
		return bucket >= 40 ? "مجمد (خامل)" : "تلقائي";
	}

	private void FillBackground()
	{
		if (bgList == null || bgCount == null)
		{
			return;
		}
		string term = bgSearch.Text.Trim().ToLowerInvariant();
		bgFilling = true;
		bgList.BeginUpdate();
		bgList.Items.Clear();
		foreach (AppEntry a in bgApps)
		{
			bool known = KnownApps.Names.ContainsKey(a.Package);
			if (a.Removed || a.Disabled || a.Protected || (a.System && !bgSystem.Checked && !known))
			{
				continue;
			}
			string name = AppName(a.Package);
			if (term.Length > 0 && (a.Package + " " + name).ToLowerInvariant().IndexOf(term) < 0)
			{
				continue;
			}
			ListViewItem item = new ListViewItem(name);
			item.SubItems.Add(a.Package);
			item.SubItems.Add(BackgroundState(a.Package));
			item.Tag = a;
			item.Checked = bgChosen.ContainsKey(a.Package);
			if (KnownApps.Messaging.ContainsKey(a.Package))
			{
				item.ForeColor = Color.FromArgb(0, 110, 40);
			}
			bgList.Items.Add(item);
		}
		bgList.EndUpdate();
		bgFilling = false;
		ShowCount();
	}

	private void ReadBackground(Phone p)
	{
		List<AppEntry> loaded = p.Apps();
		loaded.Sort(delegate(AppEntry x, AppEntry y)
		{
			// Known apps first, then by package.
			int order = KnownApps.Names.ContainsKey(y.Package).CompareTo(KnownApps.Names.ContainsKey(x.Package));
			return order != 0 ? order : string.CompareOrdinal(x.Package, y.Package);
		});
		bgStopped = p.AutoStartStopped();
		bgExempt = p.BatteryExempt();
		bgBuckets = p.Buckets();
		bgApps = loaded;
	}

	private void LoadBackground()
	{
		Run(delegate { ReadBackground(Connect()); }, delegate
		{
			bgChosen.Clear();
			FillBackground();
			Log("القائمة جاهزة: ابحث وعلم التطبيقات ثم اضغط الزر الأخضر.");
		});
	}

	private void TickHeavy()
	{
		int found = 0;
		foreach (AppEntry a in bgApps)
		{
			if (KnownApps.Heavy.ContainsKey(a.Package) && !a.Removed && !a.Disabled && !a.Protected)
			{
				bgChosen[a.Package] = true;
				found++;
			}
		}
		FillBackground();
		if (found == 0)
		{
			Tell("لا توجد تطبيقات ثقيلة معروفة في القائمة. حمل القائمة أولا\u064b أو علم التطبيقات بنفسك.", MessageBoxIcon.Information);
		}
	}

	private List<string> Chosen()
	{
		List<string> chosen = new List<string>(bgChosen.Keys);
		chosen.Sort(string.CompareOrdinal);
		if (chosen.Count == 0)
		{
			Tell("ضع علامة بجانب التطبيقات أولا\u064b.", MessageBoxIcon.Information);
		}
		return chosen;
	}

	private void ApplyBackground()
	{
		List<string> chosen = Chosen();
		if (chosen.Count == 0)
		{
			return;
		}
		bool battery = BatteryMode;
		string question = (battery ? "تفعيل تحسين البطارية لـ " : "إيقاف التشغيل التلقائي لـ ") + chosen.Count + " من التطبيقات؟";
		List<string> important = new List<string>();
		foreach (string package in chosen)
		{
			if (KnownApps.Messaging.ContainsKey(package))
			{
				important.Add(AppName(package));
			}
		}
		if (important.Count > 0)
		{
			question += "\r\n\r\nتحذير: اخترت تطبيقات مراسلة، وقد تتأخر إشعاراتها أو لا تصل:\r\n" + string.Join("\r\n", important.ToArray());
		}
		if (!Ask(question))
		{
			return;
		}
		int done = 0;
		OnBackground(chosen, delegate(Phone p, string package, Dictionary<string, bool> guarded)
		{
			if (battery ? p.OptimizeBattery(package, guarded) : p.StopAutoStart(package, guarded))
			{
				done++;
			}
		}, delegate
		{
			Tell("تم بنجاح: " + done + " من " + chosen.Count + ". التفاصيل في السجل أسفل النافذة.", done == chosen.Count ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
		});
	}

	private void RestoreBackground()
	{
		List<string> chosen = Chosen();
		if (chosen.Count == 0)
		{
			return;
		}
		OnBackground(chosen, delegate(Phone p, string package, Dictionary<string, bool> guarded)
		{
			// Restores both options, including what was changed from the apps tab.
			Log((p.RestorePackage(package, false) ? "تمت استعادة إعدادات: " : "تعذرت استعادة: ") + package);
		}, null);
	}

	private delegate void PackageAction(Phone p, string package, Dictionary<string, bool> guarded);

	private void OnBackground(List<string> chosen, PackageAction action, Work after)
	{
		Run(delegate
		{
			Phone p = Connect();
			Dictionary<string, bool> guarded = p.ProtectedPackages();
			foreach (string package in chosen)
			{
				action(p, package, guarded);
			}
			ReadBackground(p);
		}, delegate
		{
			bgChosen.Clear();
			FillBackground();
			if (after != null)
			{
				after();
			}
		});
	}

	private void OpenOnPhone()
	{
		if (bgList.SelectedItems.Count == 0)
		{
			Tell("اضغط على اسم تطبيق في القائمة أولا\u064b.", MessageBoxIcon.Information);
			return;
		}
		string package = ((AppEntry)bgList.SelectedItems[0].Tag).Package;
		Run(delegate
		{
			Connect().OpenAppSettings(package);
			Log("فتحت صفحة التطبيق على الهاتف: " + package);
		}, null);
	}
}
