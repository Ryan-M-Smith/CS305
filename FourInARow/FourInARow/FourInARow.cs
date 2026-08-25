//
// Author: Ryan Smith
// Created: 9/10/24
// Filename: FourInARow.cs
// Description: The Four In A Row game model
//

namespace FourInARow {
	/// <summary>
	/// The game model
	/// </summary>
	public class FourInARow {
		private static Board board = new();
		private static char playerPiece;
		private static char cpuPiece;

		/// <summary>
		/// The player's turn
		/// </summary>
		/// <returns>The point where the player played their piece</returns>
		private static Point? PlayerTurn() {
			Console.WriteLine("Here is the current board:\n");
			ViewController.DisplayBoard(board);
			
			Point playedAt = new();
			int input;
			bool moveValid;

			do {
				Console.WriteLine("\nIt's your turn.");
				Console.WriteLine("0. Save game and exit");
				Console.WriteLine("1-6. Play your piece in the respective column");
				Console.Write(">>> ");

				try {
					input = int.Parse(Console.ReadLine() ?? " ");
				}
				catch (FormatException) {
					moveValid = false;
					continue;
				}

				if (input == 0) {
					return null;
				}
				else if (input < 0 || input > 6) {
					moveValid = false;
					continue;
				}

				try {
					playedAt = board.PlayPiece(playerPiece, input - 1);
					moveValid = true;
				}
				catch (ArgumentOutOfRangeException) {
					moveValid = false;

					ViewController.Clear();
					ViewController.DisplayBoard(board);

					Console.WriteLine("\nInvalid move, the column is full.");
				}
				
			} while (!moveValid);

			return playedAt;
		}

		/// <summary>
		/// The CPU's turn
		/// </summary>
		/// <returns>The point where the CPU played</returns>
		private static Point CPUTurn() {
			Console.WriteLine("Here is the current board:\n");
			ViewController.DisplayBoard(board);
			Console.Write("\n");

			Console.Write("It's the CPU's turn. Choosing a move...");
			Thread.Sleep(3000); // Simulated thinking

			Random rand = new();
			bool moveValid;
			Point playedAt = new();
			
			do {
				try {
					playedAt = board.PlayPiece(cpuPiece, rand.Next(0, 6)); // Randomly choose a column
					moveValid = true;
				}
				catch (ArgumentOutOfRangeException) {
					moveValid = false;
				}
			} while (!moveValid);

			return playedAt;
		}

		/// <summary>
		/// The main function
		/// </summary>
		public static void Main() {
			ViewController.DisplayWelcome();

			Console.WriteLine("1. New game");
			Console.WriteLine("2. Load game");

			Console.Write(">>> ");
			int result = int.Parse(Console.ReadLine() ?? "1");

			ViewController.Clear();
			ViewController.DisplayWelcome();

			if (result == 1) {
				Console.Write("\nEnter a symbol for your piece, then press enter to continue: ");
				playerPiece = char.Parse(Console.ReadLine() ?? "X");
				cpuPiece = (playerPiece == 'X')? 'O' : 'X';
			}
			else if (result == 2) {
				Console.WriteLine("Loading game...");
				Thread.Sleep(3000);
				GameData data = FileSystem.Load();
				playerPiece = data.Player;
				cpuPiece = data.CPU;
				board = new Board(data.Board!);
			}

			int winner = 0;
			bool earlyExit = false;

			bool playing = true;
			while (playing) {
				int turn = 0;
				Point? lastPlayed;
				board = new Board();

				do {
					if (Validator.IsTie(board)) {
						winner = 2;
						break;
					}

					ViewController.Clear();

					if (turn % 2 == 0) {
						lastPlayed = PlayerTurn();
					}
					else {
						lastPlayed = CPUTurn();
					}

					if (lastPlayed == null) {
						earlyExit = true;
					}

					turn++; // Switch turns
				} while (!earlyExit && !Validator.DidWin((Point)lastPlayed!, board));

				if (earlyExit) {
					ViewController.Clear();
					Console.WriteLine("\nGame saved.");
				}
				else {
					if (winner != 2) {
						winner = ((turn - 1) % 2 == 0)? 0 : 1;
					}

					// Display the winner
					ViewController.Clear();
					ViewController.DisplayBoard(board);
					Console.WriteLine("\nGame over");
					ViewController.DisplayWinner(winner);
				}

				// Prompt the player to play again
				Console.Write("\nWould you like to play again (y/n)? ");
				char answer = char.Parse(Console.ReadLine() ?? "n");
				playing = answer == 'y';
			}
		}
	}
}
