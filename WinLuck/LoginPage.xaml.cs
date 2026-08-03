namespace MatrixClient
{
	using AwoolMgr;
	using MatrixClient.Controls;
    using MatrixClient.ViewModel;    

    using Microsoft.Extensions.DependencyInjection;
	using System;
	using System.Diagnostics;
	using System.Reactive.Linq;
    using System.Windows;
    using System.Windows.Controls;
	using System.Windows.Interop;

	/// <summary>
	/// Interaction logic for Login.xaml
	/// </summary>
    public partial class LoginPage : UserControl
    {
        public Account Account { get; }
        public MyViewModel MyViewModel { get; }
        public Commands Commands { get; }

        public LoginPage()
        {
            this.Account = ServiceLocator.Current.GetService<Account>();
            this.Commands =  ServiceLocator.Current.GetService<Commands>();
            this.MyViewModel = ServiceLocator.Current.GetService<MyViewModel>();

            InitializeComponent();

			Global.mHadle = new WindowInteropHelper(System.Windows.Application.Current.MainWindow).EnsureHandle();

			IntPtr extr_cate_h = new WindowHandleInfo(Global.mHadle).GetHandle("Login");
			Debug.WriteLine("End");

			/*
			Observable
			  .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(
                      reh => this.Password.PasswordChanged += reh,
                      reh => this.Password.PasswordChanged -= reh)
               .Subscribe(reh => {
                   //Cast the 'sender' to a PasswordBox
                   PasswordBox pBox = reh.Sender as PasswordBox;
                   //Set this "EncryptedPassword" dependency property to the "SecurePassword"
                   //of the PasswordBox.
                   PasswordBoxAttachedProperties.SetEncryptedPassword(pBox, pBox.Password);
               });            
            */
		}
	}
}
