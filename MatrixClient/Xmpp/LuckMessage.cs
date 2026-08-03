using DotNetty.Common.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace MatrixClient
{
	public	class	LuckMessage
	{
		public	string	to;
		public	string	from;

		public	string	kind;   // PRE, MSG, CMD, RES
		public	string	key;
		public	string	val;
		public	string	ext;

		public	static	Dictionary<string, byte> key_map = new Dictionary<string, byte>();

		public	LuckMessage() {
		}

		public LuckMessage(string from, string to)
		{
			this.from	= from;
			this.to		= to;
		}

		// "AltF4","Reset","PCOff"
		public static	void	Init() {
			key_map.Add("{F15}", 0x7E);
			key_map.Add("{F16}", 0x7F);
			key_map.Add("{ESC}", 0x1B);

			key_map.Add("{AltF4}", 0xC1);
			// Process.Start("shutdown.exe", "–r –f"); // xx 초 후 종료
			key_map.Add("{Reset}", 0xC2);
			// Process.Start("shutdown.exe", "-s -t 00"); // xx 초 후 종료
			key_map.Add("{PCOff}", 0xC3);
		}

		public	static	LuckMessage		DisConnectMsg(string from, string to) {
			LuckMessage message = new LuckMessage();
			message.from	= from;
			message.to		= to;
			message.kind	= "DIS";
			return message;
		}
		public	static	LuckMessage		ConnectMsg(string from, string to) {
			LuckMessage message = new LuckMessage();
			message.from	= from;
			message.to		= to;
			message.kind	= "RES";
			return message;
		}

		public	static	LuckMessage		AliveMsg(string from, string to) {
			LuckMessage message = new LuckMessage();
			message.from = from;
			message.to = to;
			message.kind = "RES";
			return message;
		}

		public static LuckMessage parse(string msg)
		{
			LuckMessage message = new LuckMessage();

			try {
				JObject item = JObject.Parse(msg);
				message.to		= item["to"].ToString();
				message.from	= item["from"].ToString();
				message.kind	= item["kind"].ToString();
				message.key		= item["key"].ToString();
				message.val		= item["val"].ToString();
				message.ext		= item["ext"].ToString();
			} catch (Exception e) { 
				Debug.WriteLine(e.Message);
			}
			return message;
		}

		public string JsonString() {
			JObject obj = new JObject();
			try {
				obj["to"] = to;
				obj["from"] = from;
				obj["kind"] = kind;
				obj["key"] = key;
				obj["val"] = val;
				obj["ext"] = ext;
			} catch { }
			return obj.ToString();
		}

		public void	SetErrCode(JObject obj, string code, string msg) {
			try {
				obj["key"] = "CODE";
				obj["val"] = val;
				obj["msg"] = msg;
			} catch (Exception e) {
				Debug.WriteLine(e.Message);
			}
		}

		public	int		ProcMsg(string user, ref string body)
		{
			JObject obj		= new JObject();
			try {
				obj["to"]	= from;
				obj["from"] = user;
				switch (kind) {
					case "PRE":
						obj["kind"] = "RES";
						obj["key"]	= "0000";
						obj["val"]	= "OK";
						body = obj.ToString();
						return	0;
					case "CMD":
						obj["kind"] = kind;
						obj["key"]	= "0000";
						obj["val"]	= $"{key}|{val}";
						obj["ext"]	= ext;
						body = obj.ToString();

						PushCtx(val, key);
						return 0;
					case "POS":
						obj["kind"] = kind;
						obj["key"] = "0000";
						obj["val"] = $"{key}|{val}";
						obj["ext"] = ext;
						body = obj.ToString();

						//PushCtx(val, key);
						return 0;
				}
			} catch (Exception e) {
				Debug.WriteLine(e.Message);
				return	-2;
			}

			return -1;
		}

		public	bool	PushCtx(string ctx, string times) 
		{
			if (string.IsNullOrEmpty(ctx))	return	false;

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
			if (ctx.Length > pos) {
				//string last = ctx.Substring(pos, ctx.Length - pos);
				keys.Add(CnvKeys(ctx.Substring(pos, ctx.Length - pos)));
			}

			byte[] bytes = new byte[keys.Sum(a => a.Length)];
			int offset = 0;
			foreach (var key in keys) {
				Buffer.BlockCopy(key, 0, bytes, offset, key.Length);
				offset += key.Length;
			}

			Int32.TryParse(times, out int cnt);
			for(int idx = 0; idx < cnt; idx++) {
				Debug.WriteLine("SendKeys");
				SendKeys(bytes);
			}

			return	true;
		}

		public byte[] CnvKeys(string keys) {
			Console.WriteLine($"key => [{keys}]");
			if (string.IsNullOrEmpty(keys)) return null;

			if (key_map.ContainsKey(keys)) {
				byte[] res = new byte[1];
				res[0] = key_map[keys];
				return res;
			}
			return Encoding.UTF8.GetBytes(keys);
		}

		//static Queue m_qKey = new Queue();

		public int SendKeys(byte[] keys) {

			//uint KEY_DOWN = 0x00;
			//uint KEY_UP = 0x02;
			foreach (byte key in keys) {
				Debug.WriteLine($"key -> {key}");

				//PressKey((char)key, 10);
				PressKey((char)key, 35);
				//keybd_event(key, 0x00, KEY_DOWN, IntPtr.Zero);
				//Thread.Sleep(10);
				//keybd_event(key, 0x00, KEY_UP, IntPtr.Zero);
			}
			return 0;
		}

		/// <summary>문자를 키보드 입력으로 처리한다.</summary>
		/// <param name="chChar">문자값</param>
		/// <param name="nDelay">키 입력시 Delay</param>
		/// <note>SendInput(): http://msdn.microsoft.com/ko-kr/library/windows/desktop/ms646310(v=vs.85).aspx </note>
		[MethodImpl(MethodImplOptions.Synchronized)]
		public	static void PressKey(Char chChar, int nDelay) {
			try {
				String[] astrSplit = SplitHangle(chChar, true);

				if (astrSplit != null) {
					bool bHangle = astrSplit.Length == 3;

					// 한글 설정
					if (bHangle) {
						int nHangleKey = (int)Keys.HangulMode; // (int)Keys.HangulMode;  // (int)Keys.ProcessKey
						keybd_event((byte)nHangleKey, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
						Thread.Sleep(nDelay);

						keybd_event((byte)nHangleKey, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
						Thread.Sleep(nDelay);
					}

					foreach (String strSplit in astrSplit) {
						if (strSplit != String.Empty) {
							foreach (Char chSplit in strSplit) {


								bool bUpper = ('A' <= chSplit) & (chSplit <= 'Z');
								bool bLower = ('a' <= chSplit) & (chSplit <= 'z');
								int nValue;
								bool bShift;

								if (bUpper | bLower) {
									if (bHangle) {
										bShift = false;
									} else {
										bool bCapsLock = Control.IsKeyLocked(Keys.CapsLock);    // true인 경우 대문자 입력 상태
										bShift = bCapsLock != bUpper;
									}

									if (bUpper) {
										nValue = (int)chSplit;
										Debug.WriteLine($"nValue 1 -> {nValue}");
									} else {
										nValue = (int)(chSplit.ToString().ToUpper()[0]);
										Debug.WriteLine($"nValue 2 -> `{nValue}");
									}
								} else {
									switch (chSplit) {
										//case '~': bShift = true; nValue = (int)Keys.Oemtilde; break;
										case '_': bShift = true; nValue = (int)Keys.OemMinus; break;
										case '+': bShift = true; nValue = (int)Keys.Oemplus; break;
										case '{': bShift = true; nValue = (int)Keys.OemOpenBrackets; break;
										case '}': bShift = true; nValue = (int)Keys.OemCloseBrackets; break;
										case '|': bShift = true; nValue = (int)Keys.OemPipe; break;
										case ':': bShift = true; nValue = (int)Keys.OemSemicolon; break;
										case '"': bShift = true; nValue = (int)Keys.OemQuotes; break;
										case '<': bShift = true; nValue = (int)Keys.Oemcomma; break;
										case '>': bShift = true; nValue = (int)Keys.OemPeriod; break;
										case '?': bShift = true; nValue = (int)Keys.OemQuestion; break;

										case '!': bShift = true; nValue = (int)Keys.D1; break;
										case '@': bShift = true; nValue = (int)Keys.D2; break;
										case '#': bShift = true; nValue = (int)Keys.D3; break;
										case '$': bShift = true; nValue = (int)Keys.D4; break;
										case '%': bShift = true; nValue = (int)Keys.D5; break;
										case '^': bShift = true; nValue = (int)Keys.D6; break;
										case '&': bShift = true; nValue = (int)Keys.D7; break;
										case '*': bShift = true; nValue = (int)Keys.D8; break;
										case '(': bShift = true; nValue = (int)Keys.D9; break;
										case ')': bShift = true; nValue = (int)Keys.D0; break;

										case '`': bShift = false; nValue = (int)Keys.Oemtilde; break;
										case '-': bShift = false; nValue = (int)Keys.OemMinus; break;
										case '=': bShift = false; nValue = (int)Keys.Oemplus; break;
										case '[': bShift = false; nValue = (int)Keys.OemOpenBrackets; break;
										case ']': bShift = false; nValue = (int)Keys.OemCloseBrackets; break;
										case '\\': bShift = false; nValue = (int)Keys.OemPipe; break;
										case ';': bShift = false; nValue = (int)Keys.OemSemicolon; break;
										case '\'': bShift = false; nValue = (int)Keys.OemQuotes; break;
										case ',': bShift = false; nValue = (int)Keys.Oemcomma; break;
										case '.': bShift = false; nValue = (int)Keys.OemPeriod; break;
										case '/': bShift = false; nValue = (int)Keys.OemQuestion; break;

										case '1': bShift = false; nValue = (int)Keys.D1; break;
										case '2': bShift = false; nValue = (int)Keys.D2; break;
										case '3': bShift = false; nValue = (int)Keys.D3; break;
										case '4': bShift = false; nValue = (int)Keys.D4; break;
										case '5': bShift = false; nValue = (int)Keys.D5; break;
										case '6': bShift = false; nValue = (int)Keys.D6; break;
										case '7': bShift = false; nValue = (int)Keys.D7; break;
										case '8': bShift = false; nValue = (int)Keys.D8; break;
										case '9': bShift = false; nValue = (int)Keys.D9; break;
										case '0': bShift = false; nValue = (int)Keys.D0; break;

										case ' ': bShift = false; nValue = (int)Keys.Space; break;
										case '\x1b': bShift = false; nValue = (int)Keys.Escape; break;
										case '\b': bShift = false; nValue = (int)Keys.Back; break;
										case '\t': bShift = false; nValue = (int)Keys.Tab; break;
										case '\a': bShift = false; nValue = (int)Keys.LineFeed; break;
										case '\r': bShift = false; nValue = (int)Keys.Enter; break;
										//case '\xf5': bShift = false; nValue = (int)Keys.Enter; break;
										case '\x7e': bShift = false; nValue = (int)Keys.F15; break;
										case '\x7f': bShift = false; nValue = (int)Keys.F16; break;
										//case '\xc1': bShift = false; nValue = (int)Keys.F16; break;
										//case '\xc2': bShift = false; nValue = (int)Keys.F16; break;
										default:
											bShift = false; nValue = 0; break;
									}

									// Process.Start("shutdown.exe", "–r –f"); // xx 초 후 종료
									// key_map.Add("{Reset}", 0xC1);
									// Process.Start("shutdown.exe", "-s -t 00"); // xx 초 후 종료
									// key_map.Add("{PCOff}", 0xC2);

									byte charByte = Convert.ToByte(chSplit);
									switch(charByte) {
										case 0xC1:
											Debug.WriteLine($"nValue 3 -> Alt F4");
											keybd_event((int)Keys.Menu, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.F4, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.F4, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
											Thread.Sleep(nDelay);
											keybd_event((int)Keys.Menu, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);

											//Process.Start("shutdown.exe", "–r –f");
											break;
										case 0xC2:
											Debug.WriteLine($"nValue 3 -> reboot");
											Process.Start("shutdown.exe", "-r -t 1");
											break;
										case 0xC3:
											Debug.WriteLine($"nValue 3 -> shutdown");
											Process.Start("shutdown.exe", "-s -f -t 00");
											break;
									}

									Debug.WriteLine($"nValue 3 -> {chSplit}, `{nValue}");
								}

								if (nValue != 0) {
									// Caps Lock의 상태에 따른 대/소문자 처리
									//if (bShift) {
									//	keybd_event((int)Keys.LShiftKey, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
									//	Thread.Sleep(nDelay);
									//}

									// Key 눌림 처리함.
									//int nValue = Convert.ToInt32(chValue);
									//int nValue = (int)Keys.Oemtilde;
									Debug.WriteLine($"nValue 4 {nValue}");
									keybd_event((byte)nValue, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
									Thread.Sleep(nDelay);
									keybd_event((byte)nValue, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
									Thread.Sleep(nDelay);

									// Caps Lock 상태를 회복함.
									//if (bShift) {
									//	keybd_event((int)Keys.LShiftKey, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
									//	Thread.Sleep(nDelay);
									//}
								}
							}
						}
					}

					// 한글 해제
					if (bHangle) {
						keybd_event((byte)Keys.HangulMode, 0x00, KEYEVENTF_KEYDOWN, IntPtr.Zero);
						Thread.Sleep(nDelay);

						keybd_event((byte)Keys.HangulMode, 0x00, KEYEVENTF_KEYUP, IntPtr.Zero);
						Thread.Sleep(nDelay);
					}
				}
			} catch (Exception ex) {
				ex.ToString();
			}
		}

		private const	int nUnicodeHangleStart = 0xAC00;
		private const	int nUnicodeHangleEnd = 0xD79F;
		private static	String[] m_astrChoHangle = new String[] { "ㄱ", "ㄲ", "ㄴ", "ㄷ", "ㄸ", "ㄹ", "ㅁ", "ㅂ", "ㅃ", "ㅅ", "ㅆ", "ㅇ", "ㅈ", "ㅉ", "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㅎ" };
		private static	String[] m_astrChoEnglish = new String[] { "r", "R", "s", "e", "E", "f", "a", "q", "Q", "t", "T", "d", "w", "W", "c", "z", "x", "v", "g" };
		private static	int m_nNumOfCho = m_astrChoHangle.Length;
		private static	String[] m_astrJungHangle = new String[] { "ㅏ", "ㅐ", "ㅑ", "ㅒ", "ㅓ", "ㅔ", "ㅕ", "ㅖ", "ㅗ", "ㅘ", "ㅙ", "ㅚ", "ㅛ", "ㅜ", "ㅝ", "ㅞ", "ㅟ", "ㅠ", "ㅡ", "ㅢ", "ㅣ" };
		private static	String[] m_astrJungEnglish = new String[] { "k", "o", "i", "O", "j", "p", "u", "P", "h", "hk", "ho", "hl", "y", "n", "nj", "np", "nl", "b", "m", "ml", "l" };
		private static	int m_nNumOfJung = m_astrJungHangle.Length;
		private static	String[] m_astrJongHangle = new String[] { "", "ㄱ", "ㄲ", "ㄳ", "ㄴ", "ㄵ", "ㄶ", "ㄷ", "ㄹ", "ㄺ", "ㄻ", "ㄼ", "ㄽ", "ㄾ", "ㄿ", "ㅀ", "ㅁ", "ㅂ", "ㅄ", "ㅅ", "ㅆ", "ㅇ", "ㅈ", "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㅎ" };
		private static	String[] m_astrJongEnglish = new String[] { "", "r", "R", "rt", "s", "sw", "sg", "e", "f", "fr", "fa", "fq", "ft", "fx", "fv", "fg", "a", "q", "qt", "t", "T", "d", "w", "c", "z", "x", "v", "g" };
		private static	int		m_nNumOfJong = m_astrJongHangle.Length;

		/// <summary>입력 문자가 한글인 경우 자모 분리된 문자을 응답하며, 그렇지 않은 경우 입력 문자를 응답한다,</summary>
		/// <param name="ch">변환할 문자</param>
		/// <param name="bToEnglish">true인 경우 한글 자모를 영문 키 값으로 변환하며, 그렇지 않은 경우 한글 자모를 응답한다.</param>
		/// <returns>ch가 한글인 경우 한글 풀어 쓰기 문자열을 응답하며, 그렇지 않은 경우 ch를 응답한다.</returns>
		public static String[] SplitHangle(Char ch, bool bToEnglish) {
			try {
				if ((nUnicodeHangleStart <= ch) & (ch <= nUnicodeHangleEnd)) {
					int nHangleValue = ch - nUnicodeHangleStart;
					int nJong = nHangleValue % m_nNumOfJong; nHangleValue /= m_nNumOfJong;
					int nJung = nHangleValue % m_nNumOfJung; nHangleValue /= m_nNumOfJung;
					int nCho = nHangleValue % m_nNumOfCho;
					String[] astrCho, astrJung, astrJong;

					if (bToEnglish) {
						astrCho = m_astrChoEnglish;
						astrJung = m_astrJungEnglish;
						astrJong = m_astrJongEnglish;
					} else {
						astrCho = m_astrChoHangle;
						astrJung = m_astrJungHangle;
						astrJong = m_astrJongHangle;
					}

					String[] astrHangle = new String[3];
					astrHangle[0] = astrCho[nCho];
					astrHangle[1] = astrJung[nJung];
					astrHangle[2] = astrJong[nJong];

					return astrHangle;
				}
			} catch (Exception ex) {
				ex.ToString();
			}

			return new String[1] { ch.ToString() };
		}

		public	const	int		KEYEVENTF_KEYDOWN		= 0x00;
		public	const	int		KEYEVENTF_EXTENDEDKEY	= 0x01;
		public	const	int		KEYEVENTF_KEYUP			= 0x02;

		[DllImport("user32.dll")]
		public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr dwExtraInfo);
	}
}
