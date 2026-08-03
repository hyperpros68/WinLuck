using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DispLuck.Info {
	public	class	SetInfo {
		// System
		public	string	shopName	{ get; set; }

		public	string	comPort		{ get; set; }

		public	string	wcfHost		{ get; set; }
		public	string	wcfUrl		{ get; set; }

		public	string	pcNum		{ get; set; }

		public	bool	useNet		{ get; set; }
		public	string	curPw		{ get; set; }
		public	string	newPw		{ get; set; }

		public	string	procs		{ get; set; }

		public	int		aliveTime	{ get; set; }

		// TimeSet
		public int		timeRest		{ get; set; }
		public  int		time1000		{ get; set; }
		public	int		timeCou1		{ get; set; }
		public	int		timeCou2		{ get; set; }
		public	int		timeService		{ get; set; }
		public	bool	alarmIsValid	{ get; set; }
		public	int		alarmRestMin	{ get; set; }
		public	int		alarmTermMin	{ get; set; }

		// InputBank
		public	int		inputTot		{ get; set; }
		public	int		inputCou1		{ get; set; }
		public	int		inputCou2		{ get; set; }

		// Function
		public	bool	outIsScreen		{ get; set; }
		public	string	outScreenPath	{ get; set; }
		public	bool	outIsLockKey	{ get; set; }
		public	bool	outIsKillProc	{ get; set; }
		public	bool	outIsOffPc		{ get; set; }

		public	bool	outIsSig1		{ get; set; }
		public	bool	outIsLoop1		{ get; set; }
		public	string	outTranKey1		{ get; set; }
		public	int		outTranTimes1	{ get; set; }
		public	string	outTranSpc1		{ get; set; }
		public	bool	outIsSig2		{ get; set; }
		public	bool	outIsLoop2		{ get; set; }
		public	string	outTranKey2		{ get; set; }
		public	int		outTranTimes2	{ get; set; }
		public	string	outTranSpc2		{ get; set; }

		// Display
		public	int		dispTop			{ get; set; }
		public	int		dispLeft		{ get; set; }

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


		public	void	Load(string ini_file) {

			shopName	= GetStringFromIni("System", "shopName", ini_file);

			comPort		= GetStringFromIni("System", "comPort", ini_file);
			// "http://localhost:8733/AtoService"
			wcfUrl		= GetStringFromIni("System", "wcfUrl", ini_file);
			try {
				var uri = new Uri(wcfUrl);
				wcfHost = uri.Host;
			} catch { }

			pcNum		= GetStringFromIni("System", "pcNum", ini_file);

			useNet		= GetBoolFromIni("System", "useNet", ini_file);
			curPw		= GetStringFromIni("System", "curPw", ini_file);
			newPw		= GetStringFromIni("System", "newPw", ini_file);

			procs		= GetStringFromIni("System", "procs", ini_file);

			aliveTime = GetPrivateProfileInt("System", "aliveTime", 10000, ini_file);

			timeRest	= GetPrivateProfileInt("TimeSet", "timeRest", 0, ini_file);

			timeRest	= GetPrivateProfileInt("TimeSet", "timeRest", 0, ini_file);
			time1000	= GetPrivateProfileInt("TimeSet", "time1000", 0, ini_file);
			timeCou1	= GetPrivateProfileInt("TimeSet", "timeCou1", 0, ini_file);
			timeCou2	= GetPrivateProfileInt("TimeSet", "timeCou2", 0, ini_file);
			timeService = GetPrivateProfileInt("TimeSet", "timeService", 0, ini_file);

			alarmIsValid = GetBoolFromIni("TimeSet", "alarmIsValid", ini_file);
			alarmRestMin = GetPrivateProfileInt("TimeSet", "alarmRestMin", 0, ini_file);
			alarmTermMin = GetPrivateProfileInt("TimeSet", "alarmTermMin", 0, ini_file);

			inputTot	= GetPrivateProfileInt("InputBank", "inputTot", 0, ini_file);
			inputCou1	= GetPrivateProfileInt("InputBank", "inputCou1", 0, ini_file);
			inputCou2	= GetPrivateProfileInt("InputBank", "inputCou2", 0, ini_file);

			outIsScreen		= GetBoolFromIni("Function", "outIsScreen", ini_file);
			outScreenPath	= GetStringFromIni("Function", "outScreenPath", ini_file);
			outIsLockKey	= GetBoolFromIni("Function", "outIsLockKey", ini_file);
			outIsKillProc	= GetBoolFromIni("Function", "outIsKillProc", ini_file);
			outIsOffPc		= GetBoolFromIni("Function", "outIsOffPc", ini_file);
			outIsSig1		= GetBoolFromIni("Function", "outIsSig1", ini_file);
			outIsLoop1		= GetBoolFromIni("Function", "outIsLoop1", ini_file);
			outTranKey1		= GetStringFromIni("Function", "outTranKey1", ini_file);
			outTranTimes1	= GetPrivateProfileInt("Function", "outTranTimes1", 0, ini_file);
			outTranSpc1		= GetStringFromIni("Function", "outTranSpc1", ini_file);

			outIsSig2		= GetBoolFromIni("Function", "outIsSig2", ini_file);
			outIsLoop2		= GetBoolFromIni("Function", "outIsLoop2", ini_file);
			outTranKey2		= GetStringFromIni("Function", "outTranKey2", ini_file);
			outTranTimes2	= GetPrivateProfileInt("Function", "outTranTimes2", 0, ini_file);
			outTranSpc2		= GetStringFromIni("Function", "outTranSpc2", ini_file);

			dispTop			= GetPrivateProfileInt("Display", "dispTop", 0, ini_file);
			dispLeft		= GetPrivateProfileInt("Display", "dispLeft", 0, ini_file);

			noteIs1000		= GetBoolFromIni("BankNote", "noteIs1000", ini_file);
			noteIs5000		= GetBoolFromIni("BankNote", "noteIs5000", ini_file);
			noteIs10000		= GetBoolFromIni("BankNote", "noteIs10000", ini_file);
			noteIs50000		= GetBoolFromIni("BankNote", "noteIs50000", ini_file);

			couUse1			= GetBoolFromIni("Coupone", "couUse1", ini_file);
			couOut1			= GetBoolFromIni("Coupone", "couOut1", ini_file);
			couUse2			= GetBoolFromIni("Coupone", "couUse2", ini_file);
			couOut2			= GetBoolFromIni("Coupone", "couOut2", ini_file);
		}

		public void	Save(string ini_file) {
			WritePrivateProfileString("System", "pcNum", pcNum, ini_file);
			WriteBoolToIni("System", "useNet", useNet, ini_file);
			WritePrivateProfileString("System", "curPw", curPw, ini_file);
			WritePrivateProfileString("System", "newPw", newPw, ini_file);

			WriteIntToIni("TimeSet", "timeRest", timeRest, ini_file);
			WriteIntToIni("TimeSet", "time1000", time1000, ini_file);
			WriteIntToIni("TimeSet", "timeCou1", timeCou1, ini_file);
			WriteIntToIni("TimeSet", "timeCou2", timeCou2, ini_file);
			WriteIntToIni("TimeSet", "timeService", timeService, ini_file);

			WriteBoolToIni("TimeSet", "alarmIsValid", alarmIsValid, ini_file);
			WriteIntToIni("TimeSet", "alarmRestMin", alarmRestMin, ini_file);
			WriteIntToIni("TimeSet", "alarmTermMin", alarmTermMin, ini_file);

			WriteIntToIni("InputBank", "inputTot", inputTot, ini_file);
			WriteIntToIni("InputBank", "inputCou1", inputCou1, ini_file);
			WriteIntToIni("InputBank", "inputCou2", inputCou2, ini_file);

			WriteBoolToIni("Function", "outIsScreen", outIsScreen, ini_file);
			WritePrivateProfileString("Function", "outScreenPath", outScreenPath, ini_file);
			WriteBoolToIni("Function", "outIsLockKey", outIsLockKey, ini_file);
			WriteBoolToIni("Function", "outIsKillProc", outIsKillProc, ini_file);
			WriteBoolToIni("Function", "outIsOffPc", outIsOffPc, ini_file);
			WriteBoolToIni("Function", "outIsSig1", outIsSig1, ini_file);
			WriteBoolToIni("Function", "outIsLoop1", outIsLoop1, ini_file);
			WritePrivateProfileString("Function", "outTranKey1", outTranKey1, ini_file);
			WriteIntToIni("Function", "outTranTimes1", outTranTimes1, ini_file);
			WritePrivateProfileString("Function", "outTranSpc1", outTranSpc1, ini_file);

			WriteBoolToIni("Function", "outIsSig2", outIsSig2, ini_file);
			WriteBoolToIni("Function", "outIsLoop2", outIsLoop2, ini_file);
			WritePrivateProfileString("Function", "outTranKey2", outTranKey2, ini_file);
			WriteIntToIni("Function", "outTranTimes2", outTranTimes2, ini_file);
			WritePrivateProfileString("Function", "outTranSpc2", outTranSpc2, ini_file);

			WriteIntToIni("Display", "dispTop", dispTop, ini_file);
			WriteIntToIni("Display", "dispLeft", dispLeft, ini_file);

			WriteBoolToIni("BankNote", "noteIs1000", noteIs1000, ini_file);
			WriteBoolToIni("BankNote", "noteIs5000", noteIs5000, ini_file);
			WriteBoolToIni("BankNote", "noteIs10000", noteIs10000, ini_file);
			WriteBoolToIni("BankNote", "noteIs50000", noteIs50000, ini_file);

			WriteBoolToIni("Coupone", "couUse1", couUse1, ini_file);
			WriteBoolToIni("Coupone", "couOut1", couOut1, ini_file);
			WriteBoolToIni("Coupone", "couUse2", couUse2, ini_file);
			WriteBoolToIni("Coupone", "couOut2", couOut2, ini_file);
		}

		public	void	SaveLocation(string ini_file) {
			WriteIntToIni("Display", "dispTop", dispTop, ini_file);
			WriteIntToIni("Display", "dispLeft", dispLeft, ini_file);
		}

		public	void	WriteIntToIni(string group, string key, int val, string ini_file) {
			WritePrivateProfileString(group, key, val.ToString(), ini_file);
		}

		public	void	WriteBoolToIni(string group, string key, bool val, string ini_file) {
			if (val) {
				WritePrivateProfileString(group, key, "T",ini_file);
				return;
			}
			WritePrivateProfileString(group, key, "F", ini_file);
		}

		public	bool GetBoolFromIni(string group, string key, string ini_file) {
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
