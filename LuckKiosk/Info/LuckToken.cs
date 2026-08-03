using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuckKiosk.Info {
	internal class LuckToken {
		public	string	to;
		public	string	from;

		// AddTime, DelTime, ClsTime, Charge
		public	string	cmd;  
		public	string	ctx;

		public	string	date;

		JObject json	= new JObject();

		public	LuckToken() {
			this.date	= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		}

		public	LuckToken(string cmd, string ctx) {
			this.cmd	= cmd;
			this.ctx	= ctx;
			this.date	= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		}

		public	void	Set(string cmd, string ctx) {
			this.cmd	= cmd;
			this.ctx	= ctx;
		}

		public	string	ToString() {
			JObject json = new JObject();
			json.Add("to"	, to);
			json.Add("from"	, from);
			json.Add("cmd"	, cmd);
			json.Add("ctx"	, ctx);
			json.Add("date"	, date);

			return json.ToString();
		}

		public	static	LuckToken StaticParse(string str) {
			JObject json = JObject.Parse(str);
			return	StaticParse(json);
		}

		public	static	LuckToken StaticParse(JObject json) {
			LuckToken token = new LuckToken();
			try {
				token.cmd	= json["cmd"].ToString();
			} catch {
				token.cmd	= "";
			}
			try {
				token.ctx	= json["ctx"].ToString();
			} catch {
				token.ctx	= "";
			}
			try {
				token.to	= json["to"].ToString();
			} catch {
				token.to	= "";
			}
			try {
				token.from	= json["from"].ToString();
			} catch {
				token.from	= "";
			}
			try {
				token.date	= json["date"].ToString();
			} catch {
				token.date	= "";
			}
			return token;
		}
	}
}
