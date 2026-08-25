//
// Author: Ryan Smith
// Created: 9/10/24
// Filename: ViewController.cs
// Description: Display game information to the user through the console
//

namespace FourInARow {
	public class ViewController {
		private const string titleText = @"
 ______                 _                                   
|  ____|               (_)                                  
| |__ ___  _   _ _ __   _ _ __     __ _   _ __ _____      __
|  __/ _ \| | | | '__| | | '_ \   / _` | | '__/ _ \ \ /\ / /
| | | (_) | |_| | |    | | | | | | (_| | | | | (_) \ V  V / 
|_|  \___/ \__,_|_|    |_|_| |_|  \__,_| |_|  \___/ \_/\_/
";

		/// <summary>
		/// Display a welcome message
		/// </summary>
		public static void DisplayWelcome() {
			Console.WriteLine(titleText);
		}

		/// <summary>
		/// Display the current state of the board
		/// </summary>
		/// 
		/// <param name="board"></param>
		public static void DisplayBoard(Board board) {
			Console.WriteLine("  1 2 3 4 5 6  "); // Column guides
			Console.WriteLine("|-------------|"); // Top border

			foreach (var row in board.Data) {
				string line = string.Concat(
					row.Select((elem, val)  => val switch {
						0 					=> $"| {elem} ",
						Board.Columns - 1 	=> $"{elem} |",
						_ 					=> $"{elem} ",
					})
				);
				Console.WriteLine(line);
			}

			Console.WriteLine("|-------------|"); // Bottom border
		}

		/// <summary>
		/// Display the winner
		/// </summary>
		/// 
		/// <param name="result">
		/// The result to display
		/// 0: Player won
		/// 1: CPU won
		/// 2: Tie
		/// </param>
		public static void DisplayWinner(int result) {
			switch (result) {
				case 0:
					Console.WriteLine("\nCongratulations, you won!");
					break;
				
				case 1:
					Console.WriteLine("\nThe CPU won!");
					break;
				
				case 2:
					Console.WriteLine("\nIt's a tie!");
					break;
			}
		}

		/// <summary>
		/// Clear the console
		/// </summary>
		public static void Clear() => Console.Clear();
	}
}