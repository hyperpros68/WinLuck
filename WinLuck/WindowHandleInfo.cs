using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace AwoolMgr
{
	public class WindowHandleInfo
	{
		private delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);

		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool EnumChildWindows(IntPtr window, EnumWindowProc callback, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

		[DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		static extern int GetWindowTextLength(IntPtr hWnd);

		[DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

		private IntPtr	_Handle;
		private	string	_Title;

		private IntPtr	_DstHdl;
		private string	_ClsName;

		public WindowHandleInfo(IntPtr handle)
		{
			this._Handle	= handle;
		}

		public static string GetWindowText(IntPtr hWnd)
		{
			int size = GetWindowTextLength(hWnd);
			if (size > 0) {
				var builder = new StringBuilder(size + 1);
				GetWindowText(hWnd, builder, builder.Capacity);
				return builder.ToString();
			}

			return String.Empty;
		}

		public	List<IntPtr>	GetAllChildHandles(string title)
		{
			List<IntPtr> childHandles = new List<IntPtr>();

			GCHandle gcChildhandlesList = GCHandle.Alloc(childHandles);
			IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildhandlesList);

			try {
				EnumWindowProc childProc = new EnumWindowProc(EnumWindow);
				EnumChildWindows(this._Handle, childProc, pointerChildHandlesList);
			} finally {
				gcChildhandlesList.Free();
			}

			return childHandles;
		}

		//[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct LPARAM
		{
			public string class_name;
			//[MarshalAs(UnmanagedType.I4)]
			public IntPtr dwData;
			//[MarshalAs(UnmanagedType.I4)]
			public UInt32 cbData;
			//[MarshalAs(UnmanagedType.LPStr)]
			public string lpData;
		}
		//private WinCtrl mWinCtrl = new WinCtrl();



		public IntPtr	GetClass(string name)
		{
			_ClsName	= name;
			List<IntPtr> childHandles = new List<IntPtr>();

			GCHandle gcChildhandlesList = GCHandle.Alloc(childHandles);
			IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildhandlesList);

			try {
				EnumWindowProc childProc = new EnumWindowProc(EnumClass);
				EnumChildWindows(this._Handle, childProc, pointerChildHandlesList);
			}
			finally
			{
				gcChildhandlesList.Free();
			}

			return _DstHdl;
		}
		private bool	EnumClass(IntPtr hWnd, IntPtr lParam)
		{
			StringBuilder sClass = new StringBuilder(100);
			GetClassName(hWnd, sClass, 100);
			//Debug.WriteLine(sClass.ToString());
			string cls_name = sClass.ToString();

			if (cls_name != null && cls_name.Equals(_ClsName)) {
				_DstHdl = hWnd;
				return false;
			}
			return true;
		}

		public IntPtr	GetHandle(string title)
		{
			this._Title = title;

			List<IntPtr> childHandles = new List<IntPtr>();

			GCHandle gcChildhandlesList = GCHandle.Alloc(childHandles);
			IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildhandlesList);

			try {
				EnumWindowProc childProc = new EnumWindowProc(EnumWindow);
				EnumChildWindows(this._Handle, childProc, pointerChildHandlesList);
			} finally {
				gcChildhandlesList.Free();
			}

			return	_DstHdl;
		}


		private bool EnumWindow(IntPtr hWnd, IntPtr lParam)
		{
			string title = GetWindowText(hWnd);
			title = title.Trim();

			Debug.WriteLine($"org title : {_Title}, title: {title}");

			if (title != null && title.Equals(_Title)) {
				_DstHdl = hWnd;
				return false;
			}
			return true;
		}

		public IntPtr GetHandleV2(string title)
		{
			this._Title = title;

			List<IntPtr> childHandles = new List<IntPtr>();

			GCHandle gcChildhandlesList = GCHandle.Alloc(childHandles);
			IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildhandlesList);

			try
			{
				EnumWindowProc childProc = new EnumWindowProc(EnumWindowV2);
				EnumChildWindows(this._Handle, childProc, pointerChildHandlesList);
			}
			finally
			{
				gcChildhandlesList.Free();
			}

			return _DstHdl;
		}


		private bool EnumWindowV2(IntPtr hWnd, IntPtr lParam)
		{
			string title = GetWindowText(hWnd);
			title = title.Trim();

			Debug.WriteLine($"org title : {_Title}, title: {title}");
			if (title != null && title.StartsWith(_Title))
			//if (title != null && title.Equals(_Title))
			{
				_DstHdl = hWnd;
				return false;
			}
			return true;
		}

	}
}
