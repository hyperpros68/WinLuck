using DispLuck;
using DispLuck.Info;
using LuckKiosk.dialog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinAtoV1
{
	public partial class SettingForm : Form
	{
		public	MainForm	mainForm	= null;

		public SettingForm()
		{
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;//윈도우테두리제거방법
		}

		public	void	DispSetting() {
			tb_pc_num.Text		= Global.mSetInfo.pcNum;
			cb_use_net.Checked	= Global.mSetInfo.useNet;
			tb_cur_pw.Text		= Global.mSetInfo.curPw;
			tb_new_pw.Text		= Global.mSetInfo.newPw;

			tb_time_rest.Text	= Global.mSetInfo.timeRest.ToString();
			tb_time_1000.Text	= Global.mSetInfo.time1000.ToString();
			tb_time_cou_1.Text	= Global.mSetInfo.timeCou1.ToString();
			tb_time_cou_2.Text	= Global.mSetInfo.timeCou2.ToString();
			tb_time_service.Text = Global.mSetInfo.timeService.ToString();

			tb_time_is_valid.Checked = Global.mSetInfo.alarmIsValid;
			tb_time_rest_min.Text = Global.mSetInfo.alarmRestMin.ToString();
			tb_time_trem_min.Text = Global.mSetInfo.alarmTermMin.ToString();

			tb_input_tot.Text = Global.mSetInfo.inputTot.ToString();
			tb_input_cou_1.Text = Global.mSetInfo.inputCou1.ToString();
			tb_input_cou_2.Text = Global.mSetInfo.inputCou2.ToString();

			cb_is_screen.Checked = Global.mSetInfo.outIsScreen;
			tb_screen_path.Text = Global.mSetInfo.outScreenPath;
			cb_is_lock_key.Checked = Global.mSetInfo.outIsLockKey;
			cb_is_kill_proc.Checked = Global.mSetInfo.outIsKillProc;
			cb_is_off_pc.Checked = Global.mSetInfo.outIsOffPc;

			ck_is_sig_1.Checked = Global.mSetInfo.outIsSig1;
			ck_is_loop_1.Checked = Global.mSetInfo.outIsLoop1;
			tb_tran_key_1.Text = Global.mSetInfo.outTranKey1;
			cb_tran_times_1.Text = Global.mSetInfo.outTranTimes1.ToString();
			cb_tran_spc_1.Text = Global.mSetInfo.outTranSpc1;
			ck_is_sig_2.Checked = Global.mSetInfo.outIsSig2;
			ck_is_loop_2.Checked = Global.mSetInfo.outIsLoop2;
			tb_tran_key_2.Text = Global.mSetInfo.outTranKey2;
			cb_tran_times_2.Text = Global.mSetInfo.outTranTimes2.ToString();
			cb_tran_spc_2.Text = Global.mSetInfo.outTranSpc2;

			tb_disp_top.Text = Global.mSetInfo.dispTop.ToString();
			tb_disp_left.Text = Global.mSetInfo.dispLeft.ToString();

			cb_is_1000.Checked = Global.mSetInfo.noteIs1000;
			cb_is_5000.Checked = Global.mSetInfo.noteIs5000;
			cb_is_10000.Checked = Global.mSetInfo.noteIs10000;
			cb_is_50000.Checked = Global.mSetInfo.noteIs50000;

			cb_cou_use_1.Checked = Global.mSetInfo.couUse1;
			cb_cou_out_1.Checked = Global.mSetInfo.couOut1;
			cb_cou_use_2.Checked = Global.mSetInfo.couUse2;
			cb_cou_out_2.Checked = Global.mSetInfo.couOut2;
		}

		public	int		GetValue(String text) {
			_ = int.TryParse(text, out int value);
			return	value;
		}

		public	void	SetInfo() {
			Global.mSetInfo.pcNum	= tb_pc_num.Text;
			Global.mSetInfo.useNet	= cb_use_net.Checked;
			Global.mSetInfo.curPw	= tb_cur_pw.Text;
			Global.mSetInfo.newPw	= tb_new_pw.Text;

			Global.mSetInfo.timeRest	= GetValue(tb_time_rest.Text);
			Global.mSetInfo.time1000	= GetValue(tb_time_1000.Text);
			Global.mSetInfo.timeCou1	= GetValue(tb_time_cou_1.Text);
			Global.mSetInfo.timeCou2	= GetValue(tb_time_cou_2.Text);
			Global.mSetInfo.timeService = GetValue(tb_time_service.Text);

			Global.mSetInfo.alarmIsValid	= tb_time_is_valid.Checked;
			Global.mSetInfo.alarmRestMin	= GetValue(tb_time_rest_min.Text);
			Global.mSetInfo.alarmTermMin	= GetValue(tb_time_trem_min.Text);

			Global.mSetInfo.inputTot		= GetValue(tb_input_tot.Text);
			Global.mSetInfo.inputCou1		= GetValue(tb_input_cou_1.Text);
			Global.mSetInfo.inputCou2		= GetValue(tb_input_cou_2.Text);

			Global.mSetInfo.outIsScreen		= cb_is_screen.Checked;
			Global.mSetInfo.outScreenPath	= tb_screen_path.Text;
			Global.mSetInfo.outIsLockKey	= cb_is_lock_key.Checked;
			Global.mSetInfo.outIsKillProc	= cb_is_kill_proc.Checked;
			Global.mSetInfo.outIsOffPc		= cb_is_off_pc.Checked;

			Global.mSetInfo.outIsSig1		= ck_is_sig_1.Checked;
			Global.mSetInfo.outIsLoop1		= ck_is_loop_1.Checked;
			Global.mSetInfo.outTranKey1		= tb_tran_key_1.Text;
			Global.mSetInfo.outTranTimes1	= GetValue(cb_tran_times_1.Text);
			Global.mSetInfo.outTranSpc1		= cb_tran_spc_1.Text;

			Global.mSetInfo.outIsSig2		= ck_is_sig_2.Checked;
			Global.mSetInfo.outIsLoop2		= ck_is_loop_2.Checked;
			Global.mSetInfo.outTranKey2		= tb_tran_key_2.Text;
			Global.mSetInfo.outTranTimes2	= GetValue(cb_tran_times_2.Text);
			Global.mSetInfo.outTranSpc2		= cb_tran_spc_2.Text;

			Global.mSetInfo.dispTop		= GetValue(tb_disp_top.Text);
			Global.mSetInfo.dispLeft	= GetValue(tb_disp_left.Text);

			Global.mSetInfo.noteIs1000	= cb_is_1000.Checked;
			Global.mSetInfo.noteIs5000	= cb_is_5000.Checked;
			Global.mSetInfo.noteIs10000	= cb_is_10000.Checked;
			Global.mSetInfo.noteIs50000	= cb_is_50000.Checked;

			Global.mSetInfo.couUse1		= cb_cou_use_1.Checked;
			Global.mSetInfo.couOut1		= cb_cou_out_1.Checked;
			Global.mSetInfo.couUse2		= cb_cou_use_2.Checked;
			Global.mSetInfo.couOut2		= cb_cou_out_2.Checked;
		}

		private void	SettingForm_Load(object sender, EventArgs e) {
			DispSetting();

			tb_pc_num.Text = Global.mSetInfo.pcNum;
			tb_time_rest.Text = mainForm.PointTime.ToString();
		}

		private void	bt_apply_pw_Click(object sender, EventArgs e) {
			// 현재 비밀번호가 맞는지.....

		}

		private void	bt_time_clear_Click(object sender, EventArgs e) {
			mainForm.PointTime = TimeSpan.Zero;
		}

		private void	bt_tot_clear_Click(object sender, EventArgs e) {
			Global.mSetInfo.inputTot = 0;
			Global.mSetInfo.inputCou1 = 0;
			Global.mSetInfo.inputCou2 = 0;

			tb_input_tot.Text	= Global.mSetInfo.inputTot.ToString();
			tb_input_cou_1.Text = Global.mSetInfo.inputCou1.ToString();
			tb_input_cou_2.Text = Global.mSetInfo.inputCou2.ToString();
		}

		private void	bt_tot_history_Click(object sender, EventArgs e) {

			// admin_pass를 5289$#@!
			DialogOneInput dialogOneInput = new DialogOneInput();
			dialogOneInput.title = "암호를 입력해 주세요";
			dialogOneInput.key = "암호";
			dialogOneInput.passchar = '*';

			dialogOneInput.ShowDialog();
			Debug.WriteLine(dialogOneInput.value);

			Debug.WriteLine(DispLuck.Properties.Settings.Default.agent_pass);
			if (!dialogOneInput.okFlag) return;

			if (DispLuck.Properties.Settings.Default.agent_pass.Equals(dialogOneInput.value)) {
				DailyForm form = new DailyForm();
				form.ShowDialog();
			} else {
				MessageBox.Show("비밀번호가 틀립니다.");
			}
			return;
		}

		private void	bt_search_path_Click(object sender, EventArgs e) {
			//파일오픈창 생성 및 설정
			OpenFileDialog ofd = new OpenFileDialog();
			string directoryName = Path.GetDirectoryName(tb_screen_path.Text);
			ofd.InitialDirectory = directoryName;
			ofd.Title = "파일 오픈 예제창";
			ofd.FileName = "test";
			ofd.Filter = "그림 파일 (*.jpg, *.gif, *.bmp) | *.jpg; *.gif; *.bmp; | 모든 파일 (*.*) | *.*";

			//파일 오픈창 로드
			DialogResult dr = ofd.ShowDialog();

			//OK버튼 클릭시
			if (dr == DialogResult.OK) {
				//File명과 확장자를 가지고 온다.
				string fileName = ofd.SafeFileName;
				//File경로와 File명을 모두 가지고 온다.
				string fileFullName = ofd.FileName;
				//File경로만 가지고 온다.
				string filePath = fileFullName.Replace(fileName, "");

				//출력 예제용 로직
				//label1.Text = "File Name  : " + fileName;
				//label2.Text = "Full Name  : " + fileFullName;
				//label3.Text = "File Path  : " + filePath;
				//File경로 + 파일명 리턴
				Global.mSetInfo.outScreenPath	= fileFullName;
				tb_screen_path.Text = Global.mSetInfo.outScreenPath;
			}
		}

		private void	bt_input_cou_1_Click(object sender, EventArgs e) {
			if (mainForm != null) {
				mainForm.SendSerial("sSTe");
			}
		}
		private void	bt_input_cou_2_Click(object sender, EventArgs e) {
			if (mainForm != null) {
				mainForm.SendSerial("sSUe");
			}
		}

		private void	bt_cou_save_1_Click(object sender, EventArgs e) {
			if (mainForm != null) {
				mainForm.SendSerial("sREe");
			}
		}

		private void	bt_cou_save_2_Click(object sender, EventArgs e) {
			if (mainForm != null) {
				mainForm.SendSerial("sREe");
			}
		}

		private void	bt_program_close_Click(object sender, EventArgs e) {
			Environment.Exit(0);
		}

		private void	bt_set_save_Click(object sender, EventArgs e) {
			SetInfo();
			Global.mSetInfo.Save(Const.gIniFile);
			Close();
		}

		private void	bt_close_Click(object sender, EventArgs e) {
			Close();
		}

		private void	label15_Click(object sender, EventArgs e) {

		}

		private void	tb_input_tot_TextChanged(object sender, EventArgs e) {
		/*
			string lgsText;
			try {
				lgsText = tb_input_tot.Text.Replace(",", ""); //** 숫자변환시 콤마로 발생하는 에러방지...
				tb_input_tot.Text = String.Format("{0:#,##0}", Convert.ToDouble(lgsText)) + " ";
				tb_input_tot.SelectionStart = tb_input_tot.TextLength; //** 캐럿을 맨 뒤로 보낸다...
				tb_input_tot.SelectionLength = 0;
			} catch { }
			*/
		}

		private void ck_is_loop_1_CheckedChanged(object sender, EventArgs e) {
			CheckBox cb = (CheckBox)sender;
			if (cb.Checked) {
				cb_tran_times_1.Visible = false;
			} else {
				cb_tran_times_1.Visible = true;
			}
        }

		private void ck_is_loop_2_CheckedChanged(object sender, EventArgs e) {
			CheckBox cb = (CheckBox)sender;
			if (cb.Checked) {
				cb_tran_times_2.Visible = false;
			} else {
				cb_tran_times_2.Visible = true;
			}
		}
	}
}
