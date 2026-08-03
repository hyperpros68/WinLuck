using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WCFClient {
	public partial class Form1 : Form {
		public Form1() {
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e) {
			this.Text = "";

			ChannelFactory<IMyContract> factory = new ChannelFactory<IMyContract>();

			// Address
			string address = "net.tcp://192.168.45.77:8080/myAddress";
			factory.Endpoint.Address = new EndpointAddress(address);

			// Binding : TCP 사용
			factory.Endpoint.Binding = new NetTcpBinding();

			// Contract 설정
			factory.Endpoint.Contract.ContractType = typeof(IMyContract);

			// Channel Factory 만들기
			IMyContract channel = factory.CreateChannel();

			// Server 쪽 함수 호출
			string result = channel.Hello("World");

			// Close Channel
			((ICommunicationObject)channel).Close();

			this.Text = result;
		}

		// Server 쪽 함수 호출용 Interface
		[ServiceContract]
		public interface IMyContract {
			[OperationContract]
			string Hello(string name);
		}
	}
}
