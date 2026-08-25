//
// Author: Ryan Smith
// Created: 11/11/24
// Filename: area.cpp
// Description: Calculate the area under a curve using the Monte Carlo method 
//
// -----------------------------------------------------------------------------
//
// Sample Run and Results (single-threaded)
//
// Enter rectangle dimensions for the area calculation
// A = h(n - m)
// h: 4
// m: 1
// n: 2
//
// Area = 2.3334999
// Program ran in 6588 ms
//
// -----------------------------------------------------------------------------
//
// Sample Run and Results (16 threads, max)
//
// Enter rectangle dimensions for the area calculation
// A = h(n - m)
// h: 4
// m: 1
// n: 2
//
// Area = 2.3331008
// Program ran in 1211 ms
//

#include <cstdlib>
#include <iomanip>
#include <iostream>

//
// On Windows, we time the threading operation using GetTickCount().
// On other platforms, std::chrono can be used for a cross-platform solution.
//
#ifdef WIN32
	#include <windows.h>
#else
	#include <chrono>
#endif

#include <omp.h>

using std::cout;
using std::cin;

//
// Constants
//
constexpr static int NUM_THREADS = 16;
constexpr static int NUM_TESTS = 500000000;

static inline float function(float x) {
	return x * x;
}

int monteCarlo(int height, int leftBound, int rightBound) {
	int inside = 0;

	for (int i = 0; i < NUM_TESTS / NUM_THREADS; i++) {
		// m <= x <= n
		float x = leftBound + static_cast<float>(std::rand()) / (RAND_MAX / (rightBound - leftBound));
		
		// y < h
		float y = static_cast<float>(std::rand()) / (RAND_MAX / height);
		
		// y < function(x) equals 1 when true, 0 when false
		inside += y < function(x);
	}

	return inside;
}

int main() {
	static int totalInside = 0;
	int threadID, height, leftBound, rightBound;

	//
	// Get rectangle dimensions
	//

	cout << "Enter rectangle dimensions for the area calculation\nA = h(n - m)\n";

	cout << "h: ";
	cin >> height;

	cout << "m: ";
	cin >> leftBound;

	cout << "n: ";
	cin >> rightBound;

	// Start timing
	#ifdef WIN32
		int start = GetTickCount();
	#else
		auto start = std::chrono::high_resolution_clock::now();
	#endif

	// Launch the threads
	#pragma omp parallel num_threads(NUM_THREADS) private(threadID)
  	{
		int inside = monteCarlo(height, leftBound, rightBound); // Find the number inside

		// Critical section
		#pragma omp critical
		totalInside += inside;
	}

	// Stop timing and calculate the duration
	#ifdef WIN32
		int end = GetTickCount();
		int duration = end - start;
	#else
		auto end = std::chrono::high_resolution_clock::now();
		int duration = std::chrono::duration_cast<std::chrono::milliseconds>(end - start).count();
	#endif

	// Calculate the area
	float area = static_cast<float>(totalInside) / NUM_TESTS * height * (rightBound - leftBound);

	cout << "\nArea = " << std::setprecision(8) << area << "\n";
	cout << "Program ran in " << duration << " ms"<< "\n";
}