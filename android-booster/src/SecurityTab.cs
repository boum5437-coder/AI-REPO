using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AndroidBooster;

public partial class MainForm
{
	private delegate bool FindingAction(Phone p, Finding f);

	private ListView secList;

	private TextBox secDetails;

	private Label secSummary;

	private Signatures signatures;

	// The phone the results belong to, so an action never hits a different one.
	private string secSerial = string.Empty;

	private TabPage SecurityTab()
	{
		TabPage page = new TabPage("الأمان");

		FlowLayoutPanel top = Row(DockStyle.Top);
		Button virus = MakeButton(top, "فحص الفيروسات والتجسس", delegate { ScanPhone(true); });
		Button ads = MakeButton(top, "فحص الإعلانات والتطبيقات المخفية", delegate { ScanPhone(false); });
		Colorize(virus, Color.FromArgb(40, 150, 70));
		Colorize(ads, Color.FromArgb(30, 110, 180));
		MakeButton(top, "من يعرض الإعلان الآن؟", delegate { FindAdvertiser(); });

		secSummary = new Label();
		secSummary.Dock = DockStyle.Top;
		secSummary.Height = 38;
		secSummary.Padding = new Padding(6, 2, 6, 2);
		secSummary.ForeColor = Color.FromArgb(120, 70, 0);
		secSummary.Text = "اختر نوع الفحص. عندما يظهر إعلان مزعج على الهاتف لا تغلقه، واضغط \"من يعرض الإعلان الآن؟\".";

		secList = new ListView();
		secList.Dock = DockStyle.Fill;
		secList.View = View.Details;
		secList.CheckBoxes = true;
		secList.FullRowSelect = true;
		secList.HideSelection = false;
		secList.RightToLeftLayout = true;
		secList.Columns.Add("التطبيق أو الملف", 280);
		secList.Columns.Add("الدرجة", 90);
		secList.Columns.Add("السبب", 440);
		secList.SelectedIndexChanged += delegate
		{
			if (secList.SelectedItems.Count > 0)
			{
				Finding f = (Finding)secList.SelectedItems[0].Tag;
				secDetails.Text = (f.Package.Length > 0 ? f.Package : f.FilePath) + "\r\n- " + string.Join("\r\n- ", f.Reasons.ToArray());
			}
		};
		actions.Add(secList);

		secDetails = ReadOnlyBox(DockStyle.Bottom);
		secDetails.Height = 62;

		FlowLayoutPanel bottom = Row(DockStyle.Bottom);
		MakeButton(bottom, "إيقاف إعلاناته", delegate { BlockChecked(); });
		MakeButton(bottom, "تعطيل (يمكن التراجع)", delegate { QuarantineChecked(); });
		Colorize(MakeButton(bottom, "حذف نهائي", delegate { RemoveChecked(); }), Color.FromArgb(180, 45, 45));
		MakeButton(bottom, "تأكيد في VirusTotal", delegate { OpenVirusTotal(); });
		MakeButton(bottom, "إعدادات التطبيق", delegate { OpenFindingSettings(); });
		MakeButton(bottom, "مسؤولو الجهاز", delegate
		{
			Run(delegate
			{
				Connect().OpenAdminSettings();
				Log("على الهاتف: افتح \"مشرفو الجهاز\" (Device admin apps) وألغ تفعيل التطبيق المشبوه.");
			}, null);
		});

		page.Controls.Add(secList);
		page.Controls.Add(secSummary);
		page.Controls.Add(top);
		page.Controls.Add(secDetails);
		page.Controls.Add(bottom);
		return page;
	}

	private static void Colorize(Button b, Color color)
	{
		b.FlatStyle = FlatStyle.Flat;
		b.UseVisualStyleBackColor = false;
		b.BackColor = color;
		b.ForeColor = Color.White;
	}

	private void ShowFindings(List<Finding> found)
	{
		secDetails.Clear();
		secList.BeginUpdate();
		secList.Items.Clear();
		foreach (Finding f in found)
		{
			string name = f.Package.Length == 0 ? f.FilePath : (KnownApps.Names.ContainsKey(f.Package) ? AppName(f.Package) + "  " : string.Empty) + f.Package;
			ListViewItem item = new ListViewItem(name);
			item.SubItems.Add(f.Level == Finding.Danger ? "خطير" : (f.Level == Finding.Suspicious ? "مشبوه" : "للمراجعة"));
			item.SubItems.Add((f.Disabled ? "[معطل] " : string.Empty) + string.Join("، ", f.Reasons.ToArray()));
			item.Tag = f;
			item.ForeColor = f.Level == Finding.Danger ? Color.FromArgb(180, 0, 0) : (f.Level == Finding.Suspicious ? Color.FromArgb(170, 90, 0) : Color.Black);
			secList.Items.Add(item);
		}
		secList.EndUpdate();
	}

	private void ScanPhone(bool virus)
	{
		List<Finding> found = null;
		int count = 0;
		int unread = 0;
		string serial = string.Empty;
		Run(delegate
		{
			Phone p = Connect();
			serial = adb.Serial;
			if (signatures == null)
			{
				signatures = new Signatures(Path.Combine(appDir, "data"));
			}
			if (virus && signatures.Packages.Count == 0)
			{
				throw new InvalidOperationException("ملف data\\spyware.tsv مفقود. فك ضغط البرنامج كاملا.");
			}
			Log(virus ? "جار فحص الفيروسات والتجسس، قد يستغرق عدة دقائق..." : "جار فحص الإعلانات والتطبيقات المخفية...");
			found = p.Scan(signatures, virus, KnownApps.Names.Keys, out count, out unread);
		}, delegate
		{
			secSerial = serial;
			ShowFindings(found);
			int danger = 0;
			foreach (Finding f in found)
			{
				if (f.Level == Finding.Danger)
				{
					danger++;
				}
			}
			string text = "فحصت " + count + " تطبيقا ثبته المستخدم. النتائج: " + found.Count + (virus ? "، منها خطير: " + danger : string.Empty) + ".";
			if (unread > 0)
			{
				text += " تعذرت قراءة " + unread + " منها.";
			}
			text += virus ? " القاعدة تغطي برامج التجسس المعروفة فقط، وليست كل الفيروسات." : " النتائج مؤشرات للمراجعة وليست دليلا على أن التطبيق ضار.";
			secSummary.Text = text;
			Log(text);
		});
	}

