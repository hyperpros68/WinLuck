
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

namespace LuckKiosk
{
	public partial class SettingForm : Form
	{
		public	MainFormV1	mMainFormV1 = null;

		public	SettingForm()
		{
			InitializeComponent();
		}

		public	void	DispSetting() {
			tb_cur_pw.Text		= Global.mSetInfo.curPw;
			tb_new_pw.Text		= Global.mSetInfo.newPw;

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
			Global.mSetInfo.curPw	= tb_cur_pw.Text;
			Global.mSetInfo.newPw	= tb_new_pw.Text;

			Global.mSetInfo.noteIs1000	= cb_is_1000.Checked;
			Global.mSetInfo.noteIs5000	= cb_is_5000.Checked;
			Global.mSetInfo.noteIs10000	= cb_is_10000.Checked;
			Global.mSetInfo.noteIs50000	= cb_is_50000.Checked;

			Global.mSetInfo.couUse1		= cb_cou_use_1.Checked;
			Global.mSetInfo.couOut1		= cb_cou_out_1.Checked;
			Global.mSetInfo.couUse2		= cb_cou_use_2.Checked;
			Global.mSetInfo.couOut2		= cb_cou_out_2.Checked;
		}

		private void SettingForm_Load(object sender, EventArgs e) {
			DispSetting();
		}

		private void bt_apply_pw_Click(object sender, EventArgs e) {
			// 현재 비밀번호가 맞는지.....
		}

		private void bt_time_clear_Click(object sender, EventArgs e) {

		}

		private void bt_tot_history_Click(object sender, EventArgs e) {
			DailyForm form = new DailyForm();
			form.ShowDialog();
		}


		private void bt_input_cou_1_Click(object sender, EventArgs e) {

		}

		private void bt_cou_save_1_Click(object sender, EventArgs e) {

		}

		private void bt_input_cou_2_Click(object sender, EventArgs e) {

		}

		private void bt_set_save_Click(object sender, EventArgs e) {
			SetInfo();
			Global.mSetInfo.Save(Const.gIniFile);
		}

		private void bt_clear_amt_Click(object sender, EventArgs e) {
			if (mMainFormV1 != null) {
				mMainFormV1.pc_confirm("", -1);
			}
		}

		private void bt_set_save_Click_1(object sender, EventArgs e) {
			SetInfo();
			Global.mSetInfo.Save(Const.gIniFile);
		}

		private void bt_close_Click(object sender, EventArgs e) {
			Close();
		}

		private void bt_set_time_Click(object sender, EventArgs e) {
			PcTimeForm pcTimeForm = new PcTimeForm();
			pcTimeForm.mMainFormV1 = mMainFormV1;
			pcTimeForm.ShowDialog();
		}

		DateTime prev_tick = DateTime.Now;
		int tick_step = 0;
		private void label43_Click(object sender, EventArgs e) {
			var cur_time = DateTime.Now;

			//get difference of two dates
			var diffOfDates = cur_time - prev_tick;
			Console.WriteLine("Difference in Ticks: {0}, tick_step : {1}", diffOfDates.Ticks, tick_step);
			if (diffOfDates.Ticks < 5177215) {
				if (tick_step > 5) {
					Console.WriteLine("OK");
					// admin_pass를 5289$#@!
					DialogOneInput dialogOneInput = new DialogOneInput();
					dialogOneInput.title = "암호를 입력해 주세요";
					dialogOneInput.key = "암호";
					dialogOneInput.passchar = '*';

					dialogOneInput.ShowDialog();
					Debug.WriteLine(dialogOneInput.value);

					if (Properties.Settings.Default.admin_pass.Equals(dialogOneInput.value)) {
						MessageBox.Show(Properties.Settings.Default.agent_pass);
					}

					tick_step = 0;
				} else tick_step++;
			} else {
				tick_step = 0;
			}
			prev_tick = cur_time;
		}

		private void bt_admin_Click(object sender, EventArgs e) {
			// admin_pass를 5289$#@!
			DialogOneInput dialogOneInput = new DialogOneInput();
			dialogOneInput.title = "현재 암호를 입력해 주세요";
			dialogOneInput.key = "암호";
			dialogOneInput.passchar = '*';

			dialogOneInput.ShowDialog();
			Debug.WriteLine(dialogOneInput.value);
			if (!dialogOneInput.okFlag)		return;

			if (Properties.Settings.Default.agent_pass.Equals(dialogOneInput.value)) {
				DialogOneInput dialog1 = new DialogOneInput();
				dialog1.title = "변경할 암호를 입력해 주세요";
				dialog1.key = "암호";
				//dialog1.passchar = '*';

				dialog1.ShowDialog();
				Debug.WriteLine(dialogOneInput.value);
				if (!dialog1.okFlag)	return;
				Properties.Settings.Default.agent_pass	= dialog1.value;
				Properties.Settings.Default.Save();
			} else {
				MessageBox.Show("비밀번호가 틀립니다.");
			}
		}
	}
}
