using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AndroidBooster;

// Recovered from the released 'device info' and 'contacts' build.
public partial class MainForm
{
	private TabPage contactsPage;

	private ListView contactList;

	private CheckBox fromPhone;

	private CheckBox fromSim;

	private Label contactsFile;

	private TextBox contactSearch;

	private List<Contact> contacts = new List<Contact>();

	private string vcfPath;

	private ListView deviceList;

	private TabPage devicePage;

	private Timer watcher;

	private string watchedSerial = string.Empty;

	private bool watching;

	private int dialogs;

	private TabPage ContactsTab()
	{
		contactsPage = new TabPage("جهات الاتصال");
		FlowLayoutPanel val = Row((DockStyle)1);
		Label val2 = new Label();
		((Control)val2).Text = "1) من الهاتف القديم:";
		((Control)val2).AutoSize = true;
		((Control)val2).Margin = new Padding(4, 11, 4, 0);
		((Control)val).Controls.Add((Control)(object)val2);
		fromPhone = Option(val, "أرقام الهاتف", on: true);
		fromSim = Option(val, "أرقام الشريحة SIM", on: true);
		MakeButton(val, "تحميل الأرقام وحفظها", delegate
		{
			ExportContacts();
		});
		FlowLayoutPanel val3 = Row((DockStyle)1);
		Label val4 = new Label();
		((Control)val4).Text = "2) إلى الهاتف الجديد:";
		((Control)val4).AutoSize = true;
		((Control)val4).Margin = new Padding(4, 11, 4, 0);
		((Control)val3).Controls.Add((Control)(object)val4);
		MakeButton(val3, "فتح ملف محفوظ", delegate
		{
			OpenContacts();
		});
		MakeButton(val3, "إرسال الملف للهاتف المتصل", delegate
		{
			SendContacts();
		});
		FlowLayoutPanel val5 = Row((DockStyle)1);
		Label val6 = new Label();
		((Control)val6).Text = "بحث:";
		((Control)val6).AutoSize = true;
		((Control)val6).Margin = new Padding(4, 7, 2, 0);
		((Control)val5).Controls.Add((Control)(object)val6);
		contactSearch = new TextBox();
		((Control)contactSearch).Width = 220;
		((Control)contactSearch).TextChanged += delegate
		{
			FillContacts();
		};
		((Control)val5).Controls.Add((Control)(object)contactSearch);
		contactsFile = new Label();
		((Control)contactsFile).AutoSize = true;
		((Control)contactsFile).Margin = new Padding(12, 7, 4, 0);
		((Control)contactsFile).Text = "لا يوجد ملف بعد.";
		((Control)val5).Controls.Add((Control)(object)contactsFile);
		contactList = new ListView();
		((Control)contactList).Dock = (DockStyle)5;
		contactList.View = (View)1;
		contactList.FullRowSelect = true;
		contactList.RightToLeftLayout = true;
		contactList.Columns.Add("الاسم", 280);
		contactList.Columns.Add("الأرقام", 360);
		contactList.Columns.Add("المصدر", 100);
		((Control)contactsPage).Controls.Add((Control)(object)contactList);
		((Control)contactsPage).Controls.Add((Control)(object)val5);
		((Control)contactsPage).Controls.Add((Control)(object)val3);
		((Control)contactsPage).Controls.Add((Control)(object)val);
		return contactsPage;
	}

	private void FillContacts()
	{
		string text = ((Control)contactSearch).Text.Trim().ToLowerInvariant();
		contactList.BeginUpdate();
		contactList.Items.Clear();
		foreach (Contact contact in contacts)
		{
			if (text.Length <= 0 || (contact.Name + " " + contact.Numbers).ToLowerInvariant().IndexOf(text) >= 0)
			{
				ListViewItem val = new ListViewItem((contact.Name.Length > 0) ? contact.Name : "(بدون اسم)");
				val.SubItems.Add("\u200e" + contact.Numbers);
				val.SubItems.Add(contact.Source);
				contactList.Items.Add(val);
			}
		}
		contactList.EndUpdate();
	}

	private void ShowFile(string path)
	{
		vcfPath = path;
		((Control)contactsFile).Text = Path.GetFileName(path) + "  -  " + contacts.Count + " جهة اتصال";
		FillContacts();
	}

	private static void Merge(List<Contact> into, Dictionary<string, bool> seen, List<Contact> found)
	{
		foreach (Contact item in found)
		{
			List<string> list = new List<string>();
			foreach (string[] phone in item.Phones)
			{
				list.Add(Contact.Digits(phone[1]));
			}
			list.Sort(string.CompareOrdinal);
			string key = item.Name + "|" + string.Join(",", list.ToArray());
			if (!seen.ContainsKey(key))
			{
				seen[key] = true;
				into.Add(item);
			}
		}
	}

