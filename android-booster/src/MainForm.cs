using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AndroidBooster;

public partial class MainForm : Form
{
	private delegate void Work();

	private delegate void AppAction(Phone p, AppEntry a, Dictionary<string, bool> guarded);

	private readonly string appDir = AppDomain.CurrentDomain.BaseDirectory;

	private Adb adb;

	private BloatList bloat;

	private Phone phone;

	private bool busy;

	private List<AppEntry> apps = new List<AppEntry>();

	private Label status;

	private TabControl tabs;

	private TextBox info;

	private TextBox log;

	private TextBox description;

	private TextBox search;

	private CheckBox optAnimations;

	private CheckBox optCache;

	private CheckBox optAds;

	private CheckBox optCompile;

	private ComboBox filter;

	private ListView list;

	private ProgressBar progress;

	private readonly List<Control> actions = new List<Control>();

	public MainForm()
	{
		((Control)this).SuspendLayout();
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Control)this).Text = "مسر\u0651ع أندرويد - نسخة محمولة";
		((Control)this).Font = new Font("Tahoma", 9.5f);
		((Form)this).ClientSize = new Size(860, 620);
		((Control)this).MinimumSize = new Size(760, 560);
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).RightToLeft = (RightToLeft)1;
		((Form)this).RightToLeftLayout = true;
		try
		{
			((Form)this).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch (ArgumentException)
		{
		}
		BuildUi();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private Button MakeButton(FlowLayoutPanel parent, string text, EventHandler click)
	{
		Button val = new Button();
		((Control)val).Text = text;
		((Control)val).AutoSize = true;
		((Control)val).MinimumSize = new Size(120, 32);
		((Control)val).Margin = new Padding(4);
		((Control)val).Click += click;
		((Control)parent).Controls.Add((Control)(object)val);
		actions.Add((Control)(object)val);
		return val;
	}

	private static FlowLayoutPanel Row(DockStyle dock)
	{
		FlowLayoutPanel val = new FlowLayoutPanel();
		((Control)val).Dock = dock;
		((Control)val).AutoSize = true;
		((Control)val).Padding = new Padding(4);
		return val;
	}

	private static TextBox ReadOnlyBox(DockStyle dock)
	{
		TextBox val = new TextBox();
		((TextBoxBase)val).Multiline = true;
		((TextBoxBase)val).ReadOnly = true;
		val.ScrollBars = (ScrollBars)2;
		((Control)val).BackColor = Color.White;
		((Control)val).Dock = dock;
		return val;
	}

	private void BuildUi()
	{
		status = new Label();
		((Control)status).Text = "وص\u0651ل الهاتف بكابل USB ثم اضغط \"فحص الهاتف\".";
		((Control)status).Dock = (DockStyle)1;
		((Control)status).Height = 36;
		status.TextAlign = (ContentAlignment)32;
		((Control)status).Font = new Font("Tahoma", 11f, (FontStyle)1);
		((Control)status).BackColor = Color.FromArgb(225, 240, 255);
		tabs = new TabControl();
		((Control)tabs).Dock = (DockStyle)5;
		tabs.RightToLeftLayout = true;
		tabs.TabPages.Add(DeviceTab());
		tabs.TabPages.Add(SpeedTab());
		tabs.TabPages.Add(AppsTab());
		tabs.TabPages.Add(BackgroundTab());
		tabs.TabPages.Add(SecurityTab());
		tabs.TabPages.Add(ContactsTab());
		tabs.TabPages.Add(HelpTab());
		log = ReadOnlyBox((DockStyle)2);
		((Control)log).Height = 130;
		progress = new ProgressBar();
		((Control)progress).Dock = (DockStyle)2;
		((Control)progress).Height = 8;
		progress.Style = (ProgressBarStyle)2;
		((Control)progress).Visible = false;
		((Control)this).Controls.Add((Control)tabs);
		((Control)this).Controls.Add((Control)progress);
		((Control)this).Controls.Add((Control)log);
		((Control)this).Controls.Add((Control)status);
	}

	private CheckBox Option(FlowLayoutPanel parent, string text, bool on)
	{
		CheckBox val = new CheckBox();
		((Control)val).Text = text;
		val.Checked = on;
		((Control)val).AutoSize = true;
		((Control)val).Margin = new Padding(6, 4, 6, 4);
		((Control)parent).Controls.Add((Control)(object)val);
		actions.Add((Control)(object)val);
		return val;
	}

	private TabPage SpeedTab()
	{
		TabPage val = new TabPage("التسريع");
		FlowLayoutPanel val2 = Row((DockStyle)1);
		val2.FlowDirection = (FlowDirection)1;
		val2.WrapContents = false;
		optAnimations = Option(val2, "تسريع حركات الانتقال (0.5x)", on: true);
		optCache = Option(val2, "مسح الملفات المؤقتة لكل التطبيقات (لا يحذف صورك ولا بياناتك)", on: true);
		optAds = Option(val2, "تعطيل تطبيقات الإعلانات والتتبع المثبتة مسبقا\u064b", on: true);
		optCompile = Option(val2, "تحسين التطبيقات ART (بطيء: 5 إلى 30 دقيقة، وتأثيره محدود)", on: false);
		FlowLayoutPanel val3 = Row((DockStyle)1);
		MakeButton(val3, "فحص الهاتف", delegate
		{
			Diagnose();
		});
		Button val4 = MakeButton(val3, "تسريع آمن الآن", delegate
		{
			Boost();
		});
		((ButtonBase)val4).FlatStyle = (FlatStyle)0;
		((ButtonBase)val4).UseVisualStyleBackColor = false;
		((Control)val4).BackColor = Color.FromArgb(40, 150, 70);
		((Control)val4).ForeColor = Color.White;
		((Control)val4).Font = new Font("Tahoma", 10f, (FontStyle)1);
		MakeButton(val3, "استعادة كل شيء", delegate
		{
			UndoAll();
		});
		MakeButton(val3, "إعادة تشغيل الهاتف", delegate
		{
			Reboot();
		});
		info = ReadOnlyBox((DockStyle)5);
		((Control)val).Controls.Add((Control)(object)info);
		((Control)val).Controls.Add((Control)(object)val3);
		((Control)val).Controls.Add((Control)(object)val2);
		return val;
	}

	private TabPage AppsTab()
	{
		TabPage val = new TabPage("التطبيقات");
		FlowLayoutPanel val2 = Row((DockStyle)1);
		filter = new ComboBox();
		filter.DropDownStyle = (ComboBoxStyle)2;
		((Control)filter).Width = 260;
		filter.Items.AddRange(new object[5] { "مقترح إزالتها (راجعها قبل التعطيل)", "تطبيقات النظام", "تطبيقاتي", "المعط\u0651لة أو المزالة", "الكل" });
		((ListControl)filter).SelectedIndex = 0;
		filter.SelectedIndexChanged += delegate
		{
			ShowApps();
		};
		((Control)val2).Controls.Add((Control)(object)filter);
		actions.Add((Control)(object)filter);
		Label val3 = new Label();
		((Control)val3).Text = "بحث:";
		((Control)val3).AutoSize = true;
		((Control)val3).Margin = new Padding(8, 6, 2, 0);
		((Control)val2).Controls.Add((Control)(object)val3);
		search = new TextBox();
		((Control)search).Width = 180;
		((Control)search).RightToLeft = (RightToLeft)0;
		((Control)search).TextChanged += delegate
		{
			ShowApps();
		};
		((Control)val2).Controls.Add((Control)(object)search);
		actions.Add((Control)(object)search);
		MakeButton(val2, "تحميل القائمة", delegate
		{
			LoadApps();
		});
		list = new ListView();
		((Control)list).Dock = (DockStyle)5;
		list.View = (View)1;
		list.CheckBoxes = true;
		list.FullRowSelect = true;
		list.HideSelection = false;
		list.RightToLeftLayout = true;
		list.Columns.Add("التطبيق (الحزمة)", 420);
		list.Columns.Add("النوع", 80);
		list.Columns.Add("التقييم", 110);
		list.Columns.Add("الحالة", 110);
		list.SelectedIndexChanged += delegate
		{
			ShowDescription();
		};
		actions.Add((Control)(object)list);
		description = ReadOnlyBox((DockStyle)2);
		((Control)description).Height = 70;
		((Control)description).RightToLeft = (RightToLeft)0;
		FlowLayoutPanel val4 = Row((DockStyle)2);
		MakeButton(val4, "تعطيل المحدد", delegate
		{
			DisableChecked();
		});
		MakeButton(val4, "استعادة المحدد", delegate
		{
			EnableChecked();
		});
		MakeButton(val4, "منع العمل بالخلفية", delegate
		{
			BackgroundChecked(restrict: true);
		});
		MakeButton(val4, "السماح بالخلفية", delegate
		{
			BackgroundChecked(restrict: false);
		});
		((Control)val).Controls.Add((Control)(object)list);
		((Control)val).Controls.Add((Control)(object)val2);
		((Control)val).Controls.Add((Control)(object)description);
		((Control)val).Controls.Add((Control)(object)val4);
		return val;
	}

	private TabPage HelpTab()
	{
		TabPage val = new TabPage("طريقة الاستعمال");
		TextBox val2 = ReadOnlyBox((DockStyle)5);
		((Control)val2).Text = string.Join("\r\n", new string[] { "1) في الهاتف: الإعدادات > حول الهاتف > اضغط على \"رقم الإصدار\" (Build number) سبع مرات.", "2) ارجع إلى الإعدادات > خيارات المطور > فع\u0651ل \"تصحيح أخطاء USB\".", "3) في هواتف شاومي فع\u0651ل أيضا\u064b \"تصحيح USB (إعدادات الأمان)\".", "4) وص\u0651ل الهاتف بالكابل، ثم وافق على رسالة \"السماح بتصحيح USB\" التي تظهر على شاشة الهاتف.", "لإيقاف التشغيل التلقائي أو تحسين البطارية: افتح تبويب \"الخلفية والتشغيل التلقائي\"، اختر الخيار، ابحث عن التطبيق وعلمه ثم اضغط الزر الأخضر.", "لنقل الأرقام: في تبويب \"جهات الاتصال\" حملها من الهاتف القديم واحفظ الملف، ثم وصل الهاتف الجديد واضغط \"إرسال الملف\".", "5) اضغط \"فحص الهاتف\"، ثم \"تسريع آمن الآن\"، ثم أعد تشغيل الهاتف.", string.Empty, "إذا لم يظهر الهاتف على ويندوز 7: ثب\u0651ت تعريف USB الخاص بالشركة (مثل Samsung USB Driver)", "أو تعريف Google USB Driver، وجر\u0651ب كابلا\u064b آخر ومنفذ USB 2.0.", string.Empty, "للأمان: كل تغيير ي\u064fسج\u064e\u0651ل في مجلد backup، وزر \"استعادة كل شيء\" يرجعه.", "لا تحذف مجلد backup. التطبيقات المهمة للنظام محمية ولا يمكن تعطيلها.", string.Empty, "مهم: لا يستطيع أي برنامج أن يجعل هاتفا\u064b قديما\u064b لا يعلق أبدا\u064b. هذا البرنامج يزيل الحمل الزائد فقط." });
		((Control)val).Controls.Add((Control)val2);
		return val;
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		Run(delegate
		{
			bloat = new BloatList(Path.Combine(appDir, "data"));
			if (bloat.Count == 0)
			{
				Log("تنبيه: ملف data\\uad.tsv مفقود. فك ضغط البرنامج كاملا\u064b.");
			}
			adb = Adb.Locate(appDir);
			if (adb == null)
			{
				throw new InvalidOperationException("تعذر تشغيل adb\\adb.exe. فك ضغط الملف كاملا\u064b في مجلد عادي ثم أعد المحاولة.");
			}
			adb.StartServer();
			Log("جاهز.");
		}, StartWatching);
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (busy && (int)MessageBox.Show((IWin32Window)(object)this, "هناك عملية قيد التنفيذ. هل تريد الإغلاق؟", ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)48) != 6)
		{
			((CancelEventArgs)(object)e).Cancel = true;
		}
		base.OnFormClosing(e);
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		base.OnFormClosed(e);
		if (watcher != null)
		{
			watcher.Stop();
		}
		try
		{
			if (adb != null)
			{
				adb.Exec("kill-server", 5000);
			}
		}
		catch (Exception)
		{
		}
	}

	private void Log(string message)
	{
		if (!((Control)this).IsDisposed)
		{
			if (((Control)this).InvokeRequired)
			{
				((Control)this).BeginInvoke((Delegate)new Logger(Log), new object[1] { message });
			}
			else
			{
				((TextBoxBase)log).AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message.Replace("\n", "\r\n") + "\r\n");
			}
		}
	}

	private void SetBusy(bool value)
	{
		busy = value;
		((Control)progress).Visible = value;
		foreach (Control action in actions)
		{
			action.Enabled = !value;
		}
		if (!value)
		{
			((Control)this).Invalidate(true);
		}
	}

	private void Run(Work background, Work after)
	{
		if (busy)
		{
			return;
		}
		SetBusy(value: true);
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.DoWork += delegate
		{
			background();
		};
		backgroundWorker.RunWorkerCompleted += delegate(object s, RunWorkerCompletedEventArgs e)
		{
			if (!((Control)this).IsDisposed)
			{
				SetBusy(value: false);
				if (e.Error != null)
				{
					Log(e.Error.Message);
					Tell(e.Error.Message, (MessageBoxIcon)48);
				}
				else if (after != null)
				{
					after();
				}
			}
		};
		backgroundWorker.RunWorkerAsync();
	}

	private void Tell(string message, MessageBoxIcon icon)
	{
		dialogs++;
		MessageBox.Show((IWin32Window)this, message, ((Control)this).Text, (MessageBoxButtons)0, icon, (MessageBoxDefaultButton)0, (MessageBoxOptions)1572864);
		dialogs--;
	}

	private bool Ask(string message)
	{
		dialogs++;
		bool result = (int)MessageBox.Show((IWin32Window)this, message, ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256, (MessageBoxOptions)1572864) == 6;
		dialogs--;
		return result;
	}

	private Phone Connect()
	{
		if (adb == null)
		{
			throw new InvalidOperationException("adb غير متوفر.");
		}
		Dictionary<string, string> dictionary = adb.Devices();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (item.Value == "device")
			{
				list.Add(item.Key);
			}
		}
		if (list.Count == 0)
		{
			if (dictionary.ContainsValue("unauthorized"))
			{
				throw new InvalidOperationException("انظر إلى شاشة الهاتف ووافق على \"السماح بتصحيح USB\" ثم أعد المحاولة.");
			}
			throw new InvalidOperationException("لم يتم العثور على هاتف. تأكد من الكابل وتفعيل \"تصحيح USB\" وتثبيت تعريف USB (راجع تبويب طريقة الاستعمال).");
		}
		if (list.Count > 1)
		{
			throw new InvalidOperationException("وص\u0651ل هاتفا\u064b واحدا\u064b فقط.");
		}
		adb.Serial = list[0];
		string serial = adb.Serial;
		foreach (char c in serial)
		{
			if (!char.IsLetterOrDigit(c) && "-_.:".IndexOf(c) < 0)
			{
				throw new InvalidOperationException("رقم تسلسلي غير متوقع للجهاز.");
			}
		}
		phone = new Phone(adb, new Journal(Path.Combine(appDir, "backup"), adb.Serial), Log, bloat.Unsafe);
		return phone;
	}

	private void Diagnose()
	{
		DeviceInfo d = null;
		Run(delegate
		{
			Log("جار\u064d فحص الهاتف...");
			d = Connect().ReadInfo();
		}, delegate
		{
			((Control)status).Text = "متصل: " + d.Name + "  -  أندرويد " + d.Android;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("الذاكرة (RAM): المتاح {0:0.0} من {1:0.0} جيجابايت\r\n", d.RamFreeGb, d.RamTotalGb);
			if (d.DiskTotalGb > 0.0)
			{
				stringBuilder.AppendFormat("التخزين: المتاح {0:0.0} من {1:0.0} جيجابايت\r\n", d.DiskFreeGb, d.DiskTotalGb);
			}
			stringBuilder.AppendFormat("حرارة البطارية: {0:0.0} درجة\r\n\r\n", d.BatteryTemp);
			stringBuilder.Append("التشخيص:\r\n");
			foreach (string item in Phone.Advice(d))
			{
				stringBuilder.Append("- " + item + "\r\n");
			}
			stringBuilder.Append("\r\nأكثر العمليات استهلاكا\u064b للذاكرة:\r\n");
			foreach (string item2 in d.TopMemory)
			{
				stringBuilder.Append("\u200e" + item2 + "\r\n");
			}
			((Control)info).Text = stringBuilder.ToString();
			Log("انتهى الفحص.");
		});
	}

	private void Boost()
	{
		bool animations = optAnimations.Checked;
		bool cache = optCache.Checked;
		bool ads = optAds.Checked;
		bool compile = optCompile.Checked;
		if (!animations && !cache && !ads && !compile)
		{
			return;
		}
		Phone p = null;
		List<string> targets = new List<string>();
		Run(delegate
		{
			p = Connect();
			if (!ads)
			{
				return;
			}
			foreach (AppEntry item in p.Apps())
			{
				if (bloat.SafeAds.ContainsKey(item.Package) && !item.Removed && !item.Disabled && !item.Protected)
				{
					targets.Add(item.Package);
				}
			}
		}, delegate
		{
			StringBuilder stringBuilder = new StringBuilder("سيتم تنفيذ ما يلي:\r\n");
			if (animations)
			{
				stringBuilder.Append("- تسريع الحركات\r\n");
			}
			if (cache)
			{
				stringBuilder.Append("- مسح الملفات المؤقتة\r\n");
			}
			if (compile)
			{
				stringBuilder.Append("- تحسين ART (بطيء)\r\n");
			}
			if (ads && targets.Count == 0)
			{
				stringBuilder.Append("- لا توجد تطبيقات إعلانات معروفة على هذا الهاتف\r\n");
			}
			else if (ads)
			{
				stringBuilder.AppendFormat("- تعطيل {0} من تطبيقات الإعلانات والتتبع\r\n", targets.Count);
				foreach (string item2 in targets)
				{
					stringBuilder.Append("     " + bloat.SafeAds[item2] + "\r\n");
				}
			}
			if (Ask(string.Concat(stringBuilder, "\r\nهل تريد المتابعة؟")))
			{
				Run(delegate
				{
					if (animations)
					{
						p.SetAnimations("0.5");
					}
					if (targets.Count > 0)
					{
						Dictionary<string, bool> guarded = p.ProtectedPackages();
						foreach (string item3 in targets)
						{
							p.Disable(item3, guarded);
						}
					}
					if (cache)
					{
						p.TrimCaches();
					}
					if (compile)
					{
						p.Compile();
					}
				}, delegate
				{
					Log("انتهى التسريع.");
					Tell("انتهى. ي\u064fنصح بإعادة تشغيل الهاتف الآن.", (MessageBoxIcon)64);
				});
			}
		});
	}

	private void UndoAll()
	{
		if (!Ask("سيتم إرجاع كل ما غي\u0651ره البرنامج على هذا الهاتف (ما عدا الملفات المؤقتة). متابعة؟"))
		{
			return;
		}
		int failed = 0;
		int total = 0;
		Run(delegate
		{
			Phone phone = Connect();
			total = phone.Journal.Count;
			failed = phone.UndoAll();
		}, delegate
		{
			if (total == 0)
			{
				Tell("لا توجد تغييرات مسجلة لهذا الهاتف.", (MessageBoxIcon)64);
			}
			else if (failed == 0)
			{
				Tell("تمت استعادة كل التغييرات.", (MessageBoxIcon)64);
			}
			else
			{
				Tell("تعذرت استعادة " + failed + " من التغييرات. راجع السجل ثم أعد المحاولة.", (MessageBoxIcon)48);
			}
		});
	}

	private void Reboot()
	{
		if (Ask("إعادة تشغيل الهاتف الآن؟"))
		{
			Run(delegate
			{
				Connect().Reboot();
				Log("تم إرسال أمر إعادة التشغيل.");
			}, null);
		}
	}

	private void LoadApps()
	{
		List<AppEntry> loaded = null;
		Run(delegate
		{
			loaded = Connect().Apps();
		}, delegate
		{
			apps = loaded;
			ShowApps();
			Log("تم تحميل " + apps.Count + " تطبيقا\u064b.");
		});
	}

	private static string Rating(BloatInfo b)
	{
		if (b == null)
		{
			return "غير معروف";
		}
		return b.Removal switch
		{
			"Recommended" => "آمن غالبا\u064b", 
			"Advanced" => "للمتقدمين", 
			"Expert" => "خط\u0650ر: للخبراء", 
			"Unsafe" => "خطر جدا\u064b", 
			_ => b.Removal, 
		};
	}

	private void ShowApps()
	{
		if (list == null)
		{
			return;
		}
		string text = ((Control)search).Text.Trim().ToLowerInvariant();
		list.BeginUpdate();
		list.Items.Clear();
		((TextBoxBase)description).Clear();
		foreach (AppEntry app in apps)
		{
			BloatInfo bloatInfo = bloat.Find(app.Package);
			if (((ListControl)filter).SelectedIndex switch
			{
				0 => app.System && !app.Protected && !app.Removed && !app.Disabled && bloatInfo != null && bloatInfo.Removal == "Recommended", 
				1 => app.System, 
				2 => !app.System, 
				3 => app.Disabled || app.Removed, 
				_ => true, 
			} && (text.Length <= 0 || app.Package.ToLowerInvariant().IndexOf(text) >= 0))
			{
				ListViewItem val = new ListViewItem(app.Package);
				val.SubItems.Add((!app.System) ? "مستخدم" : "نظام");
				val.SubItems.Add(Rating(bloatInfo));
				val.SubItems.Add(app.Removed ? "م\u064fزال" : (app.Disabled ? "معط\u0651ل" : ((!app.Protected) ? "مفع\u0651ل" : "محمي")));
				val.Tag = app;
				if (app.Protected)
				{
					val.ForeColor = Color.Gray;
				}
				list.Items.Add(val);
			}
		}
		list.EndUpdate();
	}

	private void ShowDescription()
	{
		if (list.SelectedItems.Count != 0)
		{
			string text = list.SelectedItems[0].Text;
			BloatInfo bloatInfo = bloat.Find(text);
			string text2 = ((bloatInfo != null) ? bloatInfo.Description : "No description for this package.");
			if (bloat.SafeAds.ContainsKey(text))
			{
				text2 = bloat.SafeAds[text] + "\r\n" + text2;
			}
			((Control)description).Text = text + "\r\n" + text2;
		}
	}

	private List<AppEntry> Checked()
	{
		List<AppEntry> list = new List<AppEntry>();
		foreach (ListViewItem checkedItem in this.list.CheckedItems)
		{
			ListViewItem val = checkedItem;
			list.Add((AppEntry)val.Tag);
		}
		if (list.Count == 0)
		{
			Tell("ضع علامة بجانب التطبيقات أولا\u064b.", (MessageBoxIcon)64);
		}
		return list;
	}

	private void DisableChecked()
	{
		List<AppEntry> list = Checked();
		if (list.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (AppEntry item in list)
		{
			BloatInfo bloatInfo = bloat.Find(item.Package);
			if (item.System && (bloatInfo == null || bloatInfo.Removal != "Recommended"))
			{
				num++;
			}
		}
		string text = "تعطيل " + list.Count + " من التطبيقات؟";
		if (num > 0)
		{
			string text2 = text;
			text = text2 + "\r\n\r\nتحذير: منها " + num + " من تطبيقات النظام غير المصنفة آمنة، وتعطيلها قد يوقف ميزات مهمة.";
		}
		if (Ask(text))
		{
			OnChosen(list, delegate(Phone p, AppEntry a, Dictionary<string, bool> guarded)
			{
				p.Disable(a.Package, guarded);
			});
		}
	}

	private void EnableChecked()
	{
		List<AppEntry> list = Checked();
		if (list.Count != 0)
		{
			OnChosen(list, delegate(Phone p, AppEntry a, Dictionary<string, bool> guarded)
			{
				p.Enable(a.Package);
			});
		}
	}

	private void BackgroundChecked(bool restrict)
	{
		List<AppEntry> list = Checked();
		if (list.Count == 0 || (restrict && !Ask("منع العمل بالخلفية قد يؤخر الإشعارات (مثل واتساب) أو المنبه. متابعة؟")))
		{
			return;
		}
		OnChosen(list, delegate(Phone p, AppEntry a, Dictionary<string, bool> guarded)
		{
			if (restrict)
			{
				p.RestrictBackground(a.Package, guarded);
			}
			else
			{
				p.AllowBackground(a.Package);
			}
		});
	}

	private void OnChosen(List<AppEntry> chosen, AppAction action)
	{
		List<AppEntry> loaded = null;
		Run(delegate
		{
			Phone phone = Connect();
			Dictionary<string, bool> guarded = phone.ProtectedPackages();
			foreach (AppEntry item in chosen)
			{
				action(phone, item, guarded);
			}
			loaded = phone.Apps();
		}, delegate
		{
			apps = loaded;
			ShowApps();
		});
	}
}
