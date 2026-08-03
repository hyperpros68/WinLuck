using LuckKiosk;
using LuckKiosk.Info;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.IdentityModel.Selectors;
using System.Text;
using System.Threading.Tasks;
using static WCFService.MessageService;
using System.Threading;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices;
using CustomControls.RJControls;
using System.Net.Sockets;
using System.Net;
using System.Timers;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Drawing;

namespace WCFService {

	public	interface IWCFCallback // 콜백 인터페이스
	{
		[OperationContract(IsOneWay = true)]
		void	OnCallback(string cmd, string body);
		void	OnAlive();
	}

	[ServiceContract(CallbackContract = typeof(IWCFCallback))]
	public	interface IWCFService			// 계약(Contract) 원형
	{
		[OperationContract]
		int		Conncet(string id, string option, TimeSpan span);
		//[OperationContract]
		//int		Response(string id, string option);
		[OperationContract]
		int		Alive(string id, TimeSpan span);
	}


	public	class	LuckChild {

		public	int			idx;
		public	string		id;
		public	string		key;
		public	DateTime	prevTime;

		public	int			status;         // 1 -> connected, -1 -> disconnected
		public	bool		active;

		public	TimeSpan	pointTime = TimeSpan.Zero;
		public	RJButton	button;

		public	System.Timers.Timer	timer	= new System.Timers.Timer();

		public	OperationContext	session;

		public	LuckChild(string key) {
			this.id = key;
			//timer.Interval = 1000;
			//timer.Elapsed += new ElapsedEventHandler(timer_Elapsed);
			//timer.Start();
		}

		public	LuckChild(int idx) {
			this.idx = idx;
			//timer.Interval = 1000;
			//timer.Elapsed += new ElapsedEventHandler(timer_Elapsed);
			//timer.Start();
		}

		public	void	Touch() {
			prevTime	= DateTime.Now;
		}

		public	void	SetStatus(bool active) {
			this.active = active;
			if (active) {
				button.BackgroundColor = Color.Blue;
			} else {
				button.BackgroundColor = Color.DarkOrange;
			}
		}

		public	bool	CheckValid(int timeOut) {
			DateTime now	= DateTime.Now;
			TimeSpan diff	= now - prevTime;
			int diffSecond	= diff.Seconds;

			if (diffSecond * 1000 > timeOut) {
				return false;
			}

			return true;
		}

	}

	public	class	MessageService : IWCFService {
		public	static	string	url;
		public			Thread	myThread	= null;
		public	static	int		timeOut		= 5 * 1000;

		public	interface IEvent {
			void	DispStatus(string id, string json, TimeSpan span);
			//bool DispConnect(string id, string option, IWCFCallback callback);
			//void DispAlive(string id, TimeSpan time);

			//int SetActive();
		}
		public	static IEvent mEvent = null;

		// 절때 생성자를 만들면 안된다..
		// 밑에 이 부분에서 에러 발생
		// ServiceHost host = new ServiceHost(typeof(MessageService));

		public	void	Init(IEvent listener, string url, int timeOut) {
			MessageService.mEvent	= listener;
			MessageService.url		= url;
			MessageService.timeOut	= timeOut;

			myThread = new Thread(() => StartService(url));
			myThread.Start();
		}

		public  int		Alive(string id, TimeSpan span) {
			try {
				LuckChild pcClient = Global.mClients[id];
				pcClient.Touch();
				if (mEvent != null) {
					mEvent.DispStatus(id, "Alive", span);
				}
				return 1;
			} catch (Exception e) { }
			return 0;
		}

		public	int		Callback(string id, string cmd, string json) {
			try {
				LuckChild pcClient = Global.mClients[id];
				if (pcClient != null && pcClient.session != null) {
					pcClient.session.GetCallbackChannel<IWCFCallback>().OnCallback(cmd, json);
					return 1;
				}
			} catch (Exception e) { }
			return	0;
		}

