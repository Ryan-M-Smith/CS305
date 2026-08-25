using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ClientServer {
	/// <summary>
	/// The TCP Server
	/// </summary>
	/// 
	/// <param name="host">The IP address to listen on</param>
	/// <param name="port">The port to listen on</param>
	public class Server(IPAddress host, ushort port) {
		private readonly TcpListener _listener = new(host, port);

		public IPAddress Host {get; set;} = host;
		public ushort Port {get; set;} = port;

		/// <summary>
		/// Start listening for connections
		/// </summary>
		public void Start() {
			_listener.Start();
		}

		/// <summary>
		/// Stop the server
		/// </summary>
		public void Stop() {
			Console.WriteLine("[System] Stopping server...");
			_listener.Stop();
		}

		/// <summary>
		/// Accept a client connection
		/// </summary>
		public async void AcceptClient() {
			// Accept a client connection
			using TcpClient client = _listener.AcceptTcpClient();
			Console.WriteLine($"[Server] Client connection established");

			NetworkStream stream = client.GetStream();

			// Read the client's data from the stream
			byte[] buffer = new byte[512];
			int bytesRead = await stream.ReadAsync(buffer);
			Console.WriteLine($"[Server] Received {bytesRead} bytes from the client");

			Array.Resize(ref buffer, bytesRead); // Resize the byte array to fit the actual length of the data
			string received = Encoding.ASCII.GetString(buffer);
			
			// Write statistics on the input data to the stream
			string result = $"Your input had {received.Count(char.IsWhiteSpace) + 1} words ({received.Length} characters)";
			byte[] byteText = Encoding.ASCII.GetBytes(result);
			await stream.WriteAsync(byteText.AsMemory(0, result.Length));
			Console.WriteLine($"[Server] Sent {byteText.Length} bytes to the client");
		}
	}
}