	private void ExportContacts()
	{
		bool wantPhone = fromPhone.Checked;
		bool wantSim = fromSim.Checked;
		if (!wantPhone && !wantSim)
		{
			Tell("اختر أرقام الهاتف أو الشريحة.", (MessageBoxIcon)64);
			return;
		}
		List<Contact> found = new List<Contact>();
		List<string> problems = new List<string>();
		Run(delegate
		{
			Phone phone = Connect();
			Log("جار\u064d قراءة جهات الاتصال...");
			Dictionary<string, bool> seen = new Dictionary<string, bool>();
			if (wantPhone)
			{
				List<Contact> list = phone.PhoneContacts();
				if (list == null)
				{
					problems.Add("رفض الهاتف قراءة أرقام الهاتف. في شاومي فعل \"تصحيح USB (إعدادات الأمان)\".");
				}
				else
				{
					Merge(found, seen, list);
				}
			}
			if (wantSim)
			{
				List<Contact> list2 = phone.SimContacts();
				if (list2 == null)
				{
					problems.Add("تعذرت قراءة الشريحة من الحاسوب على هذا الهاتف. انسخ أرقامها إلى الهاتف من تطبيق جهات الاتصال ثم أعد التحميل.");
				}
				else
				{
					Merge(found, seen, list2);
				}
			}
		}, delegate
		{
			foreach (string item in problems)
			{
				Log(item);
			}
			if (found.Count == 0)
			{
				Tell((problems.Count > 0) ? string.Join("\r\n", problems.ToArray()) : "لم يتم العثور على أرقام.", (MessageBoxIcon)48);
			}
			else
			{
				found.Sort((Contact a, Contact b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCulture));
				SaveContacts(found, problems);
			}
		});
	}

	private void SaveContacts(List<Contact> found, List<string> problems)
	{
		SaveFileDialog val = new SaveFileDialog();
		((FileDialog)val).Title = "حفظ " + found.Count + " جهة اتصال";
		((FileDialog)val).Filter = "vCard (*.vcf)|*.vcf";
		((FileDialog)val).FileName = "contacts_" + DateTime.Now.ToString("yyyy-MM-dd_HHmm") + ".vcf";
		if ((int)Show((CommonDialog)(object)val) != 1)
		{
			return;
		}
		try
		{
			VCard.Save(((FileDialog)val).FileName, found);
		}
		catch (Exception ex)
		{
			Tell(ex.Message, (MessageBoxIcon)48);
			return;
		}
		contacts = found;
		ShowFile(((FileDialog)val).FileName);
		string text = "تم حفظ " + found.Count + " جهة اتصال في:\r\n" + ((FileDialog)val).FileName;
		try
		{
			string path = Path.ChangeExtension(((FileDialog)val).FileName, ".csv");
			if (!File.Exists(path))
			{
				VCard.SaveCsv(path, found);
				text += "\r\nومعه نسخة CSV تفتح في Excel.";
			}
		}
		catch (Exception ex2)
		{
			Log(ex2.Message);
		}
		if (problems.Count > 0)
		{
			text = text + "\r\n\r\nتنبيه:\r\n" + string.Join("\r\n", problems.ToArray());
		}
		Log("تم حفظ الأرقام: " + ((FileDialog)val).FileName);
		Tell(text, (MessageBoxIcon)((problems.Count > 0) ? 48 : 64));
	}

