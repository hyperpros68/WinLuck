namespace LuckKiosk.dialog {
	partial class DialogOneInput {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DialogOneInput));
			this.tb_value = new System.Windows.Forms.TextBox();
			this.bt_ok = new System.Windows.Forms.Button();
			this.lb_key = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// tb_value
			// 
			this.tb_value.Location = new System.Drawing.Point(118, 23);
			this.tb_value.Name = "tb_value";
			this.tb_value.PasswordChar = '*';
			this.tb_value.Size = new System.Drawing.Size(175, 29);
			this.tb_value.TabIndex = 0;
			// 
			// bt_ok
			// 
			this.bt_ok.Location = new System.Drawing.Point(309, 19);
			this.bt_ok.Name = "bt_ok";
			this.bt_ok.Size = new System.Drawing.Size(88, 34);
			this.bt_ok.TabIndex = 1;
			this.bt_ok.Text = "확 인";
			this.bt_ok.UseVisualStyleBackColor = true;
			this.bt_ok.Click += new System.EventHandler(this.bt_ok_Click);
			// 
			// lb_key
			// 
			this.lb_key.Location = new System.Drawing.Point(12, 25);
			this.lb_key.Name = "lb_key";
			this.lb_key.Size = new System.Drawing.Size(100, 25);
			this.lb_key.TabIndex = 2;
			this.lb_key.Text = "label1";
			this.lb_key.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// DialogOneInput
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(415, 77);
			this.Controls.Add(this.lb_key);
			this.Controls.Add(this.bt_ok);
			this.Controls.Add(this.tb_value);
			this.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "DialogOneInput";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "DialogOneInput";
			this.Load += new System.EventHandler(this.DialogOneInput_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox tb_value;
		private System.Windows.Forms.Button bt_ok;
		private System.Windows.Forms.Label lb_key;
	}
}