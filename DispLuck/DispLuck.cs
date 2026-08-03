using DispLuck.Info;
using DispLuck.WCFService;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DispLuck {
	internal static		class	DispLuck {
		/// <summary>
		/// 해당 애플리케이션의 주 진입점입니다.
		/// </summary>
		[STAThread]
		static void Main() {
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Global.Init();
			Application.Run(new MainForm());
		}
	}

	// 전역변수 설정
	public	static	class	Global {
		public	static	string	mAppPath;

		public	static	SetInfo		mSetInfo	= new SetInfo();
		public	static	bool		mStopTime	= false;
		public	static  MainForm	mMainForm	= null;
		public	static	int			mTotTime	= 0;

		public	static	Dictionary<string, byte> key_map = new Dictionary<string, byte>();

		// https://jacking75.github.io/NET_lib_LiteDB/
		public	static	LiteDatabase	mLDB;

		public	static	IWCFService		proxy	= null;


		//public static ImageUtil imageUtil = new ImageUtil();
		//public static DateUtil dateUtil = new DateUtil();
		//public static IniUtil iniUtil = new IniUtil();
		public static void Init() {
			//MessageBox.Show("Step Init 1");

			mLDB = new LiteDatabase("./input_amt.db");

			mSetInfo.Load(Const.gIniFile);
			//MessageBox.Show("Step Init 2");

			mAppPath = Path.GetDirectoryName(Application.ExecutablePath);
			// 생성자 인수는 파일 이름
			// Get a collection (or create, if doesn't exist)
			GlobalHelpers.mDB = mLDB.GetCollection<PointInfo>("InputInfo");

			//run the program again and close this one
			Console.WriteLine(System.Environment.GetCommandLineArgs()[0]);

			//MessageBox.Show("Step Init 3");
			// 있는지 확인....
			Debug.WriteLine(Assembly.GetEntryAssembly().Location);
			Debug.WriteLine(Path.GetFileName(Assembly.GetEntryAssembly().Location));
			Debug.WriteLine("ProductName :" + Application.ProductName);

			// F13, F14, ESC, Space, AltF4, Home ABCDEF
			key_map.Add("{F13}", 0x7C);
			key_map.Add("{F14}", 0x7D);
			key_map.Add("{ESC}", 0x1B);

			key_map.Add("{AltF4}", 0xC1);
			// Process.Start("shutdown.exe", "–r –f"); // xx 초 후 종료
			key_map.Add("{Space}", 0x20);
			// Process.Start("shutdown.exe", "-s -t 00"); // xx 초 후 종료
			key_map.Add("{Home}", 0x24);

			// 클라이언트에서 방화벽 수동으로 해야 함....
			//System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(System.Windows.Forms.Application.StartupPath + @"\Data");
			//Firewall.Add(Application.ProductName, Application.ExecutablePath, Firewall.Direction.INBOUND, Firewall.Action.ALLOW);
			//Firewall.Add(Application.ProductName, Application.ExecutablePath, Firewall.Direction.OUTBOUND, Firewall.Action.ALLOW);
			//MessageBox.Show("Step Init 4");
		}

		public static string AtoRequest(string api, NameValueCollection param) {
			try {
				WebClient myWebClient = new WebClient();
				myWebClient.Credentials = CredentialCache.DefaultCredentials;
				myWebClient.Encoding = Encoding.UTF8;

				Uri uri = new Uri("http://localhost:8080" + api);

				//myWebClient.UploadProgressChanged += new UploadProgressChangedEventHandler(UploadProgressCallback);
				//myWebClient.UploadFileCompleted += new UploadFileCompletedEventHandler(ploadFileCompleted);

				//string responseArray = myWebClient.DownloadString(uri);
				//string responseArray = myWebClient.UploadString(uri, "{\"app_code\": \"bigenergy\",\"username\": \"빅에너지\"}");
				byte[] responseArray = myWebClient.UploadValues(uri, param);
				string res = Encoding.ASCII.GetString(responseArray);
				Console.WriteLine("File upload started. " + res);

				myWebClient.Dispose();
				return res;
			} catch (WebException ex) {
				Console.WriteLine("\nResponse Exception :\n{0}", ex.ToString());
			}

			return "{\"code\":\"9998\", \"msg\":\"bad args\" }";
		}

	}

	public static class Const {
		public const string mVersion = @"1.0.0.1";
		public const string mAppName = @"DispLuck";                  // 로그파일 이름에 쓰이므로 한글 안된다....
		public const string mCompany = @"I-Tips";
		public const string mAppDesc = @"단말";

		/* DB접속이 느리다...
		public const string mDomain			= @"anyo2o.awooltech.com";

		public const string mDBName			= @"ato";
		public const string mDBUser			= @"root";
		public const string mDBPass			= @"sena5289";
		*/
		public const string mDomain = @"ato.awooltech.com";

		public const int gMgrPort = 9901;
		public const string gSchema = "ato";

		public const string gIniFile = @"..\\cfg\\DispLuck.ini";
	}
}
