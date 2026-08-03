using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuckKiosk {
	public partial class PcInputForm : Form {

		public	string	pc_num;
		public	int		tot_amt = 0;
		public	int		cur_amt = 0;

		public	MainFormV1 mMainFormV1	= null;	

		public PcInputForm() {
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;		//윈도우테두리제거방법
		}

		private void	PcInputForm_Load(object sender, EventArgs e) {
			bt_pc_num.Text = pc_num + " 번";
			tb_pc_input.Text = tot_amt.ToString("#,##0");
			DoInput(-1);
		}

		private void bt_confirm_Click(object sender, EventArgs e) {
			Close();
			if (mMainFormV1 != null) {
				mMainFormV1.pc_confirm(pc_num, cur_amt);
			}
		}

		private void	tb_pc_input_TextChanged(object sender, EventArgs e) {
			string lgsText;

			lgsText = tb_pc_input.Text.Replace(",", ""); //** 숫자변환시 콤마로 발생하는 에러방지...
			tb_pc_input.Text = String.Format("{0:#,##0}", Convert.ToDouble(lgsText)) + " ";
			tb_pc_input.SelectionStart = tb_pc_input.TextLength; //** 캐럿을 맨 뒤로 보낸다...
			tb_pc_input.SelectionLength = 0;
		}

		private void	tb_cur_input_TextChanged(object sender, EventArgs e) {
			string lgsText;

			lgsText = tb_cur_input.Text.Replace(",", ""); //** 숫자변환시 콤마로 발생하는 에러방지...
			tb_cur_input.Text = String.Format("{0:#,##0}", Convert.ToDouble(lgsText)) + " ";
			tb_cur_input.SelectionStart = tb_cur_input.TextLength; //** 캐럿을 맨 뒤로 보낸다...
			tb_cur_input.SelectionLength = 0;
		}

		private	void	DoInput(int amt) {
			if (cur_amt + amt > tot_amt) {
				MessageBox.Show("더이상 금액을 사용할 수 없습니다");
				return;
			}
			if (amt == 0)		cur_amt = 0;
			else if (amt > 0)	cur_amt += amt;
			tb_cur_input.Text = cur_amt.ToString("#,##0");
		}

		private void	bt_clear_amt_Click(object sender, EventArgs e) {
			DoInput(0);
		}

		private void	bt_1000_Click(object sender, EventArgs e) {
			DoInput(1000);
		}

		private void	bt_5000_Click(object sender, EventArgs e) {
			DoInput(5000);
		}

		private void	bt_10000_Click(object sender, EventArgs e) {
			DoInput(10000);
		}

		private void bt_50000_Click(object sender, EventArgs e) {
			DoInput(50000);
		}

		private		void bt_cancel_Click(object sender, EventArgs e) {
			Close();
		}

		private		void bt_use_all_Click(object sender, EventArgs e) {
			cur_amt = 0;
			DoInput(tot_amt);
		}
	}
}
