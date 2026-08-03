namespace LuckKiosk {
	partial class MainFormV1 {
		/// <summary>
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent() {
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFormV1));
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.pn_pcs = new System.Windows.Forms.Panel();
			this.bt_hidden = new System.Windows.Forms.Button();
			this.tb_password = new System.Windows.Forms.TextBox();
			this.s_port = new System.IO.Ports.SerialPort(this.components);
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.bt_setting = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.bt_clear = new System.Windows.Forms.Button();
			this.cb_test_mode = new System.Windows.Forms.CheckBox();
			this.cb_full_screen = new System.Windows.Forms.CheckBox();
			this.bt_title = new CustomControls.RJControls.RJButton();
			this.lb_status_msg = new System.Windows.Forms.Label();
			this.tb_test_pc = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.tb_point_pc = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button1.Location = new System.Drawing.Point(78, 298);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(60, 18);
			this.button1.TabIndex = 1;
			this.button1.Text = "1000";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// label1
			// 
			this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(286, 322);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(38, 12);
			this.label1.TabIndex = 4;
			this.label1.Text = "label1";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// pn_pcs
			// 
			this.pn_pcs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.pn_pcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pn_pcs.Location = new System.Drawing.Point(12, 69);
			this.pn_pcs.Name = "pn_pcs";
			this.pn_pcs.Size = new System.Drawing.Size(522, 210);
			this.pn_pcs.TabIndex = 5;
			// 
			// bt_hidden
			// 
			this.bt_hidden.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.bt_hidden.Location = new System.Drawing.Point(530, 0);
			this.bt_hidden.Name = "bt_hidden";
			this.bt_hidden.Size = new System.Drawing.Size(14, 14);
			this.bt_hidden.TabIndex = 7;
			this.bt_hidden.Text = "button4";
			this.bt_hidden.UseVisualStyleBackColor = true;
			this.bt_hidden.Click += new System.EventHandler(this.bt_hidden_Click);
			// 
			// tb_password
			// 
			this.tb_password.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.tb_password.Font = new System.Drawing.Font("굴림체", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.tb_password.Location = new System.Drawing.Point(459, 17);
			this.tb_password.Name = "tb_password";
			this.tb_password.Size = new System.Drawing.Size(71, 26);
			this.tb_password.TabIndex = 8;
			this.tb_password.Visible = false;
			this.tb_password.TextChanged += new System.EventHandler(this.tb_password_TextChanged);
			this.tb_password.Leave += new System.EventHandler(this.tb_password_Leave);
			// 
			// button2
			// 
			this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button2.Location = new System.Drawing.Point(148, 298);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(60, 18);
			this.button2.TabIndex = 9;
			this.button2.Text = "5000";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// button3
			// 
			this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button3.Location = new System.Drawing.Point(218, 298);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(60, 18);
			this.button3.TabIndex = 10;
			this.button3.Text = "10000";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// button4
			// 
			this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button4.Location = new System.Drawing.Point(283, 298);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(60, 18);
			this.button4.TabIndex = 11;
			this.button4.Text = "50000";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			// 
			// button5
			// 
			this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button5.Location = new System.Drawing.Point(341, 317);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(75, 23);
			this.button5.TabIndex = 12;
			this.button5.Text = "002 charge";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			// 
			// bt_setting
			// 
			this.bt_setting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.bt_setting.Location = new System.Drawing.Point(8, 317);
			this.bt_setting.Name = "bt_setting";
			this.bt_setting.Size = new System.Drawing.Size(75, 23);
			this.bt_setting.TabIndex = 14;
			this.bt_setting.Text = "세팅";
			this.bt_setting.UseVisualStyleBackColor = true;
			this.bt_setting.Click += new System.EventHandler(this.bt_setting_Click);
			// 
			// button6
			// 
			this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.button6.Location = new System.Drawing.Point(161, 317);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(75, 23);
			this.button6.TabIndex = 15;
			this.button6.Text = "point";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			// 
			// bt_clear
			// 
			this.bt_clear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.bt_clear.Location = new System.Drawing.Point(356, 298);
			this.bt_clear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.bt_clear.Name = "bt_clear";
			this.bt_clear.Size = new System.Drawing.Size(60, 18);
			this.bt_clear.TabIndex = 16;
			this.bt_clear.Text = "Clear";
			this.bt_clear.UseVisualStyleBackColor = true;
			this.bt_clear.Click += new System.EventHandler(this.bt_clear_Click);
			// 
			// cb_test_mode
			// 
			this.cb_test_mode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.cb_test_mode.AutoSize = true;
			this.cb_test_mode.Location = new System.Drawing.Point(435, 300);
			this.cb_test_mode.Name = "cb_test_mode";
			this.cb_test_mode.Size = new System.Drawing.Size(80, 16);
			this.cb_test_mode.TabIndex = 17;
			this.cb_test_mode.Text = "test mode";
			this.cb_test_mode.UseVisualStyleBackColor = true;
			// 
			// cb_full_screen
			// 
			this.cb_full_screen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.cb_full_screen.AutoSize = true;
			this.cb_full_screen.Location = new System.Drawing.Point(435, 321);
			this.cb_full_screen.Name = "cb_full_screen";
			this.cb_full_screen.Size = new System.Drawing.Size(83, 16);
			this.cb_full_screen.TabIndex = 18;
			this.cb_full_screen.Text = "full screen";
			this.cb_full_screen.UseVisualStyleBackColor = true;
			this.cb_full_screen.CheckedChanged += new System.EventHandler(this.cb_full_screen_CheckedChanged);
			// 
			// bt_title
			// 
			this.bt_title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.bt_title.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_title.BackgroundColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_title.BorderColor = System.Drawing.Color.PaleVioletRed;
			this.bt_title.BorderRadius = 6;
			this.bt_title.BorderSize = 0;
			this.bt_title.FlatAppearance.BorderSize = 0;
			this.bt_title.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.bt_title.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_title.ForeColor = System.Drawing.Color.White;
			this.bt_title.Location = new System.Drawing.Point(12, 13);
			this.bt_title.Name = "bt_title";
			this.bt_title.Size = new System.Drawing.Size(522, 40);
			this.bt_title.TabIndex = 6;
			this.bt_title.Text = "지폐를 투입해 주세요";
			this.bt_title.TextColor = System.Drawing.Color.White;
			this.bt_title.TitleText = "";
			this.bt_title.UseVisualStyleBackColor = false;
			// 
			// lb_status_msg
			// 
			this.lb_status_msg.AutoSize = true;
			this.lb_status_msg.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_status_msg.Location = new System.Drawing.Point(12, 282);
			this.lb_status_msg.Name = "lb_status_msg";
			this.lb_status_msg.Size = new System.Drawing.Size(44, 13);
			this.lb_status_msg.TabIndex = 19;
			this.lb_status_msg.Text = "label2";
			// 
			// tb_test_pc
			// 
			this.tb_test_pc.Location = new System.Drawing.Point(9, 297);
			this.tb_test_pc.Name = "tb_test_pc";
			this.tb_test_pc.Size = new System.Drawing.Size(34, 21);
			this.tb_test_pc.TabIndex = 20;
			this.tb_test_pc.Text = "002";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(46, 300);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(17, 12);
			this.label2.TabIndex = 21;
			this.label2.Text = "번";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(140, 322);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(17, 12);
			this.label3.TabIndex = 23;
			this.label3.Text = "번";
			// 
			// tb_point_pc
			// 
			this.tb_point_pc.Location = new System.Drawing.Point(104, 319);
			this.tb_point_pc.Name = "tb_point_pc";
			this.tb_point_pc.Size = new System.Drawing.Size(34, 21);
			this.tb_point_pc.TabIndex = 22;
			this.tb_point_pc.Text = "003";
			// 
			// MainFormV1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(546, 349);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.tb_point_pc);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tb_test_pc);
			this.Controls.Add(this.lb_status_msg);
			this.Controls.Add(this.cb_full_screen);
			this.Controls.Add(this.cb_test_mode);
			this.Controls.Add(this.bt_clear);
			this.Controls.Add(this.button6);
			this.Controls.Add(this.bt_setting);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.tb_password);
			this.Controls.Add(this.bt_hidden);
			this.Controls.Add(this.bt_title);
			this.Controls.Add(this.pn_pcs);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.button1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "MainFormV1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LuckKiosk";
			this.Load += new System.EventHandler(this.MainFormV1_Load);
			this.Paint += new System.Windows.Forms.PaintEventHandler(this.MainFormV1_Paint);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel pn_pcs;
		private CustomControls.RJControls.RJButton bt_title;
		private System.Windows.Forms.Button bt_hidden;
		private System.Windows.Forms.TextBox tb_password;
		private System.IO.Ports.SerialPort s_port;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button bt_setting;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.Button bt_clear;
		private System.Windows.Forms.CheckBox cb_test_mode;
		private System.Windows.Forms.CheckBox cb_full_screen;
		private System.Windows.Forms.Label lb_status_msg;
		private System.Windows.Forms.TextBox tb_test_pc;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox tb_point_pc;
	}
}

