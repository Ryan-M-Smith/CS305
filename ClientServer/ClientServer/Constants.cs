//
// Author: Ryan Smith
// Created: 10/21/24
// Filename: Constants.cs
// Description: Constants
//

using System.Net;

namespace ClientServer {
	public static class Constants {
		public static readonly IPAddress LocalHost = new([127, 0, 0, 1]);
		public const ushort DefaultPort = 8080;
		public static readonly IPAddress MyIP = Dns.GetHostEntry(Dns.GetHostName()).AddressList[0];
	}
}