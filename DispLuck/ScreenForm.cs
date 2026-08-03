using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DispLuck {
	public partial class ScreenForm : Form {

		public ScreenForm() {
			InitializeComponent();
		}

		private void ScreenForm_Load(object sender, EventArgs e) {
			//this.WindowState = FormWindowState.Maximized;
			this.FormBorderStyle = FormBorderStyle.None;
			this.TopMost = true;
			//this.Bounds	= Screen.PrimaryScreen.Bounds;
		}

		public	void	close() {
			this.Invoke(new Action(() => {
				Close();
			}));
		}

		private void pb_screen_Click(object sender, EventArgs e) {

		}

		private void groupBox1_Enter(object sender, EventArgs e) {

		}
	}
}