	private void FindAdvertiser()
	{
		List<Finding> found = null;
		string serial = string.Empty;
		Run(delegate
		{
			Phone p = Connect();
			serial = adb.Serial;
			found = p.WhoIsShowing();
		}, delegate
		{
			secSerial = serial;
			ShowFindings(found);
			secSummary.Text = found.Count == 0 ? "لم أجد نافذة ظاهرة. أعد المحاولة والإعلان على الشاشة." : "هذه التطبيقات على الشاشة الآن. الشاشة الرئيسية ومتصفحك قد تظهر أيضا.";
		});
	}

	private List<Finding> CheckedFindings()
	{
		List<Finding> chosen = new List<Finding>();
		foreach (ListViewItem item in secList.CheckedItems)
		{
			chosen.Add((Finding)item.Tag);
		}
		if (chosen.Count == 0)
		{
			Tell("ضع علامة بجانب النتائج أولا.", MessageBoxIcon.Information);
		}
		return chosen;
	}

	private static string Names(List<Finding> chosen)
	{
		string text = string.Empty;
		for (int i = 0; i < chosen.Count && i < 12; i++)
		{
			text += "\r\n" + (chosen[i].Package.Length > 0 ? chosen[i].Package : chosen[i].FilePath);
		}
		return chosen.Count > 12 ? text + "\r\n..." : text;
	}

	private void OnFindings(List<Finding> chosen, FindingAction action, bool removeDone)
	{
		int done = 0;
		List<Finding> rest = new List<Finding>();
		foreach (ListViewItem item in secList.Items)
		{
			rest.Add((Finding)item.Tag);
		}
		Run(delegate
		{
			Phone p = Connect();
			if (adb.Serial != secSerial)
			{
				throw new InvalidOperationException("هذه النتائج لهاتف آخر. أعد الفحص أولا.");
			}
			foreach (Finding f in chosen)
			{
				if (action(p, f))
				{
					done++;
					if (removeDone)
					{
						rest.Remove(f);
					}
				}
			}
		}, delegate
		{
			ShowFindings(rest);
			Tell("تم بنجاح: " + done + " من " + chosen.Count + ". التفاصيل في السجل أسفل النافذة.", done == chosen.Count ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
		});
	}

	private void BlockChecked()
	{
		List<Finding> chosen = CheckedFindings();
		if (chosen.Count == 0 || !Ask("منع النوافذ العائمة وخدمة إمكانية الوصول (والإشعارات في أندرويد 13+) عن:" + Names(chosen) + "\r\n\r\nيمكن التراجع من \"استعادة كل شيء\". متابعة؟"))
		{
			return;
		}
		OnFindings(chosen, delegate(Phone p, Finding f) { return f.Package.Length > 0 && p.BlockAds(f.Package); }, false);
	}

	private void QuarantineChecked()
	{
		List<Finding> chosen = CheckedFindings();
		if (chosen.Count == 0 || !Ask("تعطيل:" + Names(chosen) + "\r\n\r\nيمكن التراجع من \"استعادة كل شيء\". متابعة؟"))
		{
			return;
		}
		OnFindings(chosen, delegate(Phone p, Finding f) { return f.Package.Length > 0 && p.Quarantine(f.Package); }, false);
	}

	private void RemoveChecked()
	{
		List<Finding> chosen = CheckedFindings();
		if (chosen.Count == 0 || !Ask("حذف نهائي مع كل بيانات التطبيق، ولا يمكن التراجع:" + Names(chosen) + "\r\n\r\nإذا كنت تشك أن أحدا يتجسس عليك فقد يعلم بالحذف. متابعة؟"))
		{
			return;
		}
		OnFindings(chosen, delegate(Phone p, Finding f) { return f.Package.Length > 0 ? p.Uninstall(f.Package) : p.DeleteFile(f.FilePath); }, true);
	}

	private Finding SelectedFinding()
	{
		if (secList.SelectedItems.Count == 0)
		{
			Tell("اضغط على اسم نتيجة في القائمة أولا.", MessageBoxIcon.Information);
			return null;
		}
		return (Finding)secList.SelectedItems[0].Tag;
	}

	// Only the file fingerprint is sent to VirusTotal, never the file itself.
	private void OpenVirusTotal()
	{
		Finding f = SelectedFinding();
		if (f == null)
		{
			return;
		}
		if (f.Hash.Length != 64)
		{
			Tell("لا توجد بصمة لهذا التطبيق. شغل \"فحص الفيروسات والتجسس\" أولا (تطبيقات النظام ليست لها بصمة).", MessageBoxIcon.Information);
			return;
		}
		try
		{
			Process.Start("https://www.virustotal.com/gui/file/" + f.Hash);
		}
		catch (Exception ex)
		{
			Log(ex.Message + "  SHA256: " + f.Hash);
		}
	}

	private void OpenFindingSettings()
	{
		Finding f = SelectedFinding();
		if (f == null || f.Package.Length == 0)
		{
			return;
		}
		Run(delegate
		{
			Connect().OpenAppSettings(f.Package);
		}, null);
	}
}
