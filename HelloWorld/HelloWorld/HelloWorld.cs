//
// Ryan Smith
// C# Hello World program 
// 8/27/24
//

using System;

class HelloWorld {

	// Constant array of names
	private static readonly string[] names = {
		"Tina", "Nate", "Maxime", "Rebecca", "Gabriel",
		"Taylor", "Paul", "Kate", "Jane", "Joe", "Bill",
		"Kyle", "Simon", "Petro"
	};
	
	public static void Main(string[] args) {
		Console.WriteLine("Hello, World!");

		// Display the names in the array
		foreach (string name in names) {
			Console.WriteLine("Hello, {0}", name);
		}
	}
}

/*
	Output:

	Hello, World!
	Hello, Tina
	Hello, Nate
	Hello, Maxime
	Hello, Rebecca
	Hello, Gabriel
	Hello, Taylor
	Hello, Paul
	Hello, Kate
	Hello, Jane
	Hello, Joe
	Hello, Bill
	Hello, Kyle
	Hello, Simon
	Hello, Petro
*/
