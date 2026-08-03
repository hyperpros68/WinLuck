namespace DispLuck {
	partial class MainForm {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.bt_lock = new System.Windows.Forms.Button();
			this.bt_unlock = new System.Windows.Forms.Button();
			this.date_timer = new System.Windows.Forms.Timer(this.components);
			this.lb_datetime = new System.Windows.Forms.Label();
			this.lb_index = new System.Windows.Forms.Label();
			this.pl_passwd = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.tb_passwd = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.sig_1_timer = new System.Windows.Forms.Timer(this.components);
			this.sig_2_timer = new System.Windows.Forms.Timer(this.components);
			this.lv_log = new System.Windows.Forms.ListView();
			this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.button4 = new System.Windows.Forms.Button();
			this.olt_message = new TestProject.OutlineTextLabel();
			this.otl_group = new TestProject.OutlineTextLabel();
			this.a1Panel2 = new Owf.Controls.A1Panel();
			this.ddc_time = new Owf.Controls.DigitalDisplayControl();
			this.s_port = new System.IO.Ports.SerialPort(this.components);
			this.pl_passwd.SuspendLayout();
			this.a1Panel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// bt_lock
			// 
			this.bt_lock.Location = new System.Drawing.Point(239, 39);
			this.bt_lock.Name = "bt_lock";
			this.bt_lock.Size = new System.Drawing.Size(88, 35);
			this.bt_lock.TabIndex = 1;
			this.bt_lock.Text = "Lock";
			this.bt_lock.UseVisualStyleBackColor = true;
			this.bt_lock.Click += new System.EventHandler(this.bt_lock_Click);
			// 
			// bt_unlock
			// 
			this.bt_unlock.Location = new System.Drawing.Point(239, 9);
			this.bt_unlock.Name = "bt_unlock";
			this.bt_unlock.Size = new System.Drawing.Size(88, 30);
			this.bt_unlock.TabIndex = 3;
			this.bt_unlock.Text = "UnLock";
			this.bt_unlock.UseVisualStyleBackColor = true;
			this.bt_unlock.Click += new System.EventHandler(this.bt_unlock_Click);
			// 
			// date_timer
			// 
			this.date_timer.Interval = 1000;
			this.date_timer.Tick += new System.EventHandler(this.date_timer_Tick);
			// 
			// lb_datetime
			// 
			this.lb_datetime.AutoSize = true;
			this.lb_datetime.Font = new System.Drawing.Font("돋움", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_datetime.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
			this.lb_datetime.Location = new System.Drawing.Point(11, 75);
			this.lb_datetime.Name = "lb_datetime";
			this.lb_datetime.Size = new System.Drawing.Size(206, 19);
			this.lb_datetime.TabIndex = 8;
			this.lb_datetime.Text = "2024-02-14 12:12:12";
			// 
			// lb_index
			// 
			this.lb_index.AutoSize = true;
			this.lb_index.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_index.Location = new System.Drawing.Point(138, 2);
			this.lb_index.Name = "lb_index";
			this.lb_index.Size = new System.Drawing.Size(80, 16);
			this.lb_index.TabIndex = 9;
			this.lb_index.Text = "[NO.***]";
			// 
			// pl_passwd
			// 
			this.pl_passwd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.pl_passwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pl_passwd.Controls.Add(this.label1);
			this.pl_passwd.Controls.Add(this.tb_passwd);
			this.pl_passwd.Location = new System.Drawing.Point(18, 69);
			this.pl_passwd.Name = "pl_passwd";
			this.pl_passwd.Size = new System.Drawing.Size(194, 32);
			this.pl_passwd.TabIndex = 12;
			this.pl_passwd.Visible = false;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label1.Location = new System.Drawing.Point(25, 5);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(68, 21);
			this.label1.TabIndex = 13;
			this.label1.Text = "비번:";
			// 
			// tb_passwd
			// 
			this.tb_passwd.Font = new System.Drawing.Font("굴림체", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.tb_passwd.Location = new System.Drawing.Point(91, 1);
			this.tb_passwd.Name = "tb_passwd";
			this.tb_passwd.PasswordChar = '*';
			this.tb_passwd.Size = new System.Drawing.Size(93, 29);
			this.tb_passwd.TabIndex = 12;
			this.tb_passwd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tb_passwd_KeyDown);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(240, 75);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(87, 27);
			this.button1.TabIndex = 13;
			this.button1.Text = "시간";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(182, 104);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(58, 23);
			this.button3.TabIndex = 16;
			this.button3.Text = "Log";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_ClickAsync);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(241, 104);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 23);
			this.button2.TabIndex = 17;
			this.button2.Text = "setting";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// sig_1_timer
			// 
			this.sig_1_timer.Interval = 15000;
			this.sig_1_timer.Tick += new System.EventHandler(this.sig_1_timer_Tick);
			// 
			// sig_2_timer
			// 
			this.sig_2_timer.Interval = 15000;
			this.sig_2_timer.Tick += new System.EventHandler(this.sig_2_timer_Tick);
			// 
			// lv_log
			// 
			this.lv_log.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
			this.lv_log.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lv_log.FullRowSelect = true;
			this.lv_log.HideSelection = false;
			this.lv_log.Location = new System.Drawing.Point(14, 133);
			this.lv_log.Name = "lv_log";
			this.lv_log.Size = new System.Drawing.Size(312, 295);
			this.lv_log.TabIndex = 18;
			this.lv_log.UseCompatibleStateImageBehavior = false;
			this.lv_log.View = System.Windows.Forms.View.Details;
			// 
			// columnHeader1
			// 
			this.columnHeader1.Text = "No";
			this.columnHeader1.Width = 40;
			// 
			// columnHeader2
			// 
			this.columnHeader2.Text = "내 용";
			this.columnHeader2.Width = 500;
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(118, 104);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(58, 23);
			this.button4.TabIndex = 19;
			this.button4.Text = "Exit";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			// 
			// olt_message
			// 
			this.olt_message.AutoSize = true;
			this.olt_message.BorderColor = System.Drawing.Color.Chartreuse;
			this.olt_message.Location = new System.Drawing.Point(10, 110);
			this.olt_message.Name = "olt_message";
			this.olt_message.Size = new System.Drawing.Size(121, 12);
			this.olt_message.TabIndex = 14;
			this.olt_message.Text = "outlineTextLabel1";
			this.olt_message.Visible = false;
			// 
			// otl_group
			// 
			this.otl_group.AutoSize = true;
			this.otl_group.BorderColor = System.Drawing.Color.DarkGray;
			this.otl_group.Font = new System.Drawing.Font("새굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.otl_group.ForeColor = System.Drawing.Color.SpringGreen;
			this.otl_group.Location = new System.Drawing.Point(15, 0);
			this.otl_group.Name = "otl_group";
			this.otl_group.Size = new System.Drawing.Size(87, 19);
			this.otl_group.TabIndex = 10;
			this.otl_group.Text = "PC Shop";
			// 
			// a1Panel2
			// 
			this.a1Panel2.BackColor = System.Drawing.Color.Transparent;
			this.a1Panel2.BorderColor = System.Drawing.SystemColors.HighlightText;
			this.a1Panel2.Controls.Add(this.ddc_time);
			this.a1Panel2.GradientEndColor = System.Drawing.Color.Silver;
			this.a1Panel2.GradientStartColor = System.Drawing.Color.Silver;
			this.a1Panel2.Image = null;
			this.a1Panel2.ImageLocation = new System.Drawing.Point(4, 4);
			this.a1Panel2.Location = new System.Drawing.Point(12, 25);
			this.a1Panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.a1Panel2.Name = "a1Panel2";
			this.a1Panel2.RoundCornerRadius = 29;
			this.a1Panel2.ShadowOffSet = 3;
			this.a1Panel2.Size = new System.Drawing.Size(206, 44);
			this.a1Panel2.TabIndex = 6;
			this.a1Panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseDown);
			this.a1Panel2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseMove);
			this.a1Panel2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseUp);
			// 
			// ddc_time
			// 
			this.ddc_time.BackColor = System.Drawing.Color.Transparent;
			this.ddc_time.DigitColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.ddc_time.DigitText = "00:00:00";
			this.ddc_time.ForeColor = System.Drawing.Color.Red;
			this.ddc_time.Location = new System.Drawing.Point(-5, 5);
			this.ddc_time.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
			this.ddc_time.Name = "ddc_time";
			this.ddc_time.Size = new System.Drawing.Size(190, 32);
			this.ddc_time.TabIndex = 1;
			this.ddc_time.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseDown);
			this.ddc_time.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseMove);
			this.ddc_time.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseUp);
			// 
			// s_port
			// 
			this.s_port.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.s_port_DataReceived);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(337, 435);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.lv_log);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.olt_message);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.pl_passwd);
			this.Controls.Add(this.otl_group);
			this.Controls.Add(this.lb_index);
			this.Controls.Add(this.lb_datetime);
			this.Controls.Add(this.a1Panel2);
			this.Controls.Add(this.bt_unlock);
			this.Controls.Add(this.bt_lock);
			this.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "DispLuck";
			this.TopMost = true;
			this.TransparencyKey = System.Drawing.SystemColors.Control;
			this.Load += new System.EventHandler(this.DispLuck_Load);
			this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseDown);
			this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseMove);
			this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DispLuck_MouseUp);
			this.pl_passwd.ResumeLayout(false);
			this.pl_passwd.PerformLayout();
			this.a1Panel2.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Button bt_lock;
		private System.Windows.Forms.Button bt_unlock;
		private System.Windows.Forms.Timer date_timer;
		private Owf.Controls.A1Panel a1Panel2;
		private Owf.Controls.DigitalDisplayControl ddc_time;
		private System.Windows.Forms.Label lb_datetime;
		private System.Windows.Forms.Label lb_index;
		private TestProject.OutlineTextLabel otl_group;
		private System.Windows.Forms.Panel pl_passwd;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox tb_passwd;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Timer sig_1_timer;
		private System.Windows.Forms.Timer sig_2_timer;
		private TestProject.OutlineTextLabel olt_message;
		private System.Windows.Forms.ListView lv_log;
		private System.Windows.Forms.ColumnHeader columnHeader1;
		private System.Windows.Forms.ColumnHeader columnHeader2;
		private System.Windows.Forms.Button button4;
		private System.IO.Ports.SerialPort s_port;
	}
}