		public	int		Conncet(string id, string option, TimeSpan span) {
			LuckChild	pcClient = null;
			try {
				pcClient	= Global.mClients[id];
				pcClient.key = OperationContext.Current.SessionId;
				//pcClient = Global.mClients[OperationContext.Current.SessionId];
			} catch (Exception e) {
				// idx를 찾는다....
				pcClient	= new LuckChild(OperationContext.Current.SessionId);
				pcClient.id = id;
				//pcClient.session = OperationContext.Current;

				Global.mClients[id] = pcClient;
				//Debug.WriteLine(e.Message);
			}
			pcClient.session = OperationContext.Current;
			pcClient.status = 1;
			pcClient.prevTime	= DateTime.Now;

			Debug.WriteLine($"Conncet -> {id}:{option}");

			if (mEvent != null) {
				mEvent.DispStatus(id, option, span);
			}

			return 1;
		}

		private static	void	WatchDog() {
			int i = 0; 
			while (true) {
				//Console.WriteLine();
				Thread.Sleep(1000);
				//continue;
				string readStr = string.Format("{0} send", i++);
				foreach (var client in Global.mClients) {
					LuckChild conn = (LuckChild)client.Value;

					if (!conn.CheckValid(timeOut)) {
						conn.status = -1;
						if (mEvent != null) {
							mEvent.DispStatus(conn.id, "disconnected", TimeSpan.Zero);
						}
					}
					/*
					if (conn.status != 1) {
						// 상태를 변경한다..

						continue;
					}
					try {
						//Debug.WriteLine(client.GetType().Name);
						conn.session.GetCallbackChannel<IWCFCallback>().OnAlive(); // 입력받은 글자를 클라이언트에 전달한다.
						Debug.WriteLine(readStr);
					} catch (Exception e) {
						conn.status = -1;

						Debug.WriteLine(e.Message);
					}
					*/
				}
			}

		}

		private	static	void	StartService(string url) {
			WSDualHttpBinding binding = new WSDualHttpBinding();
			binding.Security.Mode = WSDualHttpSecurityMode.None;  // HTTPS 사용하지 않음
			binding.OpenTimeout = new TimeSpan(0, 0, 3);
			binding.CloseTimeout = new TimeSpan(0, 0, 3);
			binding.SendTimeout = new TimeSpan(0, 0, 3);
			binding.ReceiveTimeout = new TimeSpan(0, 0, 30);

			ServiceHost host = new ServiceHost(typeof(MessageService)); // 클라이언트가 서비스에 접근하게 할 Base 주소
			host.AddServiceEndpoint(typeof(IWCFService), binding, new Uri(url));
			host.Description.Behaviors.Add(new ServiceMetadataBehavior() {
				HttpGetEnabled = true,
				HttpGetUrl = new Uri(url)
			}); // 이게 없으면 Visual Studio 에서 서비스 참조 추가 기능사용이 안된다.
			host.Open();

			Thread.Sleep(3000);

			Thread watchDog = new Thread(() => WatchDog());
			watchDog.Start();
		}

		public int Response(string id, string option) {
			throw new NotImplementedException();
		}


		/*
		public string sendMessage(ICalculatorCallback callback, string message) {
			if (callback != null) {
				try {
					DateTime prev = DateTime.Now;

					//callback.OnCallback($"message =============> {message}");
					//callback.OnCallback(message);
					// 
					DateTime now = DateTime.Now;
					TimeSpan diff = now - prev;
					if (diff.Seconds > 3) {
						return "Fail";
					}
					return "OK";
				} catch (Exception e) { }
			}
			return "Fail";
		}
		*/

