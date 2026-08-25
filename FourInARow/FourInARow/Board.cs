//
// Author: Ryan Smith
// Created: 9/10/24
// Filename: Board.cs
// Description: The game board
//

namespace FourInARow {
	public class Board {
		public const int Rows = 6;
		public const int Columns = 6;

		public const char DefaultVal = '*';

		private static readonly List<List<char>> _emptyBoard = new() {
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'}
		};

		private List<List<char>> _board = new() {
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'},
			new() {'*', '*', '*', '*', '*', '*'}
		};

		public List<List<char>> Data => _board;

		/// <summary>
		/// Allow updating and accessing the board via coordinate
		/// </summary>
		/// 
		/// <param name="x"> The x-coordinate </param>
		/// <param name="y"> The y-coordinate </param>
		/// 
		/// <returns>The character at location <c>(x, y)</c></returns>
		public char this[int x, int y] {
			get => _board[x][y];
			set => _board[x][y] = value;
		}

		/// <summary>
		/// Default constructor
		/// </summary>
		public Board() {}

		/// <summary>
		/// Create a new board from board data
		/// </summary>
		/// <param name="board"></param>
		public Board(List<List<char>> board) {
			_board = board;
		}

		/// <summary>
		/// Index the board with bounds checking
		/// </summary>
		/// 
		/// <param name="point">The point to access</param>
		/// 
		/// <returns>The piece at <c>point</c></returns>
		/// <exception cref="IndexOutOfRangeException">If the point is outside the bounds of the board</exception>
		public char At(Point point) {
			if (point.X < 0 || point.X >= Rows || point.Y < 0 || point.Y >= Columns) {
				throw new IndexOutOfRangeException($"The point ({point.X}, {point.Y}) exceeds the bounds of the board");
			}

			return this[point.X, point.Y];
		}

		/// <summary>
		/// Play a piece on the board. The piece will be placed in a given column at the lowest possible
		/// y-value to simulate dropping the piece into the board.
		/// </summary>
		/// 
		/// <param name="piece">The character to play</param>
		/// <param name="column">The column to play the piece in</param>
		///
		/// <exception cref="ArgumentOutOfRangeException">If the column chosen is full</exception>
		public Point PlayPiece(char piece, int column) {
			Console.WriteLine(this[0, column]);
			if (this[0, column] != DefaultVal) {
				throw new ArgumentOutOfRangeException();
			}

			int row;
			for (row = Rows - 1; row >= 0; row--) {
				if (this[row, column] == DefaultVal) {
					this[row, column] = piece;
					break;
				}
			}

			return new Point(row, column);
		}

		/// <summary>
		/// Clear the board
		/// </summary>
		public void Clear() => _board = _emptyBoard;
	}
}