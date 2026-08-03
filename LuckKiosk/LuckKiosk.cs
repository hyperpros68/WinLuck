using DispLuck.Info;
using LiteDB;
using LuckKiosk.Info;
using LuckKiosk.WCFService;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WCFService;
using static System.Net.WebRequestMethods;

// -
// https://www.codeproject.com/Articles/1043318/Implement-A-Duplex-Service-Using-WCF-Beginners-Tut
namespace LuckKiosk {
	internal static class LuckKiosk {

		/// <summary>
		/// 해당 애플리케이션의 주 진입점입니다.
		/// </summary>
		[STAThread]
		static	void	Main() {
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			if (Global.Init() > 0) {
				Application.Run(new MainFormV1());
			}
			//var mapper = MapperConfig.InitializeAutomapper();
		}
	}

	// 전역변수 설정
	public	class	Global {
		public	static	string	mAppPath;

		public  static  string  mAppVersion;
		public	static	SetInfo mSetInfo		= new SetInfo();

		// https://jacking75.github.io/NET_lib_LiteDB/
		public	static	LiteDatabase mLDB;
		//public	static	LuckCallbakContainer	mClients	= new LuckCallbakContainer();
		//public static Dictionary<string, OperationContext> clients = new Dictionary<string, OperationContext>();
		//public static Dictionary<string, PcClient> clients = new Dictionary<string, PcClient>();
		public	static	Dictionary<string, LuckChild> mClients = new Dictionary<string, LuckChild>();


		public	static	int		mTotalAmt = 0;

		//public static ImageUtil imageUtil = new ImageUtil();
		//public static DateUtil dateUtil = new DateUtil();
		//public static IniUtil iniUtil = new IniUtil();
		public	static	int		Init() {

			mLDB	= new LiteDatabase("./kiosk_amt.db");
			int	ret	= mSetInfo.Load(Const.gIniFile);
			if (ret < 1) {
				MessageBox.Show($"초기화 에러입니다.[CODE:{ret}]");
				return -1;
			}
			StringBuilder str_temp = new StringBuilder();
			GetPrivateProfileString("System", "DeviceID", "", str_temp, 1000, Const.gIniFile);
			//mDeviceID = str_temp.ToString();
			// 생성자 인수는 파일 이름
			// Get a collection (or create, if doesn't exist)
			GlobalHelpers.mDB = mLDB.GetCollection<PointInfo>("InputInfo");
			//GlobalHelpers.mDB.EnsureIndex(x => x. )

			mAppPath = Path.GetDirectoryName(Application.ExecutablePath);

			//run the program again and close this one
			Console.WriteLine(System.Environment.GetCommandLineArgs()[0]);

			// 있는지 확인....
			Debug.WriteLine(Assembly.GetEntryAssembly().Location);
			Debug.WriteLine(Path.GetFileName(Assembly.GetEntryAssembly().Location));
			Debug.WriteLine("ProductName :" + Application.ProductName);

			//System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(System.Windows.Forms.Application.StartupPath + @"\Data");
			Firewall.Add(Application.ProductName, Application.ExecutablePath, Firewall.Direction.INBOUND, Firewall.Action.ALLOW);
			Firewall.Add(Application.ProductName, Application.ExecutablePath, Firewall.Direction.OUTBOUND, Firewall.Action.ALLOW);
			
			return	ret;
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

		[DllImport("kernel32")]
		private static extern int GetPrivateProfileSectionNames(byte[] lpszReturnBuffer, int nSize, string lpFileName);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);

		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal,
														int size, string filePath);
		[DllImport("kernel32")]
		public static extern uint GetPrivateProfileInt(string lpAppName, string lpKeyName, int nDefault, string lpFileName);
	}

	public static class Const {
		public const string mVersion = @"1.0.0.1";
		public const string mAppName = @"WinAto";                  // 로그파일 이름에 쓰이므로 한글 안된다....
		public const string mCompany = @"I-Tips";
		public const string mAppDesc = @"단말";

		/* DB접속이 느리다...
		public const string mDomain			= @"anyo2o.awooltech.com";

		public const string mDBName			= @"ato";
		public const string mDBUser			= @"root";
		public const string mDBPass			= @"sena5289";
		*/
		public const string mDomain = @"ato.awooltech.com";

		public const int	gMgrPort = 9901;
		public const string gSchema = "ato";

		public const string gIniFile = @"..\\cfg\\LuckKiosk.ini";
	}

	/*
	[ServiceContract]
	public interface IWCFLuck {
		[OperationContract]
		string Invoke(string msg);
	}

	public class LuckWCFSevice : IWCFLuck {
		[MethodImpl(MethodImplOptions.Synchronized)]
		public	string	Invoke(string msg) {
			//var callback = OperationContext.Current.GetCallbackChannel<IServiceCallback>();
			JObject json	= JObject.Parse(msg);

			Debug.WriteLine(msg);
			LuckToken token = new LuckToken();
			token.Parse(json);

			LuckToken res = new LuckToken();
			res.to		= token.from;
			res.from	= token.to;

			switch(token.kind) {
				case "CMD":
					res.kind = token.kind;
					break;
				case "STA":
					res.kind = token.kind;
					break;
				default:
					break;
			}

			return res.ToString();
		}
	}
	*/
}
