//
// Author: Ryan Smith
// Created: 9/15/24
// Filename: Point.cs
// Description: An (x, y) ordered pair
//

namespace FourInARow {
	public readonly struct Point(int x, int y) {
		public readonly int X = x;
		public readonly int Y = y;
    }
}