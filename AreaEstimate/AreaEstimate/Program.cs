//

namespace AreaEstimate {
    class Program {
		private static int NumTests { get; set; }
        private static int NumThreads { get; set; } = 1;
		private static int TotalInside { get; set; }

		private static int Height { get; set; }
		private static int LeftBound { get; set; }
		private static int RightBound { get; set; }

        private static readonly object _lock = new();

		private static double Function(double x) => x * x;

		private static double Area => (double)TotalInside / NumTests * Height * (RightBound - LeftBound);

        private static void MonteCarlo() {
            Random rand = new();
            int inside = 0;

            for (int i = 0; i < NumTests / NumThreads; i++) {
				// m <= x <= n
                double x = rand.NextDouble() % (RightBound + 1 - LeftBound) + LeftBound;

				// y < h
                double y = rand.NextDouble() + rand.Next(0, Height);

				// (y < Function(x)) equals 1 when true, 0 when false
				inside += Convert.ToInt32(y < Function(x));
            }
            
			lock (_lock) {
				TotalInside += inside;
			}

        }
        public static void Main() {
			Console.WriteLine("Enter rectangle dimensions for the area calculation\nA = h(n - m)\n");

			Console.Write("h: ");
			Height = int.Parse(Console.ReadLine()!);

			Console.Write("m: ");
			LeftBound = int.Parse(Console.ReadLine()!);

			Console.Write("n: ");
			RightBound = int.Parse(Console.ReadLine()!);

			Console.Write("\nHow many tests should be done? ");
			NumTests = int.Parse(Console.ReadLine()!);

            int startTime = Environment.TickCount;
            MonteCarlo();

			//
            // Create a thread and variable for each thread by hand
            //

			// Thread t1 = new Thread(new ThreadStart(MonteCarlo));
            // t1.Start();
            
			// Thread t2 = new Thread(new ThreadStart(MonteCarlo));
            // t2.Start();
            
			//
			// Join the threads
			//

			// t1.Join();
            // t2.Join();
            
            Console.WriteLine($"\nArea = {Area}");
            
			int totalTime = Environment.TickCount - startTime;
            Console.WriteLine($"Finished in {totalTime} ms");
        }
    }
}