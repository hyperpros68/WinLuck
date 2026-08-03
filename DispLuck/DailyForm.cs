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
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinAtoV1
{
	public partial class DailyForm : Form
	{
		public DailyForm()
		{
			InitializeComponent();
		}

		private void DailyForm_Load(object sender, EventArgs e) {
			DispPoint();
		}

		private void DispPoint() {

			IEnumerable<PointInfo> result = null;

			result = (IEnumerable<PointInfo>)GlobalHelpers.mDB.Query()
						.OrderBy(p => p.date)
						//.GroupBy()
						.ToList();
			
			int sum = 0;
			lv_daily_list.Items.Clear();
			foreach (PointInfo point in result) {
				//ListViewItem item = new ListViewItem($"{point.pc_num,3} {point.date} {point.amt_1,10:n0} {point.bigo,10}");
				ListViewItem item = new ListViewItem(point.date);
				//item.SubItems.Add(point.date);
				item.SubItems.Add($"{point.amt_1,10:n0}");
				item.SubItems.Add($"");
				item.SubItems.Add($"{point.bigo,10}");
				lv_daily_list.Items.Add(item);
				sum += point.amt_1;
			}

			//lb_sum_amt.Text = string.Format($"합계 :{0:N0}", sum);
			lb_sum_amt.Text = string.Format($"합계:{sum, 9:N0}원");
			Debug.WriteLine(lb_sum_amt.Text);
		}

		private void button3_Click(object sender, EventArgs e) {
			PointInfo info = new PointInfo();
			info.date = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
			info.pc_num = Global.mSetInfo.pcNum;
			info.amt_1 = 1000;
			GlobalHelpers.mDB.Insert(info);

			DispPoint();
		}

		private void bt_close_Click(object sender, EventArgs e) {
			Close();
		}

		private void bt_clear_Click(object sender, EventArgs e) {
			DialogOneInput dialogOneInput = new DialogOneInput();
			dialogOneInput.title = "암호를 입력해 주세요";
			dialogOneInput.key = "암호";
			dialogOneInput.passchar = '*';

			dialogOneInput.ShowDialog();
			Debug.WriteLine(dialogOneInput.value);

			Debug.WriteLine(DispLuck.Properties.Settings.Default.agent_pass);
			if (!dialogOneInput.okFlag) return;

			if (DispLuck.Properties.Settings.Default.agent_pass.Equals(dialogOneInput.value)) {
				// 삭제를 한다.
				if (MessageBox.Show("전체 내역을 삭제 합니다.", "YesOrNo", MessageBoxButtons.YesNo) == DialogResult.Yes) {
					GlobalHelpers.mDB.DeleteMany("1=1");
					MessageBox.Show("전체 삭제 완료.");
					DispPoint();
				}
			} else {
				MessageBox.Show("비밀번호가 틀립니다.");
			}
			return;
		}

		private void lv_daily_list_SelectedIndexChanged(object sender, EventArgs e) {

		}
	}
}
