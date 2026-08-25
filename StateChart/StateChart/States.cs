//
// Author: Ryan Smith
// Created: 10/2/24
// Filename: States.cs
// Description: The states expressed on the state chart
//

namespace StateChart {
	/// <summary>
	/// Control traversal through the state chart
	/// </summary>
	public class StateController {
		/// <summary>
		/// Whether or not the current state is the final state
		/// </summary>
		public bool IsFinalState { get; private set; } = false;
		
		/// <summary>
		/// The state which the current state is enclosed in
		/// </summary>
		public string OuterState { get; private set; } = "A";

		/// <summary>
		/// The current state
		/// </summary>
		public string CurrentState { get; private set; } = string.Empty;

		/// <summary>
		/// Specific states that operate in parallel
		/// </summary>
		public readonly string[] ParallelStates = ["D", "E", "F"];

		/// <summary>
		/// The states of substates within the parallel states
		/// </summary>
		public string[] ParallelSubStates = [string.Empty, string.Empty, string.Empty];

		/// <summary>
		/// Create a new state controller.
		/// 
		/// Calling the constructor automatically traverses to the initial state, state A. 
		/// </summary>
		public StateController() => GoState_A();

		/// <summary>
		/// Log the current location within the traversal, along with a timestamp
		/// </summary>
		private void PrintLocation() {
			string timestamp = DateTime.Now.ToString("[yyyy-mm-dd: hh:mm:ss]");
			Console.WriteLine($"{timestamp} Entered state {CurrentState}");
		}

		/// <summary>
		/// Log the current parallel location within the traversal, along with a timestamp
		/// </summary>
		/// <param name="state">The parallel state to log</param>
		private void PrintParallelLocation(int state) {
			string timestamp = DateTime.Now.ToString("[yyyy-mm-dd: hh:mm:ss]");
			Console.WriteLine($"{timestamp} Parallel State {ParallelStates[state]}: Entered state {ParallelSubStates[state]}");
		}

		//
		// States
		//

		/// <summary>
		/// Traverse to state <c>A</c>
		/// </summary>
		private void GoState_A() {
			CurrentState = "A";

			PrintLocation();
			GoState_B();
		}

		/// <summary>
		/// Traverse to state <c>B</c>
		/// </summary>
		private void GoState_B() {
			OuterState = CurrentState = "B";

			PrintLocation();
			GoState_4();
		}

		/// <summary>
		/// Traverse to state <c>C</c>
		/// </summary>
		private void GoState_C() {
			OuterState = CurrentState = "C";

			PrintLocation();
			GoState_7();
		}

		/// <summary>
		/// Traverse to state <c>D</c>
		/// </summary>
		private void GoState_D() {
			CurrentState = "D";

			PrintLocation();
			GoState_9();
		}

		/// <summary>
		/// Traverse to state <c>E</c>
		/// </summary>
		private void GoState_E() {
			CurrentState = "E";

			PrintLocation();
			GoState_11();
		}

		/// <summary>
		/// Traverse to state <c>F</c>
		/// </summary>
		private void GoState_F() {
			CurrentState = "F";

			PrintLocation();
			GoState_13();
		}

		/// <summary>
		/// Traverse to state <c>H</c>. State <c>H</c> is the final state.
		/// </summary>
		private void GoState_H() {
			OuterState = "B";
			CurrentState = "H";
			IsFinalState = true;

			PrintLocation();
			Console.WriteLine("\nFinal state. Exiting program.");
		}

		/// <summary>
		/// Traverse to state <c>3</c>
		/// </summary>
		private void GoState_3() {
			OuterState = "A";
			CurrentState = "3";
			PrintLocation();
		}

		/// <summary>
		/// Traverse to state <c>4</c>
		/// </summary>
		private void GoState_4() {
			CurrentState = "4";
			PrintLocation();
		}

		/// <summary>
		/// Traverse to state <c>5</c>
		/// </summary>
		private void GoState_5() {
			if (CurrentState == "3") {
				OuterState = "B"; // Moving to state 5 moves the outer state to B
			}

			CurrentState = "5";

			PrintLocation();
		}

		/// <summary>
		/// Traverse to state <c>6</c>
		/// </summary>
		private void GoState_6() {
			OuterState = CurrentState = "6";

			PrintLocation();

			// Activate the three parallel states
			GoState_D();
			GoState_E();
			GoState_F();
		}

		/// <summary>
		/// Traverse to state <c>7</c>
		/// </summary>
		private void GoState_7() {
			OuterState = "C";
			CurrentState = "7";
			PrintLocation();
		}

		/// <summary>
		/// Traverse to state <c>8</c>
		/// </summary>
		private void GoState_8() {
			ParallelSubStates[0] = "8";
			PrintParallelLocation(0);
		}

		/// <summary>
		/// Traverse to state <c>9</c>
		/// </summary>
		private void GoState_9() {
			ParallelSubStates[0] = "9";
			PrintParallelLocation(0);
		}

