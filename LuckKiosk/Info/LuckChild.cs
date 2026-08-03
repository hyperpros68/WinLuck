using CustomControls.RJControls;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WCFService;

namespace LuckKiosk.Info {
/*
	public	class	LuckChild {

		//public	ILuckCallbak callback = null;

		public	int			idx;
		public	string		id;
		public	TimeSpan	pointTime = TimeSpan.Zero;
		public	RJButton	button;
		//public	ListViewItem	item;

		public	LuckChild() { }
	}
*/
	public	class	LuckCallbakContainer {
		public	Dictionary<string, LuckChild> Dicts = new Dictionary<string, LuckChild>();

		public	bool	Add(string id, LuckChild value) {
			if (Dicts.ContainsKey(id)) { return true; };
			return false;
		}
		public	LuckChild	Get(string id) { 
			return Dicts[id];
		}
	}
}
