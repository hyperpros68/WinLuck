using CustomControls.RJControls;
using iTextSharp.text.pdf;
using iTextSharp.text;
using iTextSharp;
using LuckKiosk.Info;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WCFService;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Drawing.Printing;
using DispLuck.Info;
using LuckKiosk.dialog;
using System.Timers;
using Org.BouncyCastle.Asn1.Ocsp;
using Newtonsoft.Json.Linq;

namespace LuckKiosk {
	public partial class MainFormV1 : Form, MessageService.IEvent {
		public int ato_amount = 0;

		TimeSpan PointMin = new TimeSpan(0, 0, 0, 40);

		public	MessageService mMessageService = null;


		// -----------------------------------------------
		int		pad_x	= 4;
		int		pad_y	= 10;
		// -----------------------------------------------

		public MainFormV1() {
			InitializeComponent();
			//윈도우테두리제거방법
			//this.WindowState = FormWindowState.Maximized;
			this.FormBorderStyle = FormBorderStyle.None;
		}

		private void MainFormV1_Paint(object sender, PaintEventArgs e) {
			int top = 5, left = 8, width = 80, height = 45;

			int row_cnt = (int)(pn_pcs.Width / (width)) - 1;
			foreach (KeyValuePair<string, LuckChild> kv in Global.mClients) {
				//Console.WriteLine("Key: {0}, Value: {1}", kv.Key, kv.Value.id);
				int b_top = (int)((kv.Value.idx - 1) / row_cnt) * (height + 10) + top + pad_y;
				int b_left = (int)((kv.Value.idx - 1) % row_cnt) * (width + 10) + left + pad_x;

				kv.Value.button.Location = new System.Drawing.Point(b_left, b_top);
			}
		}

		private void TimersTimer_Event(LuckChild luckChild) {
			this.Invoke(new MethodInvoker(delegate ()
			{
				//LuckChild luckChild = (LuckChild)sender;
				if (luckChild.pointTime == TimeSpan.Zero) {
					return;
				}

				luckChild.pointTime -= new TimeSpan(0, 0, 0, 1);
				luckChild.button.Text = "\n\n" + luckChild.pointTime.ToString("hh\\:mm\\:ss");
				//lboxDetail.Items.Add(DateTime.Now.ToString() + "  Timers.Timer 작동중 ");
				//lboxDetail.SelectedIndex = lboxDetail.Items.Count - 1;
			}));
		}

		private void MainFormV1_Load(object sender, EventArgs e) {
			pn_pcs.AutoScroll = true;

			DoInput(Properties.Settings.Default.tot_amount);

			//mMessageService = new MessageService();
			int top = 5, left = 8, width = 80, height = 45;
			int row_cnt = (int)(pn_pcs.Width / (width + left)) - 1;

			for (int i = 0; i < Global.mSetInfo.childNum; i++) {
				LuckChild child = new LuckChild(i);

				child.pointTime = new TimeSpan(0, 0, i);

				child.idx = i + 1;
				child.id = child.idx.ToString("D3");

				child.button = new RJButton();
				child.button.BorderRadius = 10;

				int b_top = (int)((i - 1) / row_cnt) * (height + 10) + top - 6;
				int b_left = (int)((i - 1) % row_cnt) * (width + 10) + left + 4;

				child.button.Location = new Point(b_left, b_top);
				child.button.Size = new Size(width, height);
				child.button.TitleText = child.id;
				child.button.Text = "\n\n" + child.pointTime.ToString("hh\\:mm\\:ss");
				child.SetStatus(false);

				child.button.Click += pc_Click;
				child.button.Tag = child;


				child.timer.Interval = 1000;
				child.timer.Elapsed += delegate {
					TimersTimer_Event(child);
				};
				child.timer.Start();


				pn_pcs.Controls.Add(child.button);
				child.button.BringToFront();

				Global.mClients.Add(child.id, child);
			}

			MainFormV1_Paint(null, null);

			if (!s_port.IsOpen)  //시리얼포트가 열려 있지 않으면
			{
				s_port.PortName = Global.mSetInfo.comPort;  //콤보박스의 선택된 COM포트명을 시리얼포트명으로 지정
				s_port.BaudRate = 19200;  //보레이트 변경이 필요하면 숫자 변경하기
				s_port.DataBits = 8;
				s_port.StopBits = StopBits.One;
				s_port.Parity = Parity.None;
				s_port.DataReceived += new SerialDataReceivedEventHandler(serialPort1_DataReceived); //이것이 꼭 필요하다

				try {
					s_port.Open();  //시리얼포트 열기
									//lb_message.Text = "포트가 열렸습니다.";
				} catch {
					lb_status_msg.Text = "포트에 문제발생.";
				}
			} else {
				//시리얼포트가 열려 있으면
				lb_status_msg.Text = "포트가 이미 열려 있습니다.";
			}

			Thread uartThread = new Thread(new ThreadStart(doRun));
			uartThread.Start();

			Thread myThread = new Thread(new ThreadStart(ClientMgr));
			myThread.Start();

			//MessageService messageService = new MessageService(this, Global.mSetInfo.wcfUrl);
			mMessageService = new MessageService();
			mMessageService.Init(this, Global.mSetInfo.wcfUrl, Global.mSetInfo.aliveTime);

			Debug.WriteLine("-----------------> MainFormV1_Load ......... OK");
		}

