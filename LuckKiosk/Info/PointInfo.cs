using LiteDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DispLuck.Info {
	public	class	PointInfo {
		public	string	date		{ get; set; }
		public	string	pc_num		{ get; set; }
		public	int		amt_1		{ get; set; }
		public	int		amt_2		{ get; set; }
		public	string	bigo		{ get; set; }
		public	bool	isValid		{ get; set; }

		public	PointInfo() {
			date	= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		}

		public PointInfo(string pc_num, int amt, string bigo) {
			date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			this.pc_num = pc_num;
			this.amt_1	= amt;
			this.bigo	= bigo;
		}

		public PointInfo DeepClone() {
			PointInfo info = new PointInfo();
			info.date	= this.date;
			info.pc_num = this.pc_num;
			info.amt_1	= this.amt_1;
			info.amt_2	= this.amt_2;
			info.bigo	= this.bigo;
			info.isValid = this.isValid;

			return info;
		}

		public	int		Insert() {
			GlobalHelpers.mDB.Insert(this);
			return	1;
		}
	}
}