	private void OpenContacts()
	{
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).Filter = "vCard (*.vcf)|*.vcf";
		if ((int)Show((CommonDialog)(object)val) != 1)
		{
			return;
		}
		try
		{
			List<Contact> list = VCard.Load(((FileDialog)val).FileName);
			if (list.Count == 0)
			{
				Tell("هذا الملف لا يحتوي على جهات اتصال.", (MessageBoxIcon)48);
				return;
			}
			contacts = list;
			ShowFile(((FileDialog)val).FileName);
		}
		catch (Exception ex)
		{
			Tell(ex.Message, (MessageBoxIcon)48);
		}
	}

	private void SendContacts()
	{
		if (vcfPath == null || !File.Exists(vcfPath))
		{
			Tell("حمل الأرقام من الهاتف القديم أو افتح ملفا\u064b محفوظا\u064b أولا\u064b.", (MessageBoxIcon)64);
			return;
		}
		string path = vcfPath;
		string name = string.Empty;
		Phone p = null;
		Run(delegate
		{
			p = Connect();
			name = p.ReadName();
		}, delegate
		{
			if (Ask("إرسال " + contacts.Count + " جهة اتصال إلى الهاتف:\r\n" + name + "\r\n\r\nمتابعة؟"))
			{
				string remote = "contacts_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".vcf";
				bool sent = false;
				bool opened = false;
				Run(delegate
				{
					sent = p.SendContacts(path, remote, out opened);
				}, delegate
				{
					if (!sent)
					{
						Tell("فشل الإرسال. راجع السجل.", (MessageBoxIcon)48);
					}
					else
					{
						Log("تم إرسال الملف إلى Download/" + remote);
						Tell("وصل الملف إلى مجلد Download في الهاتف باسم:\r\n" + remote + "\r\n\r\n" + (opened ? "انظر إلى شاشة الهاتف ووافق على الاستيراد.\r\nإذا لم يظهر شيء: " : "لإكمال الإضافة: ") + "افتح تطبيق جهات الاتصال > استيراد من ملف \u200e.vcf > اختر هذا الملف.", (MessageBoxIcon)64);
					}
				});
			}
		});
	}

	private DialogResult Show(CommonDialog dialog)
	{
		dialogs++;
		try
		{
			return dialog.ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			dialogs--;
		}
	}

	private TabPage DeviceTab()
	{
		devicePage = new TabPage("معلومات الهاتف");
		deviceList = new ListView();
		((Control)deviceList).Dock = (DockStyle)5;
		deviceList.View = (View)1;
		deviceList.FullRowSelect = true;
		deviceList.GridLines = true;
		deviceList.RightToLeftLayout = true;
		deviceList.Columns.Add("المعلومة", 220);
		deviceList.Columns.Add("القيمة", 520);
		FlowLayoutPanel val = Row((DockStyle)1);
		MakeButton(val, "تحديث المعلومات", delegate
		{
			ReadDevice();
		});
		MakeButton(val, "حفظ في ملف", delegate
		{
			SaveDeviceInfo();
		});
		((Control)devicePage).Controls.Add((Control)(object)deviceList);
		((Control)devicePage).Controls.Add((Control)(object)val);
		return devicePage;
	}

	private void ReadDevice()
	{
		List<string[]> items = null;
		Run(delegate
		{
			items = Connect().FullInfo();
		}, delegate
		{
			deviceList.Items.Clear();
			foreach (string[] item in items)
			{
				ListViewItem val = new ListViewItem(item[0]);
				val.SubItems.Add(item[1]);
				deviceList.Items.Add(val);
			}
			((Control)status).Text = "متصل: " + items[0][1] + " " + items[2][1];
			Log("تم قراءة معلومات الهاتف.");
		});
	}

	private void SaveDeviceInfo()
	{
		if (deviceList.Items.Count == 0)
		{
			Tell("وصل الهاتف أولا\u064b.", (MessageBoxIcon)64);
			return;
		}
		SaveFileDialog val = new SaveFileDialog();
		((FileDialog)val).Filter = "Text (*.txt)|*.txt";
		((FileDialog)val).FileName = "phone_info.txt";
		if ((int)Show((CommonDialog)(object)val) != 1)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ListViewItem item in deviceList.Items)
		{
			ListViewItem val2 = item;
			stringBuilder.Append(val2.Text + ": " + val2.SubItems[1].Text + "\r\n");
		}
		try
		{
			File.WriteAllText(((FileDialog)val).FileName, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Tell(ex.Message, (MessageBoxIcon)48);
		}
	}

	private void StartWatching()
	{
		watcher = new Timer();
		watcher.Interval = 2500;
		watcher.Tick += delegate
		{
			if (!watching && !busy && dialogs <= 0 && adb != null)
			{
				watching = true;
				BackgroundWorker backgroundWorker = new BackgroundWorker();
				backgroundWorker.DoWork += delegate(object s, DoWorkEventArgs e)
				{
					e.Result = adb.Devices();
				};
				backgroundWorker.RunWorkerCompleted += delegate(object s, RunWorkerCompletedEventArgs e)
				{
					watching = false;
					if (!((Control)this).IsDisposed && !busy && dialogs == 0 && e.Error == null)
					{
						OnDevices((Dictionary<string, string>)e.Result);
					}
				};
				backgroundWorker.RunWorkerAsync();
			}
		};
		watcher.Start();
	}

	private void OnDevices(Dictionary<string, string> devices)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> device in devices)
		{
			if (device.Value == "device")
			{
				list.Add(device.Key);
			}
		}
		string text = ((list.Count == 1) ? list[0] : string.Empty);
		if (text.Length == 0)
		{
			((Control)status).Text = (devices.ContainsValue("unauthorized") ? "وافق على \"السماح بتصحيح USB\" على شاشة الهاتف." : ((list.Count > 1) ? "وصل هاتفا\u064b واحدا\u064b فقط." : "وصل الهاتف بكابل USB."));
		}
		if (!(text == watchedSerial))
		{
			watchedSerial = text;
			deviceList.Items.Clear();
			((TextBoxBase)info).Clear();
			apps.Clear();
			ShowApps();
			bgApps.Clear();
			bgChosen.Clear();
			FillBackground();
			if (text.Length > 0)
			{
				tabs.SelectedTab = ((tabs.SelectedTab == contactsPage) ? contactsPage : devicePage);
				ReadDevice();
			}
		}
	}
}
