namespace LuckKiosk 
{
	partial class DailyForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label2 = new System.Windows.Forms.Label();
			this.bt_close = new System.Windows.Forms.Button();
			this.lv_daily_list = new System.Windows.Forms.ListView();
			this.label3 = new System.Windows.Forms.Label();
			this.bt_clear = new System.Windows.Forms.Button();
			this.cb_PcNum = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lb_total_sum = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label2.Location = new System.Drawing.Point(3, 16);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(123, 24);
			this.label2.TabIndex = 6;
			this.label2.Text = "일일 정산";
			// 
			// bt_close
			// 
			this.bt_close.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_close.Location = new System.Drawing.Point(683, 10);
			this.bt_close.Name = "bt_close";
			this.bt_close.Size = new System.Drawing.Size(77, 31);
			this.bt_close.TabIndex = 7;
			this.bt_close.Text = "닫기";
			this.bt_close.UseVisualStyleBackColor = true;
			this.bt_close.Click += new System.EventHandler(this.bt_close_Click);
			// 
			// lv_daily_list
			// 
			this.lv_daily_list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lv_daily_list.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lv_daily_list.FullRowSelect = true;
			this.lv_daily_list.HideSelection = false;
			this.lv_daily_list.Location = new System.Drawing.Point(7, 76);
			this.lv_daily_list.Name = "lv_daily_list";
			this.lv_daily_list.Size = new System.Drawing.Size(753, 586);
			this.lv_daily_list.TabIndex = 0;
			this.lv_daily_list.TileSize = new System.Drawing.Size(320, 20);
			this.lv_daily_list.UseCompatibleStateImageBehavior = false;
			this.lv_daily_list.View = System.Windows.Forms.View.Tile;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label3.Location = new System.Drawing.Point(19, 59);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(705, 13);
			this.label3.TabIndex = 8;
			this.label3.Text = "PC      입력1금액(원)   입력2금액(원)      서비스 시간      PC         입력1금액(원)        입력2금액(원) " +
    "          서비스 시간";
			// 
			// bt_clear
			// 
			this.bt_clear.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_clear.Location = new System.Drawing.Point(583, 11);
			this.bt_clear.Name = "bt_clear";
			this.bt_clear.Size = new System.Drawing.Size(94, 31);
			this.bt_clear.TabIndex = 9;
			this.bt_clear.Text = "지우기";
			this.bt_clear.UseVisualStyleBackColor = true;
			this.bt_clear.Click += new System.EventHandler(this.bt_clear_Click);
			// 
			// cb_PcNum
			// 
			this.cb_PcNum.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.cb_PcNum.FormattingEnabled = true;
			this.cb_PcNum.Location = new System.Drawing.Point(238, 15);
			this.cb_PcNum.Name = "cb_PcNum";
			this.cb_PcNum.Size = new System.Drawing.Size(81, 27);
			this.cb_PcNum.TabIndex = 10;
			this.cb_PcNum.SelectedIndexChanged += new System.EventHandler(this.cb_PcNum_SelectedIndexChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label1.Location = new System.Drawing.Point(151, 17);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 24);
			this.label1.TabIndex = 11;
			this.label1.Text = "PC명 :";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label4.Location = new System.Drawing.Point(325, 16);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 24);
			this.label4.TabIndex = 12;
			this.label4.Text = "합계:";
			// 
			// lb_total_sum
			// 
			this.lb_total_sum.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_total_sum.Location = new System.Drawing.Point(395, 16);
			this.lb_total_sum.Name = "lb_total_sum";
			this.lb_total_sum.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.lb_total_sum.Size = new System.Drawing.Size(135, 24);
			this.lb_total_sum.TabIndex = 13;
			this.lb_total_sum.Text = "합계";
			this.lb_total_sum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// DailyForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(772, 664);
			this.Controls.Add(this.lb_total_sum);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cb_PcNum);
			this.Controls.Add(this.bt_clear);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.bt_close);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lv_daily_list);
			this.Name = "DailyForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "DailyForm";
			this.Load += new System.EventHandler(this.DailyForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button bt_close;
		private System.Windows.Forms.ListView lv_daily_list;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button bt_clear;
		private System.Windows.Forms.ComboBox cb_PcNum;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lb_total_sum;
	}
}