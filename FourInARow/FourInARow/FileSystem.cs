//
// Author: Ryan Smith
// Created: 9/22/24
// Filename: FileSystem.cs
// Description: Facilitate saving and loading the game
//

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FourInARow {
		/// <summary>
		/// Game data to serialize into JSON and save in a file
		/// </summary>
		public class GameData {
			/// <summary>
			/// The Player's piece
			/// </summary>
			[JsonPropertyName("player")]
			public char Player {get; set;}

			/// <summary>
			/// The CPU's piece
			/// </summary>
			[JsonPropertyName("cpu")]
			public char CPU {get; set;}

			/// <summary>
			/// The current game board state
			/// </summary>
			[JsonPropertyName("board")]
			public List<List<char>>? Board {get; set;} = null;
		}

		public class FileSystem {
			private const string path = "bin/save.json";

			public static void Save(char playerPiece, char cpuPiece, Board board) {
				var data = new GameData {
					Player 	= playerPiece,
					CPU 	= cpuPiece,
					Board 	= board.Data
				};

            	JsonSerializerOptions options = new() {
					WriteIndented = true,
					PropertyNameCaseInsensitive = true
				};
				string jsonData = JsonSerializer.Serialize(data, options);
				File.WriteAllText(path, jsonData);
			}

			public static GameData Load() {
				string jsonData = File.ReadAllText(path);
				GameData data = 
					JsonSerializer.Deserialize<GameData>(jsonData) ??
					throw new IOException("Failed to read saved game data.");
				
				return data;
        }
    };
}