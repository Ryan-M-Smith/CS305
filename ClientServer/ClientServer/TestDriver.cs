//
// Author: Ryan Smith
// Created: 10/21/24
// Filename: TestDriver.cs
// Description: Test the client and server connections
//

using System.Net;

namespace ClientServer {
	internal class TestDriver {
		const ushort Port = 20099;

		[STAThread]
		public static async Task Main() {
			Console.WriteLine("[System] Starting server...");

			Server server = new(Constants.LocalHost, Port); // Create and start 
			server.Start();

			// Launch the server on a background thread
			Thread serverThread = new(new ThreadStart(() => {
				while (true) {
					server.AcceptClient();
				}
			})) {
				IsBackground = true
			};
			serverThread.Start();

			string input = string.Empty;

			while (true) {
				try {
					Console.Write("\nEnter text to send to the server, or type \"quit\" to exit: ");
					input = Console.ReadLine() ?? "";
					Console.Write("\n");

					if (input.ToLower() == "quit") {
						break;
					}

					// Launch a client connection on a new thread
					Thread clientThread = new(new ThreadStart(async () => {
						Client client = new(Constants.LocalHost, Port);
						string result = await client.Write(input);
						Console.WriteLine($"[Statistics] {result}");
					}));
					clientThread.Start();

					await Task.Delay(50);
				}
				catch (Exception e) {
					Console.WriteLine(e.Message);
				}
			}

			server.Stop();
		}
	}
}