//
// Author: Ryan Smith
// Created: 9/14/24
// Filename: Validator.cs
// Description: Determine if someone won the game
//

namespace FourInARow {
	public class Validator {
		private enum Directions {Up, Down, Left, Right, UpLeft, DownLeft, UpRight, DownRight};

		/// <summary>
		/// Determine if the player who just played a given piece won the game
		/// </summary>
		/// 
		/// <param name="point">The coordinates of the recently played piece</param>
		/// <param name="board">The board to check</param>
		/// 
		/// <returns><c>true</c> if the play resulted in a win, <c>false</c> othwerwise</returns>
		public static bool DidWin(Point point, Board board) {
			char piece = board.At(point);

			int horizontalCount = CountPiece(point, piece, Directions.Left, board) + CountPiece(point, piece, Directions.Right, board) + 1;
			int verticalCount = CountPiece(point, piece, Directions.Up, board) + CountPiece(point, piece, Directions.Down, board) + 1;
			int diag1Count = CountPiece(point, piece, Directions.UpLeft, board) + CountPiece(point, piece, Directions.DownRight, board) + 1;
			int diag2Count = CountPiece(point, piece, Directions.DownLeft, board) + CountPiece(point, piece, Directions.UpRight, board) + 1;

			return (
				horizontalCount == 4 ||
				verticalCount 	== 4 ||
				diag1Count 		== 4 ||
				diag2Count		== 4
			);
		}

		/// <summary>
		/// Check if the game is a tie.
		/// 
		/// Assuming the gmae board has just been checked for a winner and none was found, if the topmost
		/// row is full before another player makes a move, the board is full and the game can be considered a tie.
		/// </summary>
		/// 
		/// <param name="board"></param>
		/// <returns><c>true</c> if the game is a tie, <c>false</c> otherwise</returns>
		public static bool IsTie(Board board) => board.Data[0].All(elem => elem != Board.DefaultVal);

		/// <summary>
		/// Recursively calculate the number of consecutive pieces after the starting piece in a given direction
		/// </summary>
		/// 
		/// <param name="point">The starting point</param>
		/// <param name="piece">The piece to search for</param>
		/// <param name="direction">The direction to search in</param>
		/// <param name="board">The board to search on</param>
		/// 
		/// <returns>The number of consecutive pieces after the starting piece in the given direction</returns>
		/// <exception cref="NotImplementedException">Filler for the default switch case, which should never get used</exception>
		private static int CountPiece(Point point, char piece, Directions direction, Board board) {
			Point nextPoint = direction switch {
                Directions.Up 			=> new Point(point.X - 1, point.Y),
                Directions.Down 		=> new Point(point.X + 1, point.Y),
                Directions.Left 		=> new Point(point.X, 	  point.Y - 1),
                Directions.Right 		=> new Point(point.X, 	  point.Y + 1),
                Directions.UpLeft 		=> new Point(point.X - 1, point.Y - 1),
                Directions.DownLeft 	=> new Point(point.X + 1, point.Y - 1),
                Directions.UpRight 		=> new Point(point.X - 1, point.Y - 1),
                Directions.DownRight 	=> new Point(point.X + 1, point.Y + 1),
				_ 						=> throw new NotImplementedException() // This case should never occur
            };
			
			try {
				if (board.At(nextPoint) != piece) {
					return 0; // We don't want this piece, don't count it and stop recursion
				}
			}
			catch (IndexOutOfRangeException) {
				return 0; // If the function tries to index out of range, we can't traverse any farther in that direction
			}

			// Recursively calculate the number of pieces in this direction 
            return CountPiece(nextPoint, piece, direction, board) + 1;
		}
	}
}