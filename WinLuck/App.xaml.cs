using Matrix.Xmpp.XHtmlIM;
using MatrixClient.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;

namespace MatrixClient
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public static class Global
	{
		public static IntPtr mHadle = IntPtr.Zero;

		public static string mDomain;
		public static string mAgentId;
		public static string mGroupNm;
		public static string mUserId;
	}

	public partial class App : Application
	{
		private void Application_Startup(object sender, StartupEventArgs e)
		{
			// The OpenFile() method is just an example of what you could do with the
			// parameter. The method should be declared on your MainWindow class, where
			// you could use a range of methods to process the passed file path

			if (e.Args.Length > 3) {
				Global.mDomain	= e.Args[0];
				Global.mAgentId = e.Args[1];
				Global.mGroupNm = e.Args[2];
				Global.mUserId	= e.Args[3];

				Settings.Default.domain		= Global.mDomain;
				Settings.Default.agent_id	= Global.mAgentId;
				Settings.Default.group_nm	= Global.mGroupNm;
				Settings.Default.user_id	= Global.mUserId;
				Settings.Default.Save();
			}
            else
            {
				Global.mDomain	= Settings.Default.domain;
				Global.mAgentId = Settings.Default.agent_id;
				Global.mGroupNm = Settings.Default.group_nm;
				Global.mUserId  = Settings.Default.user_id;
			}
			
			if (string.IsNullOrEmpty(Global.mGroupNm) || 
				string.IsNullOrEmpty(Global.mAgentId) ||
				string.IsNullOrEmpty(Global.mUserId) ||
				string.IsNullOrEmpty(Global.mDomain)) {
				MessageBox.Show("도메인 또는 그룹이나 사용자 ID가 없습니다.\n다시 설치해 주세요...");
				return;
			}

			//string args = $"{Global.mDomain} {Global.mGroupNm} {Global.mUserId}";
			//MessageBox.Show(args);

			/*
			Process[] processes = Process.GetProcessesByName("WinLuck");
			if (processes.Length > 1) {
				MessageBox.Show("이미 프로그램이 실행중 입니다", "알림 창", MessageBoxButton.OK);
				return;
			}
			*/
			//Global.mDomain = "192.168.0.93";
			MainWindow wnd = new MainWindow();
			//wnd.Show();
			wnd.Hide();

			//DispLuck dispLuck = new DispLuck();
			//dispLuck.ShowDialog();
		}

		//String ctx = "3434{Back}TRST{Tab}12";
		/*
		String ctx = "3434{Back}TRST{Tab}";
		Console.WriteLine("contents == {0}", ctx);
		Regex reg = new Regex(@"\{(\s*\w+\s*\w*)\}");
		MatchCollection resultColl = reg.Matches(ctx);

		List<byte[]> keys = new List<byte[]>();

		int pos = 0;
		foreach (Match mm in resultColl) {
			Group g = mm.Groups[1];
			Console.WriteLine("  mm.Groups[0] = {0}", mm.Groups[0]);
			Console.WriteLine("  mm.Groups[1] = {0}", mm.Groups[1]);
			Console.WriteLine("{0}={1}=", g.Index, g.Value.Trim());
			if (g.Index != pos + 1) {
				keys.Add(CnvKeys(ctx.Substring(pos, g.Index - pos - 1)));
				//keys.Append(txt.Substring(pos, g.Index - pos - 1));
				pos = g.Index;
			}
			//keys.Append(mm.Groups[0]);
			keys.Add(CnvKeys(mm.Groups[0].ToString()));
			pos = g.Index + mm.Groups[0].Length - 1;
		}
		if (pos == 0) {
			keys.Add(CnvKeys(ctx));
		}

		if (ctx.Length - 1 > pos) {
			//string last = ctx.Substring(pos, ctx.Length - pos);
			keys.Add(CnvKeys(ctx.Substring(pos, ctx.Length - pos)));
		}
		*/
	}
}
