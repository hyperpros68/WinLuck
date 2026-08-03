namespace LuckCmd {
	partial class WinMain {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WinMain));
			this.rb_process = new System.Windows.Forms.RadioButton();
			this.bt_stop = new System.Windows.Forms.Button();
			this.bt_remove = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.tb_domain = new System.Windows.Forms.TextBox();
			this.tb_index = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.tb_group = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.bt_install = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// rb_process
			// 
			this.rb_process.AutoSize = true;
			this.rb_process.Location = new System.Drawing.Point(27, 16);
			this.rb_process.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.rb_process.Name = "rb_process";
			this.rb_process.Size = new System.Drawing.Size(119, 19);
			this.rb_process.TabIndex = 0;
			this.rb_process.Text = "WinLuck 정지";
			this.rb_process.UseVisualStyleBackColor = true;
			// 
			// bt_stop
			// 
			this.bt_stop.Location = new System.Drawing.Point(194, 11);
			this.bt_stop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.bt_stop.Name = "bt_stop";
			this.bt_stop.Size = new System.Drawing.Size(55, 29);
			this.bt_stop.TabIndex = 1;
			this.bt_stop.Text = "정 지";
			this.bt_stop.UseVisualStyleBackColor = true;
			this.bt_stop.Click += new System.EventHandler(this.bt_stop_Click);
			// 
			// bt_remove
			// 
			this.bt_remove.Location = new System.Drawing.Point(27, 172);
			this.bt_remove.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.bt_remove.Name = "bt_remove";
			this.bt_remove.Size = new System.Drawing.Size(112, 29);
			this.bt_remove.TabIndex = 2;
			this.bt_remove.Text = "WinLuck 삭제";
			this.bt_remove.UseVisualStyleBackColor = true;
			this.bt_remove.Click += new System.EventHandler(this.bt_remove_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(34, 69);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 15);
			this.label1.TabIndex = 3;
			this.label1.Text = "도메인";
			// 
			// tb_domain
			// 
			this.tb_domain.Enabled = false;
			this.tb_domain.Location = new System.Drawing.Point(87, 62);
			this.tb_domain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tb_domain.Name = "tb_domain";
			this.tb_domain.Size = new System.Drawing.Size(114, 25);
			this.tb_domain.TabIndex = 4;
			this.tb_domain.Text = "atocoin.co.kr";
			// 
			// tb_index
			// 
			this.tb_index.Location = new System.Drawing.Point(87, 131);
			this.tb_index.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tb_index.Name = "tb_index";
			this.tb_index.Size = new System.Drawing.Size(114, 25);
			this.tb_index.TabIndex = 7;
			this.tb_index.Text = "001";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(34, 138);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(52, 15);
			this.label2.TabIndex = 5;
			this.label2.Text = "번   호";
			// 
			// tb_group
			// 
			this.tb_group.Location = new System.Drawing.Point(87, 98);
			this.tb_group.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tb_group.Name = "tb_group";
			this.tb_group.Size = new System.Drawing.Size(114, 25);
			this.tb_group.TabIndex = 6;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(34, 104);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(52, 15);
			this.label3.TabIndex = 7;
			this.label3.Text = "그   룹";
			// 
			// bt_install
			// 
			this.bt_install.Location = new System.Drawing.Point(146, 172);
			this.bt_install.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.bt_install.Name = "bt_install";
			this.bt_install.Size = new System.Drawing.Size(55, 29);
			this.bt_install.TabIndex = 8;
			this.bt_install.Text = "설 치";
			this.bt_install.UseVisualStyleBackColor = true;
			this.bt_install.Click += new System.EventHandler(this.bt_install_Click);
			// 
			// WinMain
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(263, 229);
			this.Controls.Add(this.bt_install);
			this.Controls.Add(this.tb_group);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.tb_index);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tb_domain);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.bt_remove);
			this.Controls.Add(this.bt_stop);
			this.Controls.Add(this.rb_process);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "WinMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "WinLuck 설정";
			this.Load += new System.EventHandler(this.WinMain_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.RadioButton rb_process;
		private System.Windows.Forms.Button bt_stop;
		private System.Windows.Forms.Button bt_remove;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox tb_domain;
		private System.Windows.Forms.TextBox tb_index;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox tb_group;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button bt_install;
	}
}

