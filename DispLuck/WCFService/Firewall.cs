using NetFwTypeLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DispLuck.WCFService {
	public	class	Firewall {
		public enum Protocol {
			TCPUDP = 0x100,
			TCP = 6,
			UDP = 0x11
		}
		public enum Direction {
			INBOUND = 1,
			OUTBOUND = 2,
			MAX = 3
		}

		public enum Action {
			BLOCK = 0,
			ALLOW = 1,
			MAX = 2
		}

		private static INetFwPolicy2 policy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));

		public static bool Find(string name, string path, Direction direction) {
			return policy.Rules.Cast<INetFwRule>().Any(rule => rule.Name == name && rule.ApplicationName == path && rule.Direction == (NET_FW_RULE_DIRECTION_)direction);
		}
		public static bool Find(string name, Protocol protocol) {
			return policy.Rules.Cast<INetFwRule>().Any(r => r.Name == name && r.Protocol == (int)protocol);
		}

		/// <summary>
		/// Add Firewall Rule
		/// </summary>
		/// <param name="name">Rule Name</param>
		/// <param name="path">Program Full Path</param>
		/// <param name="direction">Direction</param>
		/// <param name="action">Action</param>
		/// <returns>If added, will returns true. Elif Removed, will returns false.</returns>
		public static bool Add(string name, string path, Direction direction, Action action) {
			if (Find(name, path, direction))
				return true;

			INetFwRule rule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));

			rule.Name = name;
			rule.ApplicationName = path;
			rule.Protocol = (int)NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_ANY;
			rule.Direction = (NET_FW_RULE_DIRECTION_)direction;
			rule.Enabled = true;
			rule.Action = (NET_FW_ACTION_)action;

			policy.Rules.Add(rule);

			return Find(name, path, direction);
		}
		/// <summary>
		/// Add Firewall Rule
		/// </summary>
		/// <param name="name">Rule Name</param>
		/// <param name="protocol">Protocol Type</param>
		/// <param name="direction">Direction</param>
		/// <param name="action">Action</param>
		/// <returns>If added, will returns true. Elif Removed, will returns false.</returns>
		public static bool Add(string name, Protocol protocol, Direction direction, Action action) {
			if (Find(name, protocol)) return true;

			INetFwRule rule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));

			rule.Name = name;
			rule.Protocol = (int)protocol;
			rule.Direction = (NET_FW_RULE_DIRECTION_)direction;
			rule.Enabled = true;
			//rule.LocalPorts = "8080";
			rule.Action = (NET_FW_ACTION_)action;

			policy.Rules.Add(rule);

			return Find(name, protocol);
		}

		/// <summary>
		/// Remove Firewall Rule
		/// </summary>
		/// <param name="name">Rule Name</param>
		/// <param name="protocol">Protocol Type</param>
		/// <returns>If Removed or Not exist, will returns true. Elif It didn't Removed, will returns false.</returns>
		public static bool Remove(string name, Protocol protocol) {
			if (!Find(name, protocol)) return true;

			INetFwRule rule = policy.Rules.Cast<INetFwRule>().FirstOrDefault(r => r.Name == name && r.Protocol == (int)protocol);

			if (rule != null) policy.Rules.Remove(name);

			return !Find(name, protocol);
		}
	}
}
