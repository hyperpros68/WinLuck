namespace DispLuck {
	partial class ScreenForm {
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
			this.pb_screen = new System.Windows.Forms.PictureBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)(this.pb_screen)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// pb_screen
			// 
			this.pb_screen.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pb_screen.Location = new System.Drawing.Point(0, 0);
			this.pb_screen.Name = "pb_screen";
			this.pb_screen.Size = new System.Drawing.Size(428, 260);
			this.pb_screen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pb_screen.TabIndex = 0;
			this.pb_screen.TabStop = false;
			this.pb_screen.Click += new System.EventHandler(this.pb_screen_Click);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Location = new System.Drawing.Point(126, 61);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(211, 102);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "kjhkjhkjhkjhkhjk";
			this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
			// 
			// groupBox2
			// 
			this.groupBox2.Location = new System.Drawing.Point(170, 39);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(200, 100);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "groupBox2";
			// 
			// ScreenForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(428, 260);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.pb_screen);
			this.Name = "ScreenForm";
			this.Text = "ScreenForm";
			this.Load += new System.EventHandler(this.ScreenForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.pb_screen)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		public	System.Windows.Forms.PictureBox pb_screen;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.GroupBox groupBox2;
	}
}