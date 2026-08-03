using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuckKiosk.dialog {
	public partial class DialogOneInput : Form {

		public	string	title;
		public	string	key;
		public	string	value;

		public	bool	okFlag	= false;

		public	char	passchar;

		public DialogOneInput() {
			InitializeComponent();
		}

		private void DialogOneInput_Load(object sender, EventArgs e) {
			if (!string.IsNullOrEmpty(title))
				this.Text	= title;

			lb_key.Text = key;
			tb_value.Text = value;

			if (!string.IsNullOrEmpty(char.ToString(passchar)))
				tb_value.PasswordChar = passchar;

		}

		private void bt_ok_Click(object sender, EventArgs e) {
			value	= tb_value.Text;
			okFlag	= true;
			Close();
		}
	}
}
