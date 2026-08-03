using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LuckCmd {
	public partial class WinMain : Form {

		Process[] processes;

		//string AppName = "WinLuck";
		string	AppName	= "Windows";
		string	runKey	= @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Run";

		public WinMain(string[] args) {
			InitializeComponent();
		}

		private void	WinMain_Load(object sender, EventArgs e) {
			//if (e.Args.Length == 2) {
			tb_group.Text = Properties.Settings.Default.group;
			tb_index.Text = Properties.Settings.Default.index;

			processes = Process.GetProcessesByName("WinLuck");
			if (processes.Length > 0) {
				rb_process.Checked = true;
				rb_process.Text = "WinLuck 실행 중";
			} else {
				rb_process.Checked = false;
				rb_process.Text = "WinLuck 정지 됨";
			}

			this.ActiveControl = tb_index;
			tb_index.Focus();
		}

		private void	bt_stop_Click(object sender, EventArgs e) {
			foreach(Process process in processes) {
				process.Kill();
			}
			rb_process.Checked = false;
			rb_process.Text = "WinLuck 정지 됨";
		}

		private void bt_remove_Click(object sender, EventArgs e) {

			using (RegistryKey strUpKey = Registry.LocalMachine.OpenSubKey(runKey, true)) {
				try {
					// 키가 이미 존재할때만 제거
					if (strUpKey.GetValue(AppName) != null)
						strUpKey.DeleteValue(AppName, false);

					strUpKey.Close();
				} catch (Exception ex) {
					Console.WriteLine(ex.Message);
				}
			}

			processes = Process.GetProcessesByName("WinLuck");
			foreach (Process process in processes) {
				process.Kill();
			}
			/*
			DirectoryInfo di = new DirectoryInfo(Application.StartupPath);
			FileInfo[] files = di.GetFiles();
			foreach (FileInfo file in files) {
				if (!"LuckCmd.exe".Equals(file.Name)) 
					file.Delete();
			}
			foreach (DirectoryInfo dir in di.GetDirectories()) {
				dir.Delete(true);
			}
			*/
			Console.WriteLine("Files deleted successfully");
		}

		private void bt_install_Click(object sender, EventArgs e) {
			if (string.IsNullOrEmpty(tb_group.Text) || tb_group.Text.Length < 2) {
				MessageBox.Show("그룹명이 적당하지 않습니다.");
				return;
			}

			Properties.Settings.Default.group = tb_group.Text;
			Properties.Settings.Default.index = tb_index.Text;
			Properties.Settings.Default.Save();

			//string runKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
			RegistryKey strUpKey = Registry.LocalMachine.OpenSubKey(runKey);
			//if (strUpKey.GetValue(AppName) == null) {
				strUpKey.Close();

				strUpKey = Registry.LocalMachine.OpenSubKey(runKey, true);

				// 시작프로그램 등록명과 exe경로를 레지스트리에 등록

				string exePath = System.IO.Directory.GetCurrentDirectory() + "\\WinLuck.exe";
				//strUpKey.SetValue(AppName, "C:\\AnyLuck\\bin\\WinLuck.exe");
				strUpKey.SetValue(AppName, exePath);
			//}

			MessageBox.Show("Add Startup Success");

			string args = $"{tb_domain.Text} {tb_group.Text} {tb_group.Text} {tb_group.Text}_{tb_index.Text}";
			Process.Start(".\\WinLuck", args);

			Thread.Sleep(1000);

			processes = Process.GetProcessesByName("WinLuck");
			if (processes.Length > 0) {
				rb_process.Checked = true;
				rb_process.Text = "WinLuck 실행 중";
			} else {
				rb_process.Checked = false;
				rb_process.Text = "WinLuck 정지 됨";
			}
		}
	}
}
