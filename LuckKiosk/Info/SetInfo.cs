using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LuckKiosk.Info {
	public	class	SetInfo {
		// System
		public	string	shopName	{ get; set; }
		public	int		childNum	{ get; set; }

		public	string	comPort		{ get; set; }

		public	string	wcfHost		{ get; set; }
		public	string	wcfUrl		{ get; set; }

		public	string	curPw		{ get; set; }
		public	string	newPw		{ get; set; }

		public	int		aliveTime	{ get; set; }

		// BankNote
		public	bool	noteIs1000		{ get; set; }
		public	bool	noteIs5000		{ get; set; }
		public	bool	noteIs10000		{ get; set; }
		public	bool	noteIs50000		{ get; set; }

		// Coupone
		public	bool	couUse1			{ get; set; }
		public	bool	couOut1			{ get; set; }
		public	bool	couUse2			{ get; set; }
		public	bool	couOut2			{ get; set; }


		public	int		Load(string ini_file) {

			shopName	= GetStringFromIni("System", "shopName", ini_file);
			childNum	= GetPrivateProfileInt("System", "childNum", 0, ini_file);
			if (childNum > 500 || childNum < 2) {
				return	-3;
			}

			comPort		= GetStringFromIni("System", "comPort", ini_file);

			curPw		= GetStringFromIni("System", "curPw", ini_file);
			newPw		= GetStringFromIni("System", "newPw", ini_file);

			wcfUrl		= GetStringFromIni("System", "wcfUrl", ini_file);
			wcfHost		= GetStringFromIni("System", "wcfHost", ini_file);

			aliveTime	= GetPrivateProfileInt("System", "aliveTime", 10000, ini_file);
			/*
			string url = "http://www.contoso.com:8080/letters/readme.html";

			Regex r = new Regex(@"^(?<proto>\w+)://[^/]+?(?<port>:\d+)?/",
								RegexOptions.None, TimeSpan.FromMilliseconds(150));
			Match m = r.Match(url);
			if (m.Success)
				Debug.WriteLine(m.Result("${proto}${port}"));

			string[] temp = wcfUrl.Split('\\');
			wcfHost	= GetUrl(wcfUrl);
			if (temp.Length > 1) {
				wcfHost = wcfUrl.Split('\\')[1];
			}
			*/

			noteIs1000 = GetBoolFromIni("BankNote", "noteIs1000", ini_file);
			noteIs5000		= GetBoolFromIni("BankNote", "noteIs5000", ini_file);
			noteIs10000		= GetBoolFromIni("BankNote", "noteIs10000", ini_file);
			noteIs50000		= GetBoolFromIni("BankNote", "noteIs50000", ini_file);

			couUse1			= GetBoolFromIni("Coupone", "couUse1", ini_file);
			couOut1			= GetBoolFromIni("Coupone", "couOut1", ini_file);
			couUse2			= GetBoolFromIni("Coupone", "couUse2", ini_file);
			couOut2			= GetBoolFromIni("Coupone", "couOut2", ini_file);

			return	1;
		}

		private string GetUrl(String inputString) {
			Regex r;
			Match m;
			//프로토콜부분 - 있을수도 없을수도
			string ptProtocol = "(?:(ftp|https?|mailto|telnet):\\/\\/)?";
			//domain의 기본 골격은 daum.net
			string domain = @"[a-zA-Z]\w+\.[a-zA-Z]\w+(\.\w+)?(\.\w+)?";
			//도메인 뒤에 추가로 붙는 서브url 및 파라미터들
			//이부분이 아직은 미흡하여 오류가 가끔 일어난다.
			string adds = "([:?=&/%.-]+\\w+)*";
			string result = "";

			r = new Regex(ptProtocol + domain + adds, RegexOptions.IgnoreCase | RegexOptions.Compiled);
			m = r.Match(inputString);
			int matchCount = 0; //Match의 내부를 들여다볼 때 쓰이는 변수
			while (m.Success) {
				result += "m.Value=[" + m.Value + "]" + Environment.NewLine;
				m = m.NextMatch();
			}
			return result;
		}

		public void	Save(string ini_file) {
			WritePrivateProfileString("System", "curPw", curPw, ini_file);
			WritePrivateProfileString("System", "newPw", newPw, ini_file);

			WriteBoolToIni("BankNote", "noteIs1000", noteIs1000, ini_file);
			WriteBoolToIni("BankNote", "noteIs5000", noteIs5000, ini_file);
			WriteBoolToIni("BankNote", "noteIs10000", noteIs10000, ini_file);
			WriteBoolToIni("BankNote", "noteIs50000", noteIs50000, ini_file);

			WriteBoolToIni("Coupone", "couUse1", couUse1, ini_file);
			WriteBoolToIni("Coupone", "couOut1", couOut1, ini_file);
			WriteBoolToIni("Coupone", "couUse2", couUse2, ini_file);
			WriteBoolToIni("Coupone", "couOut2", couOut2, ini_file);
		}

		public void WriteIntToIni(string group, string key, int val, string ini_file) {
			WritePrivateProfileString(group, key, val.ToString(), ini_file);
		}

		public void	WriteBoolToIni(string group, string key, bool val, string ini_file) {
			if (val) {
				WritePrivateProfileString(group, key, "T",ini_file);
				return;
			}
			WritePrivateProfileString(group, key, "F", ini_file);
		}

		public bool GetBoolFromIni(string group, string key, string ini_file) {
			StringBuilder str_temp = new StringBuilder();
			GetPrivateProfileString(group, key, "", str_temp, 1000, ini_file);
			string value = str_temp.ToString();
			if ("t".Equals(value.ToLower()) || "true".Equals(value.ToLower()) ||
				"y".Equals(value.ToLower()) || "yes".Equals(value.ToLower())) {
				return true;
			}
			return false;
		}

		public string GetStringFromIni(string group, string key, string ini_file) {
			StringBuilder str_temp = new StringBuilder();
			GetPrivateProfileString(group, key, "", str_temp, 1000, ini_file);
			return str_temp.ToString();
		}

		[DllImport("kernel32")]
		private static extern int GetPrivateProfileSectionNames(byte[] lpszReturnBuffer, int nSize, string lpFileName);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);

		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal,
														int size, string filePath);
		[DllImport("kernel32")]
		public static extern int GetPrivateProfileInt(string lpAppName, string lpKeyName, int nDefault, string lpFileName);
	}
}
