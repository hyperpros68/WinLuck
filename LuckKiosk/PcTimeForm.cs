using DispLuck.Info;
using LuckKiosk.Info;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WCFService;

namespace LuckKiosk {
	public partial class PcTimeForm : Form {

		public	string	pc_num;
		public	int		tot_amt = 0;
		public	int		cur_amt = 0;

		public	MainFormV1 mMainFormV1	= null;	

		public	PcTimeForm() {
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;		//윈도우테두리제거방법
		}

		private void	PcInputForm_Load(object sender, EventArgs e) {
		}

		private void bt_confirm_Click(object sender, EventArgs e) {
			//Close();

			if (!cb_all_pc.Checked && string.IsNullOrEmpty(tb_list_pc.Text)) {
				MessageBox.Show("적용할 PC를 선택해 주세요!");
				return;
			}

			if (mMainFormV1 == null) {
				MessageBox.Show("시스템이 정상적이지 않습니다. 리부팅 해주세요..");
			}

			LuckToken	token = new LuckToken("AddTime", tb_pc_time.Text);

			if (cb_all_pc.Checked) {
				foreach (KeyValuePair<string, LuckChild> kv in Global.mClients) {
					Debug.WriteLine($"Pc Num : {kv.Key} send callback");
					LuckChild child = kv.Value;
					int retv = mMainFormV1.mMessageService.Callback(child.id, token.cmd, token.ToString());
					if (retv != 1) {
						Debug.WriteLine($"{child.id} don't callback");
						//MessageBox.Show($"{child.id} don't callback");
					}
				}
			} else {
				string[] clients = tb_list_pc.Text.Split(',');
				foreach (string id in clients) {
					Debug.WriteLine($"Pc Num : {id} send callback");
					int retv = mMainFormV1.mMessageService.Callback(id.Trim(), token.cmd, token.ToString());
					if (retv != 1) {
						Debug.WriteLine($"{id} don't callback");
						//MessageBox.Show($"{id} don't callback");
					}
				}
			}


			/*
			try {
				LuckChild child = Global.mClients["002"];
				if (child.session != null) {
					int retv = mMainFormV1.mMessageService.Callback("002", "test", "button click");
					//if (!"OK".Equals(retv)) {
					//	child.button.BackColor = System.Drawing.Color.DarkOrange;
					//}
				}
			} catch { }
			*/
			//mMainFormV1.pc_confirm(pc_num, cur_amt);
		}

		private		void bt_cancel_Click(object sender, EventArgs e) {
			Close();
		}
	}
}
