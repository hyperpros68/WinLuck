namespace LuckKiosk {
	partial class PcTimeForm {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			this.tb_list_pc = new System.Windows.Forms.TextBox();
			this.bt_confirm = new System.Windows.Forms.Button();
			this.bt_cancel = new System.Windows.Forms.Button();
			this.tb_pc_time = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.bt_pc_num = new CustomControls.RJControls.RJButton();
			this.bt_title = new CustomControls.RJControls.RJButton();
			this.cb_all_pc = new System.Windows.Forms.CheckBox();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// tb_list_pc
			// 
			this.tb_list_pc.Font = new System.Drawing.Font("굴림", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.tb_list_pc.Location = new System.Drawing.Point(15, 138);
			this.tb_list_pc.Multiline = true;
			this.tb_list_pc.Name = "tb_list_pc";
			this.tb_list_pc.Size = new System.Drawing.Size(448, 121);
			this.tb_list_pc.TabIndex = 17;
			// 
			// bt_confirm
			// 
			this.bt_confirm.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_confirm.Location = new System.Drawing.Point(364, 89);
			this.bt_confirm.Name = "bt_confirm";
			this.bt_confirm.Size = new System.Drawing.Size(99, 35);
			this.bt_confirm.TabIndex = 18;
			this.bt_confirm.Text = "적 용";
			this.bt_confirm.UseVisualStyleBackColor = true;
			this.bt_confirm.Click += new System.EventHandler(this.bt_confirm_Click);
			// 
			// bt_cancel
			// 
			this.bt_cancel.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_cancel.Location = new System.Drawing.Point(365, 35);
			this.bt_cancel.Name = "bt_cancel";
			this.bt_cancel.Size = new System.Drawing.Size(99, 35);
			this.bt_cancel.TabIndex = 23;
			this.bt_cancel.Text = "닫 기";
			this.bt_cancel.UseVisualStyleBackColor = true;
			this.bt_cancel.Click += new System.EventHandler(this.bt_cancel_Click);
			// 
			// tb_pc_time
			// 
			this.tb_pc_time.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tb_pc_time.Font = new System.Drawing.Font("굴림", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.tb_pc_time.Location = new System.Drawing.Point(156, 34);
			this.tb_pc_time.Margin = new System.Windows.Forms.Padding(0, 0, 23, 0);
			this.tb_pc_time.Name = "tb_pc_time";
			this.tb_pc_time.Size = new System.Drawing.Size(112, 39);
			this.tb_pc_time.TabIndex = 24;
			this.tb_pc_time.Text = "0";
			this.tb_pc_time.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label2.Location = new System.Drawing.Point(274, 42);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(32, 21);
			this.label2.TabIndex = 25;
			this.label2.Text = "초";
			// 
			// bt_pc_num
			// 
			this.bt_pc_num.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.bt_pc_num.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_pc_num.BackgroundColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_pc_num.BorderColor = System.Drawing.Color.PaleVioletRed;
			this.bt_pc_num.BorderRadius = 6;
			this.bt_pc_num.BorderSize = 0;
			this.bt_pc_num.FlatAppearance.BorderSize = 0;
			this.bt_pc_num.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.bt_pc_num.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_pc_num.ForeColor = System.Drawing.Color.White;
			this.bt_pc_num.Location = new System.Drawing.Point(14, 32);
			this.bt_pc_num.Name = "bt_pc_num";
			this.bt_pc_num.Size = new System.Drawing.Size(128, 40);
			this.bt_pc_num.TabIndex = 22;
			this.bt_pc_num.Text = "추가 시간";
			this.bt_pc_num.TextColor = System.Drawing.Color.White;
			this.bt_pc_num.TitleText = "";
			this.bt_pc_num.UseVisualStyleBackColor = false;
			// 
			// bt_title
			// 
			this.bt_title.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.bt_title.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_title.BackgroundColor = System.Drawing.Color.MediumSlateBlue;
			this.bt_title.BorderColor = System.Drawing.Color.PaleVioletRed;
			this.bt_title.BorderRadius = 6;
			this.bt_title.BorderSize = 0;
			this.bt_title.FlatAppearance.BorderSize = 0;
			this.bt_title.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.bt_title.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_title.ForeColor = System.Drawing.Color.White;
			this.bt_title.Location = new System.Drawing.Point(14, 86);
			this.bt_title.Name = "bt_title";
			this.bt_title.Size = new System.Drawing.Size(128, 40);
			this.bt_title.TabIndex = 16;
			this.bt_title.Text = "적용 PC";
			this.bt_title.TextColor = System.Drawing.Color.White;
			this.bt_title.TitleText = "";
			this.bt_title.UseVisualStyleBackColor = false;
			// 
			// cb_all_pc
			// 
			this.cb_all_pc.AutoSize = true;
			this.cb_all_pc.Font = new System.Drawing.Font("굴림", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.cb_all_pc.Location = new System.Drawing.Point(167, 96);
			this.cb_all_pc.Name = "cb_all_pc";
			this.cb_all_pc.Size = new System.Drawing.Size(105, 24);
			this.cb_all_pc.TabIndex = 27;
			this.cb_all_pc.Text = "전체 PC";
			this.cb_all_pc.UseVisualStyleBackColor = true;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label1.Location = new System.Drawing.Point(12, 273);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(331, 21);
			this.label1.TabIndex = 28;
			this.label1.Text = "* 콤마로 구분 (예:001,002~~~)";
			// 
			// PcTimeForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(476, 329);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cb_all_pc);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tb_pc_time);
			this.Controls.Add(this.bt_cancel);
			this.Controls.Add(this.bt_pc_num);
			this.Controls.Add(this.bt_confirm);
			this.Controls.Add(this.tb_list_pc);
			this.Controls.Add(this.bt_title);
			this.DoubleBuffered = true;
			this.Name = "PcTimeForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PcTimeForm";
			this.Load += new System.EventHandler(this.PcInputForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private CustomControls.RJControls.RJButton bt_title;
		private System.Windows.Forms.TextBox tb_list_pc;
		private System.Windows.Forms.Button bt_confirm;
		private CustomControls.RJControls.RJButton bt_pc_num;
		private System.Windows.Forms.Button bt_cancel;
		private System.Windows.Forms.TextBox tb_pc_time;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox cb_all_pc;
		private System.Windows.Forms.Label label1;
	}
}