		public	void	DispStatus(string id, string json, TimeSpan span) {
			//Debug.WriteLine($"DispStatus> id : {id}, option : {json}");
			try {
				LuckChild child = Global.mClients[id];
				if (child != null) {
					if (span != TimeSpan.Zero) {
						Debug.WriteLine($"TimeSpan.Zero not Zero");
						child.pointTime = span;
					}
					if ( child.status == 1) {
						//child.callback = callback;
						// 연결이 돼었으면 
						child.SetStatus(true);
						Debug.WriteLine($"DispStatus> id : {id}, option : {json} -> connected");
					} else {
						child.SetStatus(false);
						child.pointTime = new TimeSpan(0, 0, 1);
					}
					TimersTimer_Event(child);
				}
			} catch (Exception ex) {
				Debug.WriteLine("System.Collections.Generic.KeyNotFoundException: '지정한 키가 사전에 없습니다.'");
			}
			//Debug.WriteLine($"DispConnect> id : {id}, is not client");

		}

		private void button5_Click(object sender, EventArgs e) {
			string PcId = "002";

			CallBackCharge(PcId, 5000);
			/*
			try {
				LuckChild child = Global.mClients[PcId];
				if (child.session != null) {
					int retv = mMessageService.Callback(child.id, "test", "button click");
					if (retv != 1) {
						MessageBox.Show($"{child.id} don't callback");
					}
				}
			} catch { }
			*/
		}

		private void ClientMgr() {
			while (true) {
				/*
				foreach (KeyValuePair<string, LuckChild> client in mClients) {
					try {
						LuckChild child = client.Value;
						if (child.callback != null) {
							string retv = mMessageService.sendMessage(child.callback, "alive");
							if (!"OK".Equals(retv)) {
								child.button.BackColor = System.Drawing.Color.DarkOrange;
								child.callback = null;
							}
						}
					} catch { }
					//
					//mMessageService.sendMessage(client.Value.callback, "alive");
					//Debug.WriteLine($"DispConnect> id : {client.Key} -> check");
				}
				*/
				Thread.Sleep(5000);
			}
		}

		public	void	CallBackCharge(string pc_num, int cur_amt) {
			try {
				LuckChild child = Global.mClients[pc_num];
				if (child.session != null) {

					LuckToken token = new LuckToken("Charge", cur_amt.ToString());
					int retv = mMessageService.Callback(child.id, token.cmd, token.ToString());
					if (retv != 1) {
						MessageBox.Show($"{child.id} don't callback");
						return;
					}
					// 저장
					PointInfo point = new PointInfo(pc_num, cur_amt, "kiosk");
					point.Insert();
				}
			} catch {
				MessageBox.Show($"{pc_num} 에러 발생");
			}
		}

		public	void	pc_confirm(string pc_num, int cur_amt) {
			Debug.Print($"pc_confirm -----------> {pc_num} : {cur_amt} ");
			if (cur_amt == -1) {
				Global.mTotalAmt = 0;
			}
			if (cur_amt > 0 && cur_amt == Global.mTotalAmt) {
				// 다 사용했음.
				Global.mTotalAmt = 0;
			} else if (cur_amt > 0) {
				Global.mTotalAmt -= cur_amt;
			}
			DoInput(0);

			if (cur_amt != -1) {
				// 전송.....
				CallBackCharge(pc_num, cur_amt);
			}
		}

