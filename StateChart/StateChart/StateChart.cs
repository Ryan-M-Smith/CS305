//
// Author: Ryan Smith
// Created: 10/2/24
// Filename: StateChart.cs
// Description: Start the state chart traversal process
//
namespace StateChart {
	public class StateChart {
		static void Main() {
			StateController controller = new();

			do {
				Console.Write("\nEnter an event (a-f): ");
				char _event = (Console.ReadLine() ?? string.Empty).ToLower()[0];
				Console.Write("\n");

				switch (_event) {
					case 'a':
						controller.Event_a();
						break;
					
					case 'b':
						controller.Event_b();
						break;
					
					case 'c':
						controller.Event_c();
						break;
					
					case 'd':
						controller.Event_d();
						break;
					
					case 'e':
						controller.Event_e();
						break;
					
					case 'f':
						controller.Event_f();
						break;
					
					default:
						Console.WriteLine("Invalid Event");
						break;
				}
			} while (!controller.IsFinalState);
		} 
	}
}