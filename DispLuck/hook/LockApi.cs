using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DispLuck {
	public	class LockApi {
		delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll")]
		static extern IntPtr SetWindowsHookEx(IntPtr idHook, LowLevelKeyboardProc callback, IntPtr hInstance, uint threadId);

		[DllImport("user32.dll")]
		static extern bool UnhookWindowsHookEx(IntPtr hInstance);

		[DllImport("user32.dll")]
		static extern IntPtr CallNextHookEx(IntPtr idHook, int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("kernel32.dll")]
		static extern IntPtr LoadLibrary(string lpFileName);

		static IntPtr WH_KEYBOARD_LL = (IntPtr)13;
		static IntPtr WM_KEYDOWN	= (IntPtr)0x100;
		static IntPtr WM_KEYUP		= (IntPtr)0x101;
		static IntPtr WM_SYSKEYDOWN = (IntPtr)0x104;
		static IntPtr WM_SYSKEYUP	= (IntPtr)0x105;

		static IntPtr hookProc(int nCode, IntPtr wParam, IntPtr lParam) {
			if ((nCode >= 0 && wParam == WM_KEYDOWN) || (nCode >= 0 && wParam == WM_SYSKEYDOWN)) {
				int vkCode = Marshal.ReadInt32(lParam);

				foreach (Keys key in LockedKeys) {
					if (vkCode == key.GetHashCode()) {
						return (IntPtr)1;
					}
				}
			} else if (nCode >= 0 && wParam == WM_SYSKEYDOWN) {
				int vkCode = Marshal.ReadInt32(lParam);

				int alt = 164;
				foreach (Keys key in LockedKeys)
					if (key == Keys.Alt) {
						if (vkCode == alt) {
							return (IntPtr)1;
						}
					}
			}

			return CallNextHookEx(hhook, nCode, wParam, lParam);
		}

		static List<Keys> LockedKeys	= new List<Keys>();
		static List<Keys> _keyShift		= new List<Keys>() { Keys.Shift, Keys.ShiftKey, Keys.LShiftKey, Keys.RShiftKey };
		static List<Keys> _keyCtrl		= new List<Keys>() { Keys.Control, Keys.ControlKey, Keys.LControlKey, Keys.RControlKey };
		static List<Keys> _keyAlt		= new List<Keys>() { Keys.Alt, Keys.Menu, Keys.LMenu, Keys.RMenu };

		/*
public static void Save(string path)
{
StreamWriter sw = new StreamWriter(path, false, System.Text.Encoding.Default);
bool shift = false, ctrl = false, alt = false;
foreach (Keys k in LockedKeys)
{
if (_keyCtrl.Contains(k))
{
if (!ctrl)
{
ctrl = true;
sw.WriteLine("Control");
}
}
else if (_keyAlt.Contains(k))
{
if (!alt)
{
alt = true;
sw.WriteLine("Alt");
}
}
else if (_keyShift.Contains(k))
{
if (!shift)
{
shift = true;
sw.WriteLine("Shift");
}
}
else
{
sw.WriteLine(k.ToString());
}
}
sw.Close();
}
public static void Load(string path)
{
if (!File.Exists(path)) return;
StreamReader sr = new StreamReader(path, System.Text.Encoding.Default);

string line;
Keys k;
while (!sr.EndOfStream)
{
try
{
line = sr.ReadLine();
k = (Keys)Enum.Parse(typeof(Keys), line);
if (k == Keys.Control)
LockedKeys.AddRange(_keyCtrl);
else if (k == Keys.Alt)
LockedKeys.AddRange(_keyAlt);
else if (k == Keys.Shift)
LockedKeys.AddRange(_keyShift);
else
LockedKeys.Add(k);
}
catch { }
}
sr.Close();
}
		*/
		/// <summary>
		/// 잠글 키를 추가합니다.
		/// </summary>
		/// <param name="key">잠글 키</param>
		public static void Add(Keys key) {
			if (_keyCtrl.Contains(key)) {
				LockedKeys.AddRange(_keyCtrl);
			} else if (_keyAlt.Contains(key)) {
				LockedKeys.AddRange(_keyAlt);
			} else if (_keyShift.Contains(key)) {
				LockedKeys.AddRange(_keyShift);
			} else {
				LockedKeys.Add(key);
			}
		}

		/// <summary>
		/// 잠글 키를 목록에서 제거합니다.
		/// </summary>
		/// <param name="key">제거할 키</param>
		public static void Remove(Keys key) {
			if (_keyCtrl.Contains(key)) {
				LockedKeys.RemoveAll((k) => _keyCtrl.Contains(k));
			} else if (_keyAlt.Contains(key)) {
				LockedKeys.RemoveAll((k) => _keyAlt.Contains(k));
			} else if (_keyShift.Contains(key)) {
				LockedKeys.RemoveAll((k) => _keyShift.Contains(k));
			} else {
				LockedKeys.Remove(key);
			}
		}

		static IntPtr hhook = IntPtr.Zero;
		static LowLevelKeyboardProc _proc = hookProc;
		static bool IsHookingStarted = false;

		/// <summary>
		/// 키보드 잠그기가 실행중인지를 나타냅니다.
		/// 딱히 Start()를 두번 실행해도 오류가 발생하지는 않습니다.
		/// </summary>
		public bool isHookingStarted { get { return IsHookingStarted; } }

		/// <summary>
		/// 키보드 잠그기를 시작합니다.
		/// </summary>
		public static void Start() {
			if (IsHookingStarted) return;
			IsHookingStarted = true;
			IntPtr hInstance = LoadLibrary("user32");
			hhook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, hInstance, 0);
		}
		/// <summary>
		/// 키보드 잠그기를 시작합니다.
		/// </summary>
		/// <param name="LockingKeysToAdd">잠글 키를 추가하고, 키보드 잠그기를 시작합니다.</param>
		public static void Start(List<Keys> LockingKeysToAdd) {
			LockedKeys.AddRange(LockingKeysToAdd);
			Start();
		}
		/// <summary>
		/// 키보드 잠그기를 중지합니다.
		/// </summary>
		public static void Stop() {
			if (!IsHookingStarted) return;
			IsHookingStarted = false;
			UnhookWindowsHookEx(hhook);
		}
	}
}
