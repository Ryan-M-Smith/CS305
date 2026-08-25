//
// Author: Ryan Smith
// Created: 10/21/24
// Filename: Client.cs
// Description: The client
//

using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ClientServer {
	/// <summary>
	/// The TCP Client
	/// </summary>
	/// 
	/// <param name="host">The IP address to connect to</param>
	/// <param name="port">The port to connect to</param>
	public class Client(IPAddress host, ushort port) {
		public IPAddress Host {get; set;} = host;
		public ushort Port {get; set;} = port;

		/// <summary>
		/// Create a new <c>Client</c>
		/// </summary>
        public Client():
			this(Constants.LocalHost, Constants.DefaultPort)
		{}

		/// <summary>
		/// Write a string of data to the server
		/// </summary>
		/// 
		/// <param name="text">The text to write</param>
		/// <returns>An awaitable <c>Task</c> that returns result data from the server</returns>
		public async Task<string> Write(string text) {
			string result = string.Empty;

			try {
				// Establish a connection to the server
				using TcpClient client = new(Host.ToString(), Port);
				NetworkStream stream = client.GetStream();

				// Write the user input to the stream
				byte[] byteText = Encoding.ASCII.GetBytes(text);
				await stream.WriteAsync(byteText.AsMemory(0, text.Length));
				Console.WriteLine($"[Client] Sent {byteText.Length} bytes to the server");

				// Read the server's response from the stream
				byte[] buffer = new byte[512];
				int bytesRead = await stream.ReadAsync(buffer);
				Console.WriteLine($"[Client] Received {bytesRead} bytes from the server");

				result = Encoding.ASCII.GetString(buffer); // Convert the result to a string
			}
			catch (Exception e) {
				Console.Error.WriteLine($"[Client Error] {e.Message}");
			}
			
			return result;
		}
	}
}