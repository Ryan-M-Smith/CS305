namespace BucketSort {
    class Program {
        private const int N = 10000000; //number of elements in the array as well as range of data
        private const int Nthreads = 16; //number of threads--BE SURE TO ADJUST
        private static int[]? x; //original array
        private static int[][]? buckets; //buckets that are then sorted point here, indexed by thread number
        private static int threadNo = 0;
        private static readonly object locker = new(); // critical section control

        private static void BucketSort() {
            int myThreadNo;
            int myN = N / Nthreads; 

            //assuming a  reasonable uniformity of bucket sizes 20% larger bucket size should work most of the time
            int[] myX = new int[(int)(myN * 1.2)]; // a local copy of the thread's data to sort
            int myLowRange;
            int myHighRange;

            lock (locker) {
                myThreadNo = threadNo++; // get my thread number and increment for the next thread
            }

            myLowRange = myThreadNo * myN;
            myHighRange = (myThreadNo + 1) * myN - 1;

            // now get our data from original array and establish the exact N locally
            // if there's memory contention, it's here as each thread is walking down the array.
            int myExactN = 0;

			int reverse = myThreadNo % 2;			  // All odd-numbered threads read the array in reverse
			int start   = reverse * (N - 1); 		  // When reverse == 1, start at N - 1, otherwise start at 0
			int end 	= (1 - reverse) * N; 		  // When reverse == 1, end at 0, otherwise end at N
			int change  = (int)Math.Pow(-1, reverse); // When reverse == 1, Subtract 1 on each iteration, otherwise add 1

			// When reverse == 1, loop while -i < 0, otherwise loop while i < N
            for (int i = start; change * i < end; i += change) {
                if (x![i] >= myLowRange && x[i] < myHighRange) {
					myX[myExactN++] = x[i];
				}
            }

            Array.Sort(myX, 0, myExactN);// assume it's using a reasonably fast sort.
            Array.Resize(ref myX, myExactN);//send back an array that is exactly the data size
            buckets![myThreadNo] = myX;
        }

        private static void Main() {
            x = new int[N];
            buckets = new int[Nthreads][];
            Random rand = new();
            int StartTick = Environment.TickCount;

            for (int i = 0; i < N; i++) {
                x[i] = rand.Next(N);
            }
			
            int EndPopTick = Environment.TickCount;
            Console.WriteLine($"Populated array in {EndPopTick - StartTick} ticks.");

            //BucketSort();
            Thread t0 = new Thread(new ThreadStart(BucketSort));
            t0.Start();
            Thread t1 = new Thread(new ThreadStart(BucketSort));
            t1.Start();
			Thread t2 = new Thread(new ThreadStart(BucketSort));
            t2.Start();
            Thread t3 = new Thread(new ThreadStart(BucketSort));
            t3.Start();
			Thread t4 = new Thread(new ThreadStart(BucketSort));
            t4.Start();
            Thread t5 = new Thread(new ThreadStart(BucketSort));
            t5.Start();
			Thread t6 = new Thread(new ThreadStart(BucketSort));
            t6.Start();
            Thread t7 = new Thread(new ThreadStart(BucketSort));
            t7.Start();
			Thread t8 = new Thread(new ThreadStart(BucketSort));
            t8.Start();
            Thread t9 = new Thread(new ThreadStart(BucketSort));
            t9.Start();
			Thread t10 = new Thread(new ThreadStart(BucketSort));
            t10.Start();
            Thread t11 = new Thread(new ThreadStart(BucketSort));
            t11.Start();
			Thread t12 = new Thread(new ThreadStart(BucketSort));
            t12.Start();
            Thread t13 = new Thread(new ThreadStart(BucketSort));
            t13.Start();
			Thread t14 = new Thread(new ThreadStart(BucketSort));
            t14.Start();
            Thread t15 = new Thread(new ThreadStart(BucketSort));
            t15.Start();
            
			t0.Join();
            t1.Join();
			t2.Join();
            t3.Join();
			t4.Join();
            t5.Join();
			t6.Join();
            t7.Join();
			t8.Join();
            t9.Join();
			t10.Join();
            t11.Join();
			t12.Join();
            t13.Join();
			t14.Join();
            t15.Join();

            Console.WriteLine($"Sorted array in {Environment.TickCount - EndPopTick} ticks.\n");
            for (int i=0; i < 10; i++) {
                Console.Write($"{buckets[0][i]} ");
            }

            Console.Write("...");
            int endInx = buckets[Nthreads - 1].Length;
            for (int i = endInx - 10; i < endInx; i++) {
                Console.Write($"{buckets[Nthreads-1][i]} ");
            }

            Console.Write("\n\nBucket sizes: ");
			foreach (int[] bucket in buckets) {
				Console.Write($"{bucket.Length} ");
			}
			Console.Write("\n");
        }
    }
}