		private void	pc_Click(object sender, EventArgs e) {
			if (Global.mTotalAmt == 0) return;

			RJButton pc = (RJButton)sender;

			// Online 되어 있는지 확인하고.....
			LuckChild	child	= pc.Tag as LuckChild;
			if (child == null)	return;
			
			if (!child.active)	return;

			//if (!cb_test_mode.Checked)	return; 

			PcInputForm form = new PcInputForm();
			form.mMainFormV1 = this;
			form.pc_num = pc.TitleText;
			form.tot_amt = Global.mTotalAmt;
			form.ShowDialog();
		}

		public	void	DoInput(int amt) {
			if (amt == -1) {
				Global.mTotalAmt = 0;
			}

			if (amt > -1) {
				Global.mTotalAmt += amt;
			}

			if (Global.mTotalAmt == 0) {
				bt_title.Text = "지폐를 투입해 주세요";
			} else {
				bt_title.Text = "투입 금액 : " + Global.mTotalAmt.ToString("#,##0") + " 원";
			}

			Properties.Settings.Default.amount = ato_amount;
			Properties.Settings.Default.tot_amount = Global.mTotalAmt;
			Properties.Settings.Default.Save();
		}

		private void button1_Click(object sender, EventArgs e) {
			DoInput(1000);
		}
		private void button2_Click(object sender, EventArgs e) {
			DoInput(5000);
		}

		private void button3_Click(object sender, EventArgs e) {
			DoInput(10000);
		}

		private void button4_Click(object sender, EventArgs e) {
			DoInput(50000);
		}

		public int SetActive() {
			this.Invoke(new MethodInvoker(delegate () {
				button1.Text = "11111";
				button1.Enabled = true;
			}));
			//throw new NotImplementedException();

			return 0;
		}
		//public Dictionary<string, LuckChild> mClients = new Dictionary<string, LuckChild>();

		public	void	DispAlive(string id, TimeSpan time) {
			Debug.WriteLine($"DispAlive> id : {id}, option : {time}");
			LuckChild child = Global.mClients[id];
			if (child != null) {
				child.button.BackgroundColor = Color.Blue;
				//Debug.WriteLine($"DispConnect> id : {id}, is not client");
				//child.item.SubItems[1].Text = time.ToString("hh\\:mm\\:ss");
				if (time == TimeSpan.Zero || time > PointMin) {
					//child.item.SubItems[1].ForeColor = Color.Blue;
				} else if (time < PointMin) {
					//child.item.SubItems[1].ForeColor = Color.Red;
				}
			}
		}

		private void	listView1_Click(object sender, EventArgs e) {
			/*
			if (listView1.SelectedItems.Count > 0) {
				System.Windows.Forms.ListView.SelectedListViewItemCollection items = listView1.SelectedItems;
				ListViewItem item = items[0];

				if (item != null && item.Tag != null) {
					LuckChild	child	= item.Tag as LuckChild;
					if (child.callback != null) {
						mMessageService.sendMessage(child.callback, "11111111");
						return;
					}
				}
			}

			MessageBox.Show("연결 상태가 올바르지 않습니다.\n잠시후 다시 시도해 주세요", "알림창");
			*/
		}


		DateTime prev_tick = DateTime.Now;
		int tick_step = 0;
		private void bt_hidden_Click(object sender, EventArgs e) {
			var cur_time = DateTime.Now;

			//get difference of two dates
			var diffOfDates = cur_time - prev_tick;
			Console.WriteLine("Difference in Ticks: {0}, tick_step : {1}", diffOfDates.Ticks, tick_step);
			if (diffOfDates.Ticks < 3177215) {
				if (tick_step > 5) {
					Console.WriteLine("OK");
					bt_hidden.Visible = false;

					tb_password.Visible = true;
					tb_password.Focus();

					tick_step = 0;
				} else tick_step++;
			} else {
				tick_step = 0;
			}
			prev_tick = cur_time;
		}

		private void tb_password_TextChanged(object sender, EventArgs e) {
			System.Windows.Forms.TextBox pass = (System.Windows.Forms.TextBox)sender;
			if (pass.Text.Equals(Global.mSetInfo.curPw)) {
				bt_hidden.Visible = true;

				tb_password.Visible = false;
				tb_password.Text = "";

				SettingForm settingForm = new SettingForm();
				settingForm.mMainFormV1 = this;
				settingForm.ShowDialog();
			}
		}

