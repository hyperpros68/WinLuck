using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuckCmd {
	internal static class Program {
		/// <summary>
		/// 해당 애플리케이션의 주 진입점입니다.
		/// </summary>
		[STAThread]
		static void Main() {
			if (IsAdministrator() == false) // 관리자 권한으로 실행되지 않는 경우라면 ..
			{
				try {
					ProcessStartInfo procInfo = new ProcessStartInfo();
					procInfo.UseShellExecute = true;
					procInfo.FileName = Application.ExecutablePath;
					procInfo.WorkingDirectory = Environment.CurrentDirectory;
					procInfo.Verb = "runas";
					Process.Start(procInfo);
				} catch (Exception ex) {
					// 사용자가 프로그램을 관리자 권한으로 실행하기를 원하지 않을 경우에 대한 처리
					MessageBox.Show(ex.Message);
					return;
				}
			} else { // 처음부터 프로그램은 관리자 권한으로 실행되고 있는
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);

				string[] args = Environment.GetCommandLineArgs();
				/*
				if (args.Length > 1) {
					Properties.Settings.Default.group = args[1];
					Properties.Settings.Default.Save();
				}
				*/

				String line;
				try {
					//Pass the file path and file name to the StreamReader constructor
					StreamReader sr = new StreamReader(".\\LuckCmd.key");
					//Read the first line of text
					line = sr.ReadLine();
					//Continue to read until you reach end of file
					sr.Close();

					// Base64 인코드된 문자열을 바이트배열로 변환
					byte[] keyBytes = Convert.FromBase64String(line);
					// 바이트들을 다시 유니코드 문자열로
					string keyStr = Encoding.Unicode.GetString(keyBytes);
					keyBytes = Convert.FromBase64String(keyStr);
					keyStr = Encoding.Unicode.GetString(keyBytes);

					Properties.Settings.Default.group = keyStr;
					Properties.Settings.Default.Save();
				} catch (Exception e) {
					Console.WriteLine("Exception: " + e.Message);
				} finally {
					Console.WriteLine("Executing finally block.");
				}

				string s = "agentgggg";
				byte[] bytes = Encoding.Unicode.GetBytes(s);

				// 바이트들을 Base64로 변환
				string base64 = Convert.ToBase64String(bytes);
				bytes	= Encoding.Unicode.GetBytes(base64);
				base64	= Convert.ToBase64String(bytes);

				Console.WriteLine(base64);

				// ## 예제 B. 디코딩 ##
				// Base64 인코드된 문자열을 바이트배열로 변환
				byte[] orgBytes = Convert.FromBase64String(base64);
				// 바이트들을 다시 유니코드 문자열로
				string orgStr = Encoding.Unicode.GetString(orgBytes);
				orgBytes = Convert.FromBase64String(orgStr);
				orgStr = Encoding.Unicode.GetString(orgBytes);

				// 출력: John 굿모닝
				Console.WriteLine(orgStr);

				Application.Run(new WinMain(args));
			}
		}

		public static bool IsAdministrator() {
			WindowsIdentity identity = WindowsIdentity.GetCurrent();

			if (identity != null) {
				WindowsPrincipal principal = new WindowsPrincipal(identity);
				return principal.IsInRole(WindowsBuiltInRole.Administrator);
			}
			return false;
		}
	}
}
