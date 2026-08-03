using DispLuck.Info;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace DispLuck.WCFService {

	public	interface IWCFCallback // 콜백 인터페이스
	{
		[OperationContract(IsOneWay = true)]
		void	OnCallback(string cmd, string body);
		void	OnAlive();
	}

	[ServiceContract(CallbackContract = typeof(IWCFCallback))]
	public	interface IWCFService            // 계약(Contract) 원형
	{
		[OperationContract]
		int		Conncet(string id, string option, TimeSpan span);
		//[OperationContract]
		//int		Response(string id, string option);
		[OperationContract]
		int		Alive(string id, TimeSpan span);
	}

	/// <summary>
	/// 서비스 콜백 인터페이스를 구현한 콜백 클래스
	/// </summary>
	class	CallbackClass : IWCFCallback {
		
		public	void	Init(string id) {
			
		}

		public	void	OnAlive() {
			Debug.WriteLine("alive .....!");

			// 상태를 touch한다... 
		}

		public	void	OnCallback(string cmd, string body) {
			Debug.WriteLine($"[{cmd}] {body}");

			LuckToken token = LuckToken.StaticParse(body);
			switch (token.cmd) {
				case "AddTime":
					// 시간을 추가 한다......
					if (!string.IsNullOrEmpty(token.ctx)) {
						try {
							// comma 제거
							string val = token.ctx.Replace(",", "");
							int.TryParse(val, out int time);
							if (Global.mMainForm != null) {
								// 시간을 늘린다....
								Global.mMainForm.CallBack4Time(time);
							}
						} catch { }
					}
					break;
				case "Charge":
					// 시간을 추가 한다......
					if (!string.IsNullOrEmpty(token.ctx)) {
						try {
							// comma 제거
							string val = token.ctx.Replace(",", "");
							int.TryParse(val, out int amount);
							if (Global.mMainForm != null) {
								// 시간을 늘린다....
								Global.mMainForm.CallBack4Charge(amount);
							}
						} catch { }
					}
					break;
				case "disp":
					break;
			}
			// feed back
			/*
			try {
				if (Global.proxy != null) {
					try {
						Global.proxy.Response(Global.mSetInfo.pcNum, "OK");
					} catch (Exception e) { Console.WriteLine(e.Message); }
				}
			} catch (Exception e) { }
			Global.proxy = null;
			*/
		}
	}

	public	class	ServiceClient {
		public bool IsConnected = false;
		//public ILuckToken proxy = null;

		public	MainForm mainForm	= null;

		InstanceContext callbackInstance = new InstanceContext(new CallbackClass());

		DuplexChannelFactory<IWCFService> factory = null;
		//IWCFService proxy = null;

		public bool Init(IMainListener listener, string id, string url, TimeSpan span) {
			try {
				WSDualHttpBinding binding = new WSDualHttpBinding();
				binding.Security.Mode = WSDualHttpSecurityMode.None;  // HTTPS 사용하지 않음
				binding.OpenTimeout = new TimeSpan(0, 0, 30);
				binding.CloseTimeout = new TimeSpan(0, 0, 30);
				binding.SendTimeout = new TimeSpan(0, 0, 30);
				binding.ReceiveTimeout = new TimeSpan(0, 0, 30);

				factory = new DuplexChannelFactory<IWCFService>(callbackInstance, binding, new EndpointAddress(url));

				Global.proxy = factory.CreateChannel();

				int result = Global.proxy.Conncet(id, "", span);
				if (result != 1) {
					MessageBox.Show($"연결 실패[Result:{result}");
					return false;
				}
				//result = proxy.Alive(id);
				if (mainForm != null) {
					mainForm.Log($"연결 성공: {result}:Pc Num -> {id}");
				}

				//Console.WriteLine($"연결 성공: {result}:Pc Num -> {id}", result);
				//MessageBox.Show("연결 성공");

				//((IClientChannel)proxy).Close();
				//factory.Close();

				return true;
			} catch (Exception e) {
				Console.WriteLine("An error occurred: {0}", e.Message);
				//MessageBox.Show("연결 error");
				if (mainForm != null) {
					mainForm.Log($"An error occurred: {e.Message}");
				}
				if (Global.proxy != null) {
					((IClientChannel)Global.proxy).Abort();
				}
				if (factory != null) {
					factory.Abort();
				}
			}
			return false;
		}

		public	bool	CallBack() {
			if (Global.proxy != null) {
				//var callback = OperationContext.Current.GetCallbackChannel<CallbackClass>();
				//callbackInstance.GetCallbackChannel <IWCFCallback>()
				return	true;
			}
			return	false;
		}


		public	bool	Alive(string id, TimeSpan span) {
			try {
				if (Global.proxy != null) {
					try {
						Global.proxy.Alive(id, span);
						return true;
					} catch (Exception e) { Console.WriteLine(e.Message);}
				}
			} catch (Exception e) { }
			Global.proxy	= null;
			return false;
		}
		/*
		public class	ServiceClient {
			public	bool	IsConnected	= false;
			public	ILuckToken	proxy	= null;

			public	ServiceClient() { }

			public async Task<bool> Active() {
				bool res = false;
				await Task.Run(() => {
					try {
						string retv = proxy.Invoke("Active");
						//Debug.WriteLine(res);
						if ("OK".Equals(retv)) {
							res = true;
						}
					} catch (Exception ex) { }
				});
				return	res;
			}

			public async Task<string> InvokeAsync(string msg) {
				string res = "";
				await Task.Run(() => {
					try {
						res = proxy.Invoke(msg);
					} catch (Exception ex) {
						res = "Fail";
					}
					//Debug.WriteLine(res);
				});
				return res;
			}

			public	void	Exit() {
				if (proxy != null) {
					(proxy as IDisposable).Dispose();
				}
			}

			public bool Init(IMainListener listener, string id, string uri) {
				var binding = new WSDualHttpBinding();
				binding.Security.Mode = WSDualHttpSecurityMode.None;  // HTTPS 사용하지 않음
																		//InstanceContext site = new InstanceContext(new CalculatorService());
				InstanceContext callbackInstance = new InstanceContext(new ClientCallback());
				//var clientCallback = new ClientCallback();
				//clientCallback.setListener(listener);

				try {
					var address = new EndpointAddress(uri);
					//var context = new InstanceContext(clientCallback);
					var factory = new DuplexChannelFactory<ILuckToken>(callbackInstance, binding, address);

					proxy = factory.CreateChannel();
					IsConnected = proxy.Conncet(id, "option");
					return	IsConnected;
				} catch (Exception ex) {
					Debug.WriteLine(ex.Message);
				}

				return	false;
			}

			public	bool	Alive(string id, TimeSpan time) {
				try {
					if (proxy != null) {
						return proxy.Alive(id, time);
					}
				} catch (Exception ex) { }
				return false;
			}

		}
		*/
	}
}
