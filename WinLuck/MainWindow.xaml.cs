

using System.Windows.Input;

namespace MatrixClient
{
	using System.Reactive.Linq;
	using System.Windows.Input;
	using MatrixClient.ViewModel;
	using Microsoft.Extensions.DependencyInjection;
	using System;
	using System.Linq;
	using MatrixClient.Xmpp;
	using System.Windows.Controls;
	using System.ComponentModel;
	using System.Windows.Interop;
	using System.Windows;
	using static DotNetty.Common.ThreadLocalPool;
	using AwoolMgr;
	using System.Diagnostics;
	using Matrix;
	using System.Threading;
	using System.Text.RegularExpressions;
	using System.Text;
	using System.Collections.Generic;
	using DnsClient.Protocol;


	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : BaseWindow
    {       
        public	Account		Account { get; }
        public	MyViewModel MyViewModel { get; }

		XmppSession xmppSession;

		Thread		mMonitorThr;

		public static class SendKeys
		{
			public static void Send(Key key)
			{
				if (Keyboard.PrimaryDevice != null)
				{
					if (Keyboard.PrimaryDevice.ActiveSource != null)
					{
						var e1 = new KeyEventArgs(Keyboard.PrimaryDevice, Keyboard.PrimaryDevice.ActiveSource, 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent };
						InputManager.Current.ProcessInput(e1);
					}
				}
			}
		}

		public MainWindow()
        {
			LuckMessage.Init();
			LuckMessage msg = new LuckMessage();

			this.Account		= ServiceLocator.Current.GetService<Account>();
            this.MyViewModel	= ServiceLocator.Current.GetService<MyViewModel>();

			this.xmppSession	= ServiceLocator.Current.GetService<XmppSession>();
            this.Account.XmppId = Global.mUserId + "@" + Global.mDomain;
            this.Account.Password = Global.mGroupNm;

			// 여기서 Android 사용자를 받아온다????

			_ = xmppSession.Connect(Account);

			//IntPtr mHadle = new WindowInteropHelper(this).Handle;
			// var hWnd = new WindowInteropHelper(Application.Current.MainWindow).EnsureHandle();

			/*
			//SendKeys.
			System.Windows.Forms.SendKeys.SendWait("A");
			KeyEventArgs enter = new KeyEventArgs(Keyboard.PrimaryDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Enter);
			enter.RoutedEvent = Keyboard.KeyDownEvent;
			enter.Source = "대상객체";
			InputManager.Current.ProcessInput(enter);
			*/
			InitializeComponent();           

            Observable
               .FromEventPattern<KeyEventHandler, KeyEventArgs>(
                       ke => this.KeyDown += ke,
                       ke => this.KeyDown -= ke)
                .Where(kea => !WindowHelper.IsWindowOpen<DebugWindow>() && kea.EventArgs.Key == Key.F12)
                .Subscribe(kea => new DebugWindow().Show());
         
            Observable
             .FromEventPattern<SelectionChangedEventHandler, SelectionChangedEventArgs>(
                     sc => listNav.SelectionChanged+= sc,
                     sc => listNav.SelectionChanged-= sc)
              .Where(sc => listNav.SelectedItem is ChatItemBase)   
              .Subscribe(sc =>
              {
                  MyViewModel.SelectedChat = listNav.SelectedItem as ChatItemBase;
              });

            Observable
                .FromEventPattern<CancelEventHandler, CancelEventArgs>(
                        cea => this.Closing += cea,
                        cea => this.Closing -= cea)
                .Subscribe(async cea =>
                {
					mMonitorThr.Abort();

					LuckMessage message = LuckMessage.DisConnectMsg(Account.Username, Account.Password);
					xmppSession.SendMessage(Account.Password + "@ato", message.JsonString());
					Thread.Sleep(1000);
					xmppSession.SendMessage(Account.Password + "@ato", message.JsonString());
					Thread.Sleep(1000);
					await xmppSession.Disconnect();    
                    if (WindowHelper.IsWindowOpen<DebugWindow>())
                    {
                        WindowHelper.CloseWindow<DebugWindow>();
                    }
                });

			// --------------- Monitoring -----------------------
			mMonitorThr	= new Thread(SendAlive);
			mMonitorThr.Start();
		}

		private	void	SendAlive() {
			int		connected = 0;
			LuckMessage message = LuckMessage.AliveMsg(Account.Username, Account.Password);
			while(true) {
				Thread.Sleep(20000);
				// 현재 상태가 Disconnect 이면....
				Debug.WriteLine("session : {0}", this.xmppSession.SessionState);
				if (this.xmppSession.SessionState == SessionState.Disconnected) {
					//if (this.xmppSession.SessionState != SessionState.Connected) {

					connected = 0;
					xmppSession.Disconnect();
					Thread.Sleep(2000);
					_ = xmppSession.Connect(Account);
					Thread.Sleep(2000);
					if (this.xmppSession.SessionState == SessionState.Connected) {
						connected++;
						xmppSession.Disconnect();
						Thread.Sleep(2000);
						//_ = xmppSession.DoReconnectAsync(Connect(), 1, 2);
						_ = xmppSession.Connect(Account);
						Thread.Sleep(2000);
					}

					continue;
				}

				if (this.xmppSession.SessionState == SessionState.Connected ) {
					if (connected > 0) {
						xmppSession.Disconnect();
						Thread.Sleep(2000);
						/*
						_ = xmppSession.Connect(Account);
						Thread.Sleep(5000);
						*/

						// 프로그램 Restart
						System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
						Application.Current.Shutdown();
					}
					connected++;
					continue;
				}
				connected = 0;

				this.xmppSession.SendMessage(Account.Password + "@ato", message.JsonString());
			}
		}

		private void BaseWindow_Activated(object sender, EventArgs e)
		{
			Global.mHadle = new WindowInteropHelper(System.Windows.Application.Current.MainWindow).EnsureHandle();

			IntPtr extr_cate_h = new WindowHandleInfo(Global.mHadle).GetHandle("Login");
			Debug.WriteLine("End");
		}
	}
}