		private void doRun() {
			Console.WriteLine("Thread#{0}: Begin", Thread.CurrentThread.ManagedThreadId);
			// Do Something
			Thread.Sleep(3000);
			Console.WriteLine("Thread#{0}: End", Thread.CurrentThread.ManagedThreadId);
		}

		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e) {
			this.Invoke(new EventHandler(MySerialReceived));
		}

		public int valid(int pos) {
			int idx = 1;
			if ((t_pos - pos) < 4) return 0;
			if (t_buf[pos] == 's') {
				while (idx++ < 10) {
					if (t_buf[pos + idx] == 'e') {
						return idx + 1;
					}
				}
			}
			return -1;
		}

		private int t_pos = 0;
		private byte[] t_buf = new byte[1000];

		private void MySerialReceived(object s, EventArgs e)  //여기에서 수신 데이타를 사용자의 용도에 따라 처리한다.
		{
			byte[] data = new byte[100];
			int lens = s_port.Read(data, 0, 100);  //시리얼 버터에 수신된 데이타를 ReceiveData 읽어오기
												   //int lens = size;
												   //s_port.Read(data, 0, 100);  //시리얼 버터에 수신된 데이타를 ReceiveData 읽어오기

			if (lens < 1) return;

			// copy
			Array.Copy(data, 0, t_buf, t_pos, lens);
			t_pos += lens;
			if (t_pos >= 1024) {
				t_pos = 0;
				return;
			}

			int idx = 0;
			int res = 0;
			while (true) {
				res = valid(idx);
				if (res > 0) {
					string retv = Encoding.Default.GetString(t_buf, 0, res);
					if (string.IsNullOrEmpty(retv)) {
						t_pos = 0;
						break;
					}

					//Console.WriteLine("Thread#{0}: End [" + res + "]", Thread.CurrentThread.ManagedThreadId);
					bool	isPass = false;
					switch (retv) {
						case "sC1e":
							if (Global.mSetInfo.noteIs1000) {
								ato_amount += 1000;
								isPass = true;
							}
							break;
						case "sC2e":
							if (Global.mSetInfo.noteIs5000) {
								ato_amount += 5000;
								isPass = true;
							}
							break;
						case "sC3e":
							if (Global.mSetInfo.noteIs10000) {
								ato_amount += 10000;
								isPass = true;
							}
							break;
						case "sC4e":
							if (Global.mSetInfo.noteIs50000) {
								ato_amount += 1000;
								isPass = true;
							}
							break;
					}

					if (isPass) {
						s_port.Write("sBle");
					} else {
						s_port.Write("sBOe");
					}

					Debug.WriteLine($"data : {retv}, ato_amount : {ato_amount}");
					if ("sBle".Equals(retv)) {
						DoInput(ato_amount);
						ato_amount = 0;
					}

					// 앞으로 이동
					idx += res;
					if (t_pos - idx > 0) {
						//System.arraycopy(t_buf, idx, m_buf, 0, t_pos - idx);
						Array.Copy(t_buf, idx, data, 0, t_pos - idx);
						//System.arraycopy(m_buf, 0, t_buf, 0, t_pos - idx);
						Array.Copy(data, 0, t_buf, 0, t_pos - idx);
						t_pos -= idx;
						idx = 0;
					} else if (t_pos - idx == 0) {
						t_pos = 0;
						break;
					}
				} else if (res == 0) {
					break;
				} else {
					t_pos = 0;
					break;
				}
			}
		}

		private void tb_password_Leave(object sender, EventArgs e) {
			bt_hidden.Visible = true;

			tb_password.Visible = false;
			tb_password.Text = "";
		}

		private void bt_setting_Click(object sender, EventArgs e) {
			SettingForm settingForm = new SettingForm();
			settingForm.mMainFormV1 = this;
			settingForm.ShowDialog();
		}

		// 강아지, 고양이, 호랑이, 사슴, 여우

		public int pointInt = 100;
		private void button6_Click(object sender, EventArgs e) {
			PointInfo	point	= new PointInfo(tb_point_pc.Text, pointInt, "bigo1");
			pointInt += 100;
			point.Insert();
		}

		private void label1_Click(object sender, EventArgs e) {
		}

		private void bt_clear_Click(object sender, EventArgs e) {
			DoInput(- 1);
		}

		private void cb_full_screen_CheckedChanged(object sender, EventArgs e) {
			// Full Screen
			if (((CheckBox)sender).Checked) {
				this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
				this.WindowState = FormWindowState.Maximized;
			}
		}

	}
}
