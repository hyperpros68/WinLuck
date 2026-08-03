using DispLuck.Info;
using DispLuck.WCFService;
using LiteDB;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinAtoV1;
using WOSI.Utilities;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DispLuck {

	public interface IMainListener {

		bool Disp(string id, string option);
	}

	public partial class MainForm : Form, IMainListener {

		// Define: true이면 전체 UI 표시, false이면 빨간색 박스 영역(시계, 날짜, 인덱스)만 표시
		private const bool SHOW_ALL_CONTROLS = false;

		//public TimeSpan PointTime = TimeSpan.Zero;
		//public TimeSpan PointTime = new TimeSpan(0, 0, 1, 0);

		//public TimeSpan PrevTime	= new TimeSpan(0, 0, 0, 5);
		public TimeSpan PointTime	= new TimeSpan(0, 0, 1, 5);
		TimeSpan PointMin	= new TimeSpan(0,0,0,40);
		Color		PointColor	= Color.Black;

		PcCtrlHook		mGHook		= new PcCtrlHook();
		ScreenForm		screenForm	= new ScreenForm();

		ServiceClient mLuckClient	= null;

		private bool	dragging;
		private Point	pointClicked;

		private Thread	mTaskThread;

		public	MainForm() {
			InitializeComponent();

			Global.mMainForm = this;
			//mouse_hook.Begin();
		}

		private void button3_ClickAsync(object sender, EventArgs e) {
			if (lv_log.Visible) {
				lv_log.Visible = false;
			} else {
				lv_log.Visible = true;
			}
		
			//SendSta();
		}

		private async	Task	SendCmd() {
			//bool res = await mLuckClient.Active();
		}

		private async	Task	SendSta() {
			//LuckToken token = new LuckToken("STA");
			//token.to	= "Kiosk";
			//token.from	= Global.mSetInfo.pcNum;
			//string res	= await mLuckClient.InvokeAsync(token.ToString());
			//Debug.WriteLine(res);
			//DuplexSample("Message from client.");
			//await Task.Run(() => Debug.WriteLine(mLuckService.proxy.Invoke("Message from client.")));
		}

		public	void	DispStatus(Color color) {
			this.Invoke(new MethodInvoker(delegate () {
				lb_index.ForeColor = color;
				otl_group.ForeColor = color;
				//otl_group.BackColor = color;
			}));
		}

		public	void	CallBack4Time(int time) {
			this.Invoke(new MethodInvoker(delegate () {
				PointTime += new TimeSpan(0, 0, 0, time);
			}));
		}

		public	void	CallBack4Charge(int amount) {
			this.Invoke(new MethodInvoker(delegate () {
				try {
					int time = amount / Global.mSetInfo.time1000;
					PointTime += new TimeSpan(0, 0, 0, time);

				} catch { }
			}));
		}

		// 
		private void DispLuck_Load(object sender, EventArgs e) {
			//MessageBox.Show("Step 1");
			// 통신을 해서 안되면 Local로 움직인다..
			mLuckClient = new ServiceClient();

			DispStatus(Color.Red);

			Thread t1 = new Thread(new ThreadStart(ServiceMgr));
			t1.Start();
			pointClicked = new Point(Global.mSetInfo.dispLeft, Global.mSetInfo.dispTop);
			this.Location = pointClicked;

			otl_group.Text	= Global.mSetInfo.shopName;
			//MessageBox.Show("Step 2");

			// wcf로 ping해본다...
			Ping ping = new Ping();
			PingOptions options = new PingOptions();

			options.DontFragment = true;

			//전송할 데이터를 입력
			string data = "aaaaaaaaaaaaaa";
			byte[] buffer = ASCIIEncoding.ASCII.GetBytes(data);
			int timeout = 120;

			//MessageBox.Show("Step 3");
			if (mLuckClient == null) {
				MessageBox.Show("WCF 에러 발생");
				Environment.Exit(1);
			}
			//MessageBox.Show("Step 4");

			//IP 주소를 입력
			if (!string.IsNullOrEmpty(Global.mSetInfo.wcfHost) && !"localhost".Equals(Global.mSetInfo.wcfHost)) { 
				PingReply reply = ping.Send(IPAddress.Parse(Global.mSetInfo.wcfHost), timeout, buffer, options);
				if (reply.Status == IPStatus.Success) {
					Log(string.Format("Ping -> Succeess"));
				} else {
					Log(string.Format("Ping -> Fail"));
					//MessageBox.Show($"{Global.mSetInfo.wcfHost} not reachable", "네트웍 에러");
					//Environment.Exit(0);
				}
			}

			date_timer.Start();

			if (!s_port.IsOpen)  //시리얼포트가 열려 있지 않으면
			{
				if (!string.IsNullOrEmpty(Global.mSetInfo.comPort))
				{
					s_port.PortName = Global.mSetInfo.comPort;  //콤보박스의 선택된 COM포트명을 시리얼포트명으로 지정
					s_port.BaudRate = 19200;  //보레이트 변경이 필요하면 숫자 변경하기
					s_port.DataBits = 8;
					s_port.StopBits = StopBits.One;
					s_port.Parity = Parity.None;
					s_port.DataReceived += new SerialDataReceivedEventHandler(s_port_DataReceived); //이것이 꼭 필요하다

					try {
						s_port.Open();  //시리얼포트 열기
										//lb_message.Text = "포트가 열렸습니다.";
					} catch {
						Log(string.Format("포트에 문제발생."));
						//lb_status_msg.Text = "포트에 문제발생.";
					}
				}
			} else {
				//시리얼포트가 열려 있으면
				Log(string.Format("포트가 이미 열려 있습니다."));
				//lb_status_msg.Text = "포트가 이미 열려 있습니다.";
			}

			Log(string.Format("AnyTimer -------------> 시작"));

			if (!SHOW_ALL_CONTROLS) {
				bt_unlock.Visible = false;
				bt_lock.Visible = false;
				button1.Visible = false;
				button2.Visible = false;
				button3.Visible = false;
				button4.Visible = false;
				lv_log.Visible = false;
				otl_group.Visible = false;
				pl_passwd.Visible = false;
				olt_message.Visible = false;
			}
		}

		private bool CheckOpened(string name) {
			FormCollection fc = Application.OpenForms;
			foreach (Form frm in fc) {
				if (frm.Text == name) {
					return true;
				}
			}
			return false;
		}

		// Thread start
		private void	ServiceMgr() {
			Log(string.Format($"WCF> {Global.mSetInfo.wcfUrl} service start"));
			while (true) {
				if (!mLuckClient.IsConnected) {
					mLuckClient.mainForm = this;
					if (mLuckClient.Init(this, Global.mSetInfo.pcNum, Global.mSetInfo.wcfUrl, PointTime)) {
						Log(string.Format("WCF> Luck service connect"));
						DispStatus(Color.Green);
						mLuckClient.IsConnected = true;
					} else {
						Log(string.Format("WCF> Luck service connect fail"));
						DispStatus(Color.Red);
						mLuckClient.IsConnected = false;
					}
				} else {
					if (!mLuckClient.Alive(Global.mSetInfo.pcNum, PointTime)) {
						DispStatus(Color.Red);
						mLuckClient.IsConnected = false;
					}
				}

				Thread.Sleep(Global.mSetInfo.aliveTime - 2000);
			}
		}

		private void	DispLuck_MouseDown(object sender, MouseEventArgs e) {
			if (e.Button == MouseButtons.Left) {
				//Debug.WriteLine($" m pos : {e.X}, {e.Y}");
				if (e.X > 58 && e.X < 64 && e.Y > 33 && e.Y < 39) {
					pl_passwd.Visible = !pl_passwd.Visible;
					tb_passwd.Text = "";
					tb_passwd.Focus();
					return;
				}
				dragging = true;
				pointClicked = new Point(e.X, e.Y);
			} else {
				dragging = false;
			}
		}

		private void	DispLuck_MouseUp(object sender, MouseEventArgs e) {
			//Debug.WriteLine($"> Mouse : {e.X}, {e.Y}");
			// 저장하자
			Global.mSetInfo.SaveLocation(Const.gIniFile);
			dragging = false;
		}

		private void	DispLuck_MouseMove(object sender, MouseEventArgs e) {
			if (dragging) {
				//Location = new Point(label1.Location.X + e.Location.X, label1.Location.Y + e.Location.Y);
				//Location = new Point(e.Location.X, e.Location.Y);
				Point pointMoveTo;
				pointMoveTo = this.PointToScreen(new Point(e.X, e.Y));

				pointMoveTo.Offset(-pointClicked.X, -pointClicked.Y);

				this.Location = pointMoveTo;
				//Log(string.Format($"> Mouse : {Location.X}, {Location.Y}"));
				Global.mSetInfo.dispTop		= pointMoveTo.Y;
				Global.mSetInfo.dispLeft	= pointMoveTo.X;
			}
		}

		// C# Ctrl+ALT+Del 막는 방법
		//[출처] C# Ctrl+ALT+Del 막는 방법|작성자 봉일천
		//https://blog.naver.com/PostView.naver?blogId=lkmwon&logNo=222345555145&parentCategoryNo=&categoryNo=&viewDate=&isShowPopularPosts=false&from=postView

		private void	bt_lock_Click(object sender, EventArgs e) {
			//mouse_hook.BlockMouseClick(true);
			//mouse_hook.ToggleShowCursor(false);
			mGHook.OnMouse	+= new MouseEventHandler(MouseMoved);
			mGHook.KeyPress += new KeyPressEventHandler(KeyPress);
			mGHook.KeyDown	+= new KeyEventHandler(KeyEvent);
			mGHook.KeyUp	+= new KeyEventHandler(KeyEvent);
			mGHook.Start(true, true);

			//LockApi.Add(Keys.A);
			//LockApi.Start();

			RegistryKey regKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", RegistryKeyPermissionCheck.ReadWriteSubTree);

			//값 저장하기
			regKey.SetValue("DisableTaskMgr", 0x00000001, RegistryValueKind.DWord);
		}

		private void	KeyPress(object sender, KeyPressEventArgs e) {
			Log(string.Format($"> KeyPress : {e.KeyChar}"));
		}

		private void	KeyEvent(object sender, KeyEventArgs e) {
			Log(string.Format($"> key : {e.KeyValue}"));
		}

		private void	MouseMoved(object sender, MouseEventArgs e) {
			if (e.Button == MouseButtons.Left) {
				//Log(string.Format($"> Mouse : {e.Button}"));
			}
		}

		private void	bt_unlock_Click(object sender, EventArgs e) {
			//mouse_hook.ToggleShowCursor(true);
			mGHook.Stop();
			LockApi.Stop();
			//키 생성하기
			RegistryKey regKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", RegistryKeyPermissionCheck.ReadWriteSubTree);

			//값 저장하기
			regKey.SetValue("DisableTaskMgr", 0x00000000, RegistryValueKind.DWord);
		}

		private	void	date_timer_Tick(object sender, EventArgs e) {
			//Debug.WriteLine("PointTime > " + PointTime.ToString("hh\\:mm\\:ss"));
			//PrevTime	= PointTime;

			this.Invoke(new MethodInvoker(delegate () {
				lb_datetime.Text = DateTime.Now.ToString(@"yyyy-MM-dd HH:mm:ss");
			}));

			if (PointTime > TimeSpan.Zero) {
				if (Global.mStopTime) return;

				PointTime -= new TimeSpan(0, 0, 0, 1);
				//Log(string.Format($"> PointTime : {PointTime}"));
			}

			if (PointTime == TimeSpan.Zero || PointTime > PointMin) {
				PointColor = Color.Black;
			} else if (PointTime < PointMin) {
				PointColor = Color.Red;
			}

			if (PointColor != ddc_time.DigitColor) {
				ddc_time.DigitColor = PointColor;
			}
			//ddc_time.Text = DateTime.Now + PointTime;
			//ddc_time.Text = string.Format("{0:dd\\.hh\\:mm\\:ss}", PointTime);

			//Debug.WriteLine(PointTime.ToString("hh\\:mm\\:ss"));
			ddc_time.DigitText = PointTime.ToString("hh\\:mm\\:ss");
			try {
				if (PointTime == TimeSpan.Zero) {
					
					if (!sig_2_timer.Enabled) {
						Log("타임 종료");
						sig_2_timer.Start();
						sig_1_timer.Stop();
						Thread endThread = new Thread(new ThreadStart(TimeEndTask));
						endThread.Start();

					}
					mTaskThread = new Thread(new ThreadStart(ExecTask));
					mTaskThread.Start();
				} else {
					if (mTaskThread != null) {
						mTaskThread.Abort();
					}
					if (CheckOpened("ScreenForm")) {
						screenForm.close();
					}

					if (!sig_1_timer.Enabled) {
						Log("타임 시작");
						sig_1_timer.Start();
						sig_2_timer.Stop();
						Thread startThread = new Thread(new ThreadStart(TimeStartTask));
						startThread.Start();
					}
				}
			} catch { }
		}

		public	void	SigSendKey() {
		}

		public	void	TimeStartTask() {
			Log(string.Format("---------------> TimeStartTask"));
			if (Global.mSetInfo.outIsSig1) {
				Log("타임시작 후 SIG 보내기");
				string keys = "";
				// 키값 만들기.
				if (!string.IsNullOrEmpty(Global.mSetInfo.outTranSpc1)) {
					keys += "{" + Global.mSetInfo.outTranSpc1 + "}";
				}
				keys += Global.mSetInfo.outTranKey1;

				//Log($"키 -> {keys} 보내기");
				if (Global.mSetInfo.outIsLoop1) {
					while (sig_1_timer.Enabled) {
						Log($"반복 시작 키({keys}) 보내기 -> ");
						PushCtx(keys, "1");
						Thread.Sleep(3000);
					}
				} else {
					for (int i = 0; i < Global.mSetInfo.outTranTimes1; i++) {
						Log($"시작 키({keys})  보내기 -> 횟수{i}");
						// 키 보내기.....
						Thread.Sleep(1000);
						PushCtx(keys, "1");
					}
				}
			}

		}

		public	void	TimeEndTask() {
			Log(string.Format("---------------> TimeEndTask"));
			if (Global.mSetInfo.outIsSig2) {
				Log("타임종료 후 SIG 보내기");
				string keys = "";
				// 키값 만들기.
				if (!string.IsNullOrEmpty(Global.mSetInfo.outTranSpc2)) {
					keys += "{" + Global.mSetInfo.outTranSpc2 + "}";
				}
				keys += Global.mSetInfo.outTranKey2;

				//Log($"키 -> {keys} 보내기");
				if (Global.mSetInfo.outIsLoop2) {
					while (sig_2_timer.Enabled) {
						Log($"반복 종료 키({keys}) 보내기 -> ");
						Thread.Sleep(3000);
						PushCtx(keys, "1");
					}
				} else {
					for (int i = 0; i < Global.mSetInfo.outTranTimes2; i++) {
						Log($"종료 키({keys})  보내기 -> 횟수{i}");
						Thread.Sleep(1000);
						PushCtx(keys, "1");
					}
				}
			}
		}

		public	void	ExecTask() {
			//Log(string.Format("ExecTask#{0}: Begin", Thread.CurrentThread.ManagedThreadId));

			// 1. 지정화면 
			if (Global.mSetInfo.outIsScreen) {
				if (File.Exists(Global.mSetInfo.outScreenPath)) {
					screenForm.pb_screen.Image = Image.FromFile(Global.mSetInfo.outScreenPath);
					if (!CheckOpened("ScreenForm")) {
						Log(string.Format("---------------> 스크린 락"));
						screenForm.ShowDialog();
						//screenForm.Show();   //-> 에러 발생
					}
				}
			}

			// 타임종료후 키보드/마우스종료
			if (Global.mSetInfo.outIsLockKey) {
				if (!mLockMouseKey) {
					Log(string.Format("---------------> 타임종료후 키보드/마우스종료"));
					LockMouseKey(true);	
				}
			}

			// 타임종료후 프로세스 종료
			if (Global.mSetInfo.outIsKillProc) {
				if (!mKillProc) {
					Log(string.Format("---------------> 타임종료후 프로세스 종료"));
					KillProc(true);
				}
			}

			// 타임종료후 PC Off
			if (Global.mSetInfo.outIsOffPc) {
				if (!mPcOff) {
					Log(string.Format("---------------> 타임종료후 PC Off"));
					PcOff(true);
				}
			}

			//Thread.Sleep(3000);
			//Log(string.Format("Thread#{0}: End", Thread.CurrentThread.ManagedThreadId));
		}

		private void sig_1_timer_Tick(object sender, EventArgs e) {
			//Log("---------------> 타임 시작 이벤트 ");
		}

		private void sig_2_timer_Tick(object sender, EventArgs e) {
			//Log(string.Format("---------------> 타임 종료 이벤트 "));
		}


		public	void	StopTimer() {
			this.Visible		= false;
			Global.mStopTime	= true;
		}
		public	void	StartTimer() {
			this.Visible		= true;
			Global.mStopTime	= false;
		}

		public	bool	mLockMouseKey	= false;
		public	void	LockMouseKey(bool mode) {
			mLockMouseKey	= mode;
			Log($"mLockMouseKey : {mLockMouseKey}");

			if (mLockMouseKey) {
				Log($"마우스와 키보드를 잠군다");
			} else {
				Log($"마우스와 키보드를 푼다");
			}
		}

		public	bool	mKillProc = false;
		public	void	KillProc(bool mode) {
			mKillProc = mode;
			Log($"mKillProc : {mKillProc}");

			if (mKillProc) {
				Log($"Kill {Global.mSetInfo.procs}");
				// 프로세서 리스트
				string[] procs = Global.mSetInfo.procs.Split(',');
				foreach (string s in procs) {
					string proc = s.Trim();
					if (proc.Length > 0) {
						Log($"{proc} kill process");
						ProcessKill(proc);
					}
				}
			}
		}

		public	void	ProcessKill(string name) {
			foreach (Process process in Process.GetProcessesByName(name)) {
				//Log($"process.ProcessName : {process.ProcessName}");
				if (process.ProcessName.StartsWith(name)) {
					process.Kill();
				}
			}
		}

		public	bool	mPcOff	= false;
		public	void	PcOff(bool mode) {
			mPcOff = mode;
			Log($"mPcOff : {mPcOff}");

			if (mPcOff) {
				Log($"PC shutdown");
				Process.Start("shutdown.exe", "-s -t 00");
			}
		}

		private void	tb_passwd_KeyDown(object sender, KeyEventArgs e) {
			if (e.KeyCode == Keys.Enter) {
				pl_passwd.Visible = false;
				// Password 비교 후 
				StopTimer();

				SettingForm form = new SettingForm();
				form.Owner = this;
				form.mainForm = this;

				form.ShowDialog();
				StartTimer();
			}
		}

		private void	button1_Click(object sender, EventArgs e) {
			PointTime += new TimeSpan(0, 0, 1, 0);
		}

		private void	button2_Click(object sender, EventArgs e) {
			/*
			if (File.Exists(Global.mSetInfo.outScreenPath)) {
				ScreenForm screenForm = new ScreenForm();
				screenForm.pb_screen.Image = Image.FromFile(Global.mSetInfo.outScreenPath);
				screenForm.ShowDialog();
			}
			*/
			StopTimer();
			SettingForm form = new SettingForm();
			form.Owner = this;
			form.mainForm = this;
			form.ShowDialog();
			StartTimer();
		}


		public	bool	Disp(string id, string message) {
			Log(string.Format("Message from server, {0}.", message));
			if (this.InvokeRequired) {
				this.Invoke(new MethodInvoker(delegate () {
					olt_message.Text = message;
				}));
			} else {
				olt_message.Text = message;
			}
			//olt_message.Text = message;
			return false;
		}

		public	void	Log(string message) {
			Debug.WriteLine(message);
			if (!lv_log.Visible) return;
			try {
				this.Invoke(new MethodInvoker(delegate () {
					ListViewItem item = new ListViewItem();
					item.Text = (lv_log.Items.Count + 1).ToString();
					item.SubItems.Add(DateTime.Now.ToString("hh:mm:ss") + " => " + message);
					lv_log.Items.Add(item);
					lv_log.Items[lv_log.Items.Count - 1].EnsureVisible();
				}));
			} catch {
			}
		}

		private void button4_Click(object sender, EventArgs e) {
			Environment.Exit(0);
		}

		private	void s_port_DataReceived(object sender, SerialDataReceivedEventArgs e) {
			//this.Invoke(new EventHandler(MySerialReceived));
			MySerialReceived(sender, e);
		}
		public	int		valid(int pos) {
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

		public	void	DoInput(int time) {
			Global.mTotTime		+= time;

			Properties.Settings.Default.tot_time = Global.mTotTime;
			Properties.Settings.Default.Save();
		}

		private int ato_amount = 0;
		private int t_pos = 0;
		private byte[] t_buf = new byte[1000];

		private void	MySerialReceived(object s, EventArgs e)  //여기에서 수신 데이타를 사용자의 용도에 따라 처리한다.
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
					bool isPass = false;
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

						case "sB0e":
							if (Global.mSetInfo.couUse1) {
								ato_amount += (Global.mSetInfo.timeCou1 * 1000) / Global.mSetInfo.time1000;
								isPass = true;
							}
							break;

						case "sB1e":
							if (Global.mSetInfo.noteIs50000) {
								ato_amount += (Global.mSetInfo.timeCou2 * 1000) / Global.mSetInfo.time1000;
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
						CallBack4Charge(ato_amount);
						//date_timer.Start(); 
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

		public void SendSerial(string cmd) {
			s_port.Write(cmd);
		}


		public bool PushCtx(string ctx, string times) {
			if (string.IsNullOrEmpty(ctx)) return false;

			//Console.WriteLine("contents == {0}", ctx);
			Regex reg = new Regex(@"\{(\s*\w+\s*\w*)\}");
			MatchCollection resultColl = reg.Matches(ctx);

			List<byte[]> keys = new List<byte[]>();

			int pos = 0;
			foreach (Match mm in resultColl) {
				Group g = mm.Groups[1];
				//Console.WriteLine("  mm.Groups[0] = {0}", mm.Groups[0]);
				//Console.WriteLine("  mm.Groups[1] = {0}", mm.Groups[1]);
				//Console.WriteLine("{0}={1}=", g.Index, g.Value.Trim());
				if (g.Index != pos + 1) {
					keys.Add(CnvKeys(ctx.Substring(pos, g.Index - pos - 1)));
					//keys.Append(txt.Substring(pos, g.Index - pos - 1));
					pos = g.Index;
				}
				//keys.Append(mm.Groups[0]);
				keys.Add(CnvKeys(mm.Groups[0].ToString()));
				pos = g.Index + mm.Groups[0].Length - 1;
			}
			if (ctx.Length > pos) {
				//string last = ctx.Substring(pos, ctx.Length - pos);
				keys.Add(CnvKeys(ctx.Substring(pos, ctx.Length - pos)));
			}

			byte[] bytes = new byte[keys.Sum(a => a.Length)];
			int offset = 0;
			foreach (var key in keys) {
				Buffer.BlockCopy(key, 0, bytes, offset, key.Length);
				offset += key.Length;
			}

			Int32.TryParse(times, out int cnt);
			for (int idx = 0; idx < cnt; idx++) {
				//Debug.WriteLine("SendKeys ");
				SendKeys(bytes);
			}

			return true;
		}

		public byte[] CnvKeys(string keys) {
			Console.WriteLine($"key => [{keys}]");
			if (string.IsNullOrEmpty(keys)) return null;

			if (Global.key_map.ContainsKey(keys)) {
				byte[] res = new byte[1];
				res[0] = Global.key_map[keys];
				return res;
			}
			return Encoding.UTF8.GetBytes(keys);
		}

		public int SendKeys(byte[] keys) {
			//uint KEY_DOWN = 0x00;
			//uint KEY_UP = 0x02;
			foreach (byte key in keys) {
				Log($"key event -> {key}");
				if (!"localhost".Equals(Global.mSetInfo.wcfHost)) { 
					PressKey((char)key, 35);
				}
				//keybd_event(key, 0x00, KEY_DOWN, IntPtr.Zero);
				//Thread.Sleep(10);
				//keybd_event(key, 0x00, KEY_UP, IntPtr.Zero);
			}
			return 0;
		}

		/// <summary>문자를 키보드 입력으로 처리한다.</summary>
		/// <param name="chChar">문자값</param>
		/// <param name="nDelay">키 입력시 Delay</param>
		/// <note>SendInput(): http://msdn.microsoft.com/ko-kr/library/windows/desktop/ms646310(v=vs.85).aspx </note>
		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void PressKey(Char chChar, int nDelay) {
			try {
				String[] astrSplit = SplitHangle(chChar, true);

				if (astrSplit != null) {
					bool bHangle = astrSplit.Length == 3;

					// 한글 설정
					if (bHangle) {
						int nHangleKey = (int)Keys.HangulMode; // (int)Keys.HangulMode;  // (int)Keys.ProcessKey
						keybd_event((byte)nHangleKey, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
						Thread.Sleep(nDelay);

						keybd_event((byte)nHangleKey, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
						Thread.Sleep(nDelay);
					}

					foreach (String strSplit in astrSplit) {
						if (strSplit != String.Empty) {
							foreach (Char chSplit in strSplit) {

								bool bUpper = ('A' <= chSplit) & (chSplit <= 'Z');
								bool bLower = ('a' <= chSplit) & (chSplit <= 'z');
								int nValue;
								bool bShift;

								if (bUpper | bLower) {
									if (bHangle) {
										bShift = false;
									} else {
										bool bCapsLock = Control.IsKeyLocked(Keys.CapsLock);    // true인 경우 대문자 입력 상태
										bShift = bCapsLock != bUpper;
									}

									if (bUpper) {
										nValue = (int)chSplit;
										Debug.WriteLine($"nValue 1 -> {nValue}");
									} else {
										nValue = (int)(chSplit.ToString().ToUpper()[0]);
										Debug.WriteLine($"nValue 2 -> `{nValue}");
									}
								} else {
									switch (chSplit) {
										//case '~': bShift = true; nValue = (int)Keys.Oemtilde; break;

										case '_': bShift = true; nValue = (int)Keys.OemMinus; break;
										case '+': bShift = true; nValue = (int)Keys.Oemplus; break;
										case '{': bShift = true; nValue = (int)Keys.OemOpenBrackets; break;
										//case '}': bShift = true; nValue = (int)Keys.OemCloseBrackets; break;
										//case '|': bShift = true; nValue = (int)Keys.OemPipe; break;
										case ':': bShift = true; nValue = (int)Keys.OemSemicolon; break;
										case '"': bShift = true; nValue = (int)Keys.OemQuotes; break;
										case '<': bShift = true; nValue = (int)Keys.Oemcomma; break;
										case '>': bShift = true; nValue = (int)Keys.OemPeriod; break;
										case '?': bShift = true; nValue = (int)Keys.OemQuestion; break;

										case '!': bShift = true; nValue = (int)Keys.D1; break;
										case '@': bShift = true; nValue = (int)Keys.D2; break;
										case '#': bShift = true; nValue = (int)Keys.D3; break;
										case '$': bShift = true; nValue = (int)Keys.Home; break;
										case '%': bShift = true; nValue = (int)Keys.D5; break;
										case '^': bShift = true; nValue = (int)Keys.D6; break;
										case '&': bShift = true; nValue = (int)Keys.D7; break;
										case '*': bShift = true; nValue = (int)Keys.D8; break;
										case '(': bShift = true; nValue = (int)Keys.D9; break;
										case ')': bShift = true; nValue = (int)Keys.D0; break;

										case '`': bShift = false; nValue = (int)Keys.Oemtilde; break;
										case '-': bShift = false; nValue = (int)Keys.OemMinus; break;
										case '=': bShift = false; nValue = (int)Keys.Oemplus; break;
										case '[': bShift = false; nValue = (int)Keys.OemOpenBrackets; break;
										case ']': bShift = false; nValue = (int)Keys.OemCloseBrackets; break;
										case '\\': bShift = false; nValue = (int)Keys.OemPipe; break;
										case ';': bShift = false; nValue = (int)Keys.OemSemicolon; break;
										case '\'': bShift = false; nValue = (int)Keys.OemQuotes; break;
										case ',': bShift = false; nValue = (int)Keys.Oemcomma; break;
										case '.': bShift = false; nValue = (int)Keys.OemPeriod; break;
										case '/': bShift = false; nValue = (int)Keys.OemQuestion; break;

										case '1': bShift = false; nValue = (int)Keys.D1; break;
										case '2': bShift = false; nValue = (int)Keys.D2; break;
										case '3': bShift = false; nValue = (int)Keys.D3; break;
										case '4': bShift = false; nValue = (int)Keys.D4; break;
										case '5': bShift = false; nValue = (int)Keys.D5; break;
										case '6': bShift = false; nValue = (int)Keys.D6; break;
										case '7': bShift = false; nValue = (int)Keys.D7; break;
										case '8': bShift = false; nValue = (int)Keys.D8; break;
										case '9': bShift = false; nValue = (int)Keys.D9; break;
										case '0': bShift = false; nValue = (int)Keys.D0; break;

										case ' ': bShift = false; nValue = (int)Keys.Space; break;
										case '\x1b': bShift = false; nValue = (int)Keys.Escape; break;
										case '\b': bShift = false; nValue = (int)Keys.Back; break;
										case '\t': bShift = false; nValue = (int)Keys.Tab; break;
										case '\a': bShift = false; nValue = (int)Keys.LineFeed; break;
										case '\r': bShift = false; nValue = (int)Keys.Enter; break;
										//case '\xf5': bShift = false; nValue = (int)Keys.Enter; break;
										case '\x7c': bShift = false; nValue = (int)Keys.F13; break;
										case '\x7d': bShift = false; nValue = (int)Keys.F14; break;
										case '\x7e': bShift = false; nValue = (int)Keys.F15; break;
										case '\x7f': bShift = false; nValue = (int)Keys.F16; break;
										//case '\xc1': bShift = false; nValue = (int)Keys.F16; break;
										//case '\xc2': bShift = false; nValue = (int)Keys.F16; break;
										default:
											bShift = false; nValue = 0; break;
									}

									// Process.Start("shutdown.exe", "–r –f"); // xx 초 후 종료
									// key_map.Add("{Reset}", 0xC1);
									// Process.Start("shutdown.exe", "-s -t 00"); // xx 초 후 종료
									// key_map.Add("{PCOff}", 0xC2);

									byte charByte = Convert.ToByte(chSplit);
									switch (charByte) {
										case 0xC1:
											Debug.WriteLine($"nValue 3 -> Alt F4");
											keybd_event((int)Keys.Menu, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.F4, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.F4, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.Menu, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);

											//Process.Start("shutdown.exe", "–r –f");
											break;
										case 0xC2:
											Debug.WriteLine($"nValue 3 -> reboot");
											Process.Start("shutdown.exe", "-r -t 1");
											break;
										case 0xC3:
											Debug.WriteLine($"nValue 3 -> shutdown");
											Process.Start("shutdown.exe", "-s -f -t 00");
											break;
									}

									//Debug.WriteLine($"nValue 3 -> {chSplit}, `{nValue}");
								}

								if (nValue != 0) {
									// Caps Lock의 상태에 따른 대/소문자 처리
									//if (bShift) {
									//	keybd_event((int)Keys.LShiftKey, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
									//	Thread.Sleep(nDelay);
									//}

									// Key 눌림 처리함.
									//int nValue = Convert.ToInt32(chValue);
									//int nValue = (int)Keys.Oemtilde;
									//Debug.WriteLine($"nValue 4 {nValue}");
									keybd_event((byte)nValue, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
									Thread.Sleep(nDelay);
									keybd_event((byte)nValue, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
									Thread.Sleep(nDelay);

									// Caps Lock 상태를 회복함.
									//if (bShift) {
									//	keybd_event((int)Keys.LShiftKey, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
									//	Thread.Sleep(nDelay);
									//}
								}
							}
						}
					}

					// 한글 해제
					if (bHangle) {
						keybd_event((byte)Keys.HangulMode, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
						Thread.Sleep(nDelay);

						keybd_event((byte)Keys.HangulMode, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
						Thread.Sleep(nDelay);
					}
				}
			} catch (Exception ex) {
				ex.ToString();
			}
		}

		private const int nUnicodeHangleStart = 0xAC00;
		private const int nUnicodeHangleEnd = 0xD79F;
		private static String[] m_astrChoHangle = new String[] { "ㄱ", "ㄲ", "ㄴ", "ㄷ", "ㄸ", "ㄹ", "ㅁ", "ㅂ", "ㅃ", "ㅅ", "ㅆ", "ㅇ", "ㅈ", "ㅉ", "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㅎ" };
		private static String[] m_astrChoEnglish = new String[] { "r", "R", "s", "e", "E", "f", "a", "q", "Q", "t", "T", "d", "w", "W", "c", "z", "x", "v", "g" };
		private static int m_nNumOfCho = m_astrChoHangle.Length;
		private static String[] m_astrJungHangle = new String[] { "ㅏ", "ㅐ", "ㅑ", "ㅒ", "ㅓ", "ㅔ", "ㅕ", "ㅖ", "ㅗ", "ㅘ", "ㅙ", "ㅚ", "ㅛ", "ㅜ", "ㅝ", "ㅞ", "ㅟ", "ㅠ", "ㅡ", "ㅢ", "ㅣ" };
		private static String[] m_astrJungEnglish = new String[] { "k", "o", "i", "O", "j", "p", "u", "P", "h", "hk", "ho", "hl", "y", "n", "nj", "np", "nl", "b", "m", "ml", "l" };
		private static int m_nNumOfJung = m_astrJungHangle.Length;
		private static String[] m_astrJongHangle = new String[] { "", "ㄱ", "ㄲ", "ㄳ", "ㄴ", "ㄵ", "ㄶ", "ㄷ", "ㄹ", "ㄺ", "ㄻ", "ㄼ", "ㄽ", "ㄾ", "ㄿ", "ㅀ", "ㅁ", "ㅂ", "ㅄ", "ㅅ", "ㅆ", "ㅇ", "ㅈ", "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㅎ" };
		private static String[] m_astrJongEnglish = new String[] { "", "r", "R", "rt", "s", "sw", "sg", "e", "f", "fr", "fa", "fq", "ft", "fx", "fv", "fg", "a", "q", "qt", "t", "T", "d", "w", "c", "z", "x", "v", "g" };
		private static int m_nNumOfJong = m_astrJongHangle.Length;

		/// <summary>입력 문자가 한글인 경우 자모 분리된 문자을 응답하며, 그렇지 않은 경우 입력 문자를 응답한다,</summary>
		/// <param name="ch">변환할 문자</param>
		/// <param name="bToEnglish">true인 경우 한글 자모를 영문 키 값으로 변환하며, 그렇지 않은 경우 한글 자모를 응답한다.</param>
		/// <returns>ch가 한글인 경우 한글 풀어 쓰기 문자열을 응답하며, 그렇지 않은 경우 ch를 응답한다.</returns>
		public static String[] SplitHangle(Char ch, bool bToEnglish) {
			try {
				if ((nUnicodeHangleStart <= ch) & (ch <= nUnicodeHangleEnd)) {
					int nHangleValue = ch - nUnicodeHangleStart;
					int nJong = nHangleValue % m_nNumOfJong; nHangleValue /= m_nNumOfJong;
					int nJung = nHangleValue % m_nNumOfJung; nHangleValue /= m_nNumOfJung;
					int nCho = nHangleValue % m_nNumOfCho;
					String[] astrCho, astrJung, astrJong;

					if (bToEnglish) {
						astrCho = m_astrChoEnglish;
						astrJung = m_astrJungEnglish;
						astrJong = m_astrJongEnglish;
					} else {
						astrCho = m_astrChoHangle;
						astrJung = m_astrJungHangle;
						astrJong = m_astrJongHangle;
					}

					String[] astrHangle = new String[3];
					astrHangle[0] = astrCho[nCho];
					astrHangle[1] = astrJung[nJung];
					astrHangle[2] = astrJong[nJong];

					return astrHangle;
				}
			} catch (Exception ex) {
				ex.ToString();
			}

			return new String[1] { ch.ToString() };
		}

		public const int KEYEVENTF_KEYDOWN = 0x00;
		public const int KEYEVENTF_EXTENDEDKEY = 0x01;
		public const int KEYEVENTF_KEYUP = 0x02;

		[DllImport("user32.dll")]
		public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr dwExtraInfo);
	}
}