		/// <summary>
		/// Traverse to state <c>10</c>
		/// </summary>
		private void GoState_10() {
			ParallelSubStates[1] = "10";
			PrintParallelLocation(1);
		}

		/// <summary>
		/// Traverse to state <c>11</c>
		/// </summary>
		private void GoState_11() {
			ParallelSubStates[1] = "11";
			PrintParallelLocation(1);
		}

		/// <summary>
		/// Traverse to state <c>12</c>
		/// </summary>
		private void GoState_12() {
			ParallelSubStates[2] = "12";
			PrintParallelLocation(2);
		}

		/// <summary>
		/// Traverse to state <c>13</c>
		/// </summary>
		private void GoState_13() {
			ParallelSubStates[2] = "13";
			PrintParallelLocation(2);
		}

		//
		// Events
		//

		/// <summary>
		/// Attempt to follow event <c>a</c>
		/// </summary>
		public void Event_a() {
			//
			// Handle parallel events
			//
			if (OuterState == "6") {
				if (ParallelSubStates[0] == "9") {
					GoState_8();
				}
				else {
					Console.WriteLine("Parallel State D: Cannot follow event \"a\" here");
				}

				Console.WriteLine("Parallel State E: Cannot follow event \"a\" here");
				
				if (ParallelSubStates[2] == "12") {
					GoState_13();
				}
				else {
					Console.WriteLine("Parallel State F: Cannot follow event \"a\" here");
				}
				
				return;
			}

			//
			// Handle sequential events
			//
			switch (CurrentState) {
				case "5":
					GoState_4();
					break;
				
				case "6":
					GoState_8();
					GoState_13();
					break;
				
				default:
					Console.WriteLine("Cannot follow event \"a\" here");
					break;
			}
		}
		
		/// <summary>
		/// Attempt to follow event <c>a</c>
		/// </summary>
		public void Event_b() {
			//
			// Handle parallel events
			//
			if (OuterState == "6") {
				if (ParallelSubStates[0] == "8") {
					GoState_9();
				}
				else {
					Console.WriteLine("Parallel State D: Cannot follow event \"b\" here");
				}

				Console.WriteLine("Parallel State E: Cannot follow event \"b\" here");
				Console.WriteLine("Parallel State F: Cannot follow event \"b\" here");

				return;
			}

			//
			// Handle sequential events
			//
			switch (CurrentState) {
				case "4":
					GoState_5();
					break;
				
				case "7":
					GoState_H();
					break;
				
				default:
					Console.WriteLine("Cannot follow event \"b\" here");
					break;
			}
		}

		/// <summary>
		/// Attempt to follow event <c>c</c>
		/// </summary>
		public void Event_c() {
			//
			// Handle parallel events. Event c can only be followed within parallel states D, E, and F. 
			//
			if (OuterState == "6") {
				Console.WriteLine("Parallel State D: Cannot follow event \"c\" here");

				if (ParallelSubStates[1] == "10") {
					GoState_11();
				}
				else if (ParallelSubStates[1] == "11") {
					GoState_10();
				}

				if (ParallelSubStates[2] == "13") {
					GoState_12();
				}
				else {
					Console.WriteLine("Parallel State F: Cannot follow event \"c\" here");
				}
			}
			else {
				Console.WriteLine("Cannot follow event \"c\" here");
			}
		}

		/// <summary>
		/// Attempt to follow event <c>d</c>
		/// </summary>
		public void Event_d() {
			if (OuterState == "B") {
				GoState_3();
			}
			else if (OuterState == "6") {
				GoState_7();
			}
			else {
				switch (CurrentState) {
					case "6":
						GoState_7();
						break;
					
					default:
						Console.WriteLine("Cannot follow event \"d\" here");
						break;
				}
			}
		}

		/// <summary>
		/// Attempt to follow event <c>e</c>
		/// </summary>
		public void Event_e() {
			//
			// Handle parallel events
			//
			if (OuterState == "6") {
				Console.WriteLine("Parallel State D: Cannot follow event \"e\" here");
				Console.WriteLine("Parallel State E: Cannot follow event \"e\" here");
				Console.WriteLine("Parallel State F: Cannot follow event \"e\" here");
				return;
			}

			//
			// Handle sequential events
			//
			switch (CurrentState) {
				case "3":
					GoState_5();
					break;
				
				case "7":
					GoState_6();
					break;
				
				default:
					Console.WriteLine("Cannot follow event \"e\" here");
					break;
			}
		}
		
		/// <summary>
		/// Attempt to follow event <c>f</c>
		/// </summary>
		public void Event_f() {
			if (OuterState == "B") {
				GoState_C();
			}
			else if (OuterState == "6") {
				// Event f is not valid within parallel events
				Console.WriteLine("Parallel State D: Cannot follow event \"f\" here");
				Console.WriteLine("Parallel State E: Cannot follow event \"f\" here");
				Console.WriteLine("Parallel State F: Cannot follow event \"f\" here");
			}
			else {
				Console.WriteLine("Cannot follow event \"f\" here");
			}
		}
	}
}