		/*
		public class MessageService : ILuckToken {
			public	interface IEvent {
				bool	DispConnect(string id, string option, ILuckCallbak callback);
				void	DispAlive(string id, TimeSpan time);

				int		SetActive();
			}

			public	static	ServiceHost		serviceHost = null;

			public	static	IEvent			mEvent		= null;
			public	ILuckCallbak	callback	= null;

			public MessageService() {
			}

			private static void StartService() {
				//serviceHost = new ServiceHost(typeof(MessageService), new Uri(Global.mSetInfo.wcfUrl));
				//serviceHost = new ServiceHost(typeof(MessageService));
				using (serviceHost = new ServiceHost(typeof(MessageService), new Uri(Global.mSetInfo.wcfUrl))) {
					try {
						WSDualHttpBinding binding = new WSDualHttpBinding();
						binding.Security.Mode = WSDualHttpSecurityMode.None;
						//binding.Security.Message.ClientCredentialType = MessageCredentialType.UserName;

						serviceHost.AddServiceEndpoint(typeof(ILuckToken), binding, Global.mSetInfo.wcfUrl);
						//host.AddServiceEndpoint(typeof(ICalculatorService), binding, "");

						//serviceHost.Credentials.UserNameAuthentication.UserNamePasswordValidationMode = UserNamePasswordValidationMode.Custom;
						//serviceHost.Credentials.UserNameAuthentication.CustomUserNamePasswordValidator = new CustomUserNameValidator();

						ServiceMetadataBehavior smb = new ServiceMetadataBehavior();
						smb.HttpGetEnabled = true;
						serviceHost.Description.Behaviors.Add(smb);

						serviceHost.Open();

						//Console.WriteLine("The service is ready at {0}", baseAddress);
						//Console.WriteLine("Press <Enter> to stop the service.");
						//Console.ReadLine();

						//host.Close();
					} catch (CommunicationException ce) {
						Console.WriteLine("An exception occurred: {0}", ce.Message);
						serviceHost.Abort();
					}
				}

				// 종점설정
				//serviceHost.AddServiceEndpoint(typeof(ILuckToken), new WSDualHttpBinding(), Global.mSetInfo.wcfUrl);
				//serviceHost.Open();
			}

			private static	void StopService() {
				if (serviceHost.State != CommunicationState.Closed)
					serviceHost.Close();
			}

			public	MessageService(IEvent listener) {
				mEvent	= listener;
				StartService();
			}

			public string	sendMessage(ILuckCallbak callback, string message) {
				if (callback != null) {
					try {
						DateTime prev = DateTime.Now;

						//callback.OnCallback($"message =============> {message}");
						callback.OnCallback(message);
						// 
						DateTime now = DateTime.Now;
						TimeSpan diff = now - prev;
						if (diff.Seconds > 3) {
							return "Fail";
						} 
						return "OK";
					} catch (Exception e) { }
				}
				return	"Fail";
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			public string Invoke(string msg) {
				Console.WriteLine("Message fromt the client: {0}", msg);

				if (callback == null) {
					callback = OperationContext.Current.GetCallbackChannel<ILuckCallbak>();
					//if (mEvent != null) {
					//	mEvent.SetActive();
					//}
				}

				LuckToken res = new LuckToken();
				try {
					JObject json = JObject.Parse(msg);

					Debug.WriteLine(msg);
					LuckToken token = LuckToken.StaticParse(json);

					res.to		= token.from;
					res.from	= token.to;

					switch (token.kind) {
						case "CMD":
							res.kind = token.kind;
							res.code = "0000";
							break;
						case "STA":
							res.kind = token.kind;
							res.code = "0000";
							break;
						default:
							res.code = "9999";
							break;
					} 
				} catch (Exception e) {

				}
				return res.ToString();


				//callback.OnCallback("Message from the server.");

				//Task.Factory.StartNew(new Action<object>(TaskCallback), callback);
				//return "OK";
			}

			private async void TaskCallback(object callback) {
				ILuckCallbak messageCallback = callback as ILuckCallbak;

				for (int i = 0; i < 10; i++) {
					messageCallback.OnCallback("message " + i.ToString());
					await Task.Delay(1000);
				}
			}

			public	bool	Conncet(string id, string option) {
				//LuckChild client	= mClients.Get(id);
				//if (client != null) {
					callback	= OperationContext.Current.GetCallbackChannel<ILuckCallbak>();
				//} else return	false;
				if (mEvent != null) {
					return	mEvent.DispConnect(id, option, callback);
				}
				return	false;
			}

			public	bool	Alive(string id, TimeSpan time) {
				if (mEvent != null) {
					mEvent.DispAlive(id, time);
				}
				return true;
			}
		}
		*/
	}
}
