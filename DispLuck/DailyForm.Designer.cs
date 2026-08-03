namespace WinAtoV1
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
			this.ch_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.ch_input_1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.ch_input_2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.ch_service = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.bt_clear = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.lb_sum_amt = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label2.Location = new System.Drawing.Point(3, 12);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(60, 24);
			this.label2.TabIndex = 6;
			this.label2.Text = "정산";
			// 
			// bt_close
			// 
			this.bt_close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.bt_close.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_close.Location = new System.Drawing.Point(392, 8);
			this.bt_close.Name = "bt_close";
			this.bt_close.Size = new System.Drawing.Size(82, 31);
			this.bt_close.TabIndex = 7;
			this.bt_close.Text = "종료";
			this.bt_close.UseVisualStyleBackColor = true;
			this.bt_close.Click += new System.EventHandler(this.bt_close_Click);
			// 
			// lv_daily_list
			// 
			this.lv_daily_list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lv_daily_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.lv_daily_list.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lv_daily_list.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ch_date,
            this.ch_input_1,
            this.ch_input_2,
            this.ch_service});
			this.lv_daily_list.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lv_daily_list.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
			this.lv_daily_list.FullRowSelect = true;
			this.lv_daily_list.GridLines = true;
			this.lv_daily_list.HideSelection = false;
			this.lv_daily_list.Location = new System.Drawing.Point(7, 46);
			this.lv_daily_list.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.lv_daily_list.Name = "lv_daily_list";
			this.lv_daily_list.Size = new System.Drawing.Size(466, 566);
			this.lv_daily_list.TabIndex = 115;
			this.lv_daily_list.UseCompatibleStateImageBehavior = false;
			this.lv_daily_list.View = System.Windows.Forms.View.Details;
			this.lv_daily_list.SelectedIndexChanged += new System.EventHandler(this.lv_daily_list_SelectedIndexChanged);
			// 
			// ch_date
			// 
			this.ch_date.Text = "날  자";
			this.ch_date.Width = 150;
			// 
			// ch_input_1
			// 
			this.ch_input_1.Text = "입력1금액(원)";
			this.ch_input_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.ch_input_1.Width = 100;
			// 
			// ch_input_2
			// 
			this.ch_input_2.Text = "입력2금액(원)";
			this.ch_input_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.ch_input_2.Width = 100;
			// 
			// ch_service
			// 
			this.ch_service.Text = "서비스 시간";
			this.ch_service.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.ch_service.Width = 100;
			// 
			// bt_clear
			// 
			this.bt_clear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.bt_clear.Font = new System.Drawing.Font("굴림체", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.bt_clear.Location = new System.Drawing.Point(289, 8);
			this.bt_clear.Name = "bt_clear";
			this.bt_clear.Size = new System.Drawing.Size(99, 31);
			this.bt_clear.TabIndex = 116;
			this.bt_clear.Text = "지우기";
			this.bt_clear.UseVisualStyleBackColor = true;
			this.bt_clear.Click += new System.EventHandler(this.bt_clear_Click);
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(340, -3);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(75, 23);
			this.button3.TabIndex = 119;
			this.button3.Text = "button3";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// lb_sum_amt
			// 
			this.lb_sum_amt.AutoSize = true;
			this.lb_sum_amt.Font = new System.Drawing.Font("굴림체", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_sum_amt.Location = new System.Drawing.Point(77, 12);
			this.lb_sum_amt.Name = "lb_sum_amt";
			this.lb_sum_amt.Size = new System.Drawing.Size(123, 24);
			this.lb_sum_amt.TabIndex = 120;
			this.lb_sum_amt.Text = "일일 정산";
			this.lb_sum_amt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// DailyForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(488, 623);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.bt_clear);
			this.Controls.Add(this.lv_daily_list);
			this.Controls.Add(this.bt_close);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lb_sum_amt);
			this.Name = "DailyForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "일일 정산";
			this.Load += new System.EventHandler(this.DailyForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button bt_close;
		private System.Windows.Forms.ListView lv_daily_list;
		private System.Windows.Forms.ColumnHeader ch_date;
		private System.Windows.Forms.ColumnHeader ch_input_1;
		private System.Windows.Forms.ColumnHeader ch_input_2;
		private System.Windows.Forms.ColumnHeader ch_service;
		private System.Windows.Forms.Button bt_clear;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Label lb_sum_amt;
	}
}