//
// Author: Ryan Smith
// Created: 11/11/24
// Filename: id_numbers.cpp
// Description: Find the number of ID numbers that meet given critera
//
// -----------------------------------------------------------------------------
//
// Sample Run and Results (single-threaded)
//
// Number of valid IDs: 4775953
// Program ran in 102 ms
//
// -----------------------------------------------------------------------------
//
// Sample Run and Results (16 threads, max)
//
// Number of valid IDs: 4775953
// Program ran in 20 ms
//

#include <iostream>
#include <cmath>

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

constexpr static int NUM_THREADS  = 16;
constexpr static int MIN_ID_NUM   = 1000000;
constexpr static int MAX_ID_NUM   = 9999999;
const 	  static int SECTION_SIZE = std::ceil(9000000 / NUM_THREADS);

int sumDigits(int number) {
	int sum = 0;

	while (number != 0) {
		sum += number % 10;
		number /= 10;
	}

	return sum;
}

bool hasConsecutiveDigits(int number) {
	while (number != 0) {
		uint8_t first = number % 10;
		uint8_t second = (number / 10) % 10;

		if (first == second) {
			return true;
		}

		number /= 10;
	}

	return false;
}

bool isValid(int id) {
	//
	// Requirements for valid ID numbers:
	// 	 * Must be 7 digits
	// 	 * Must not start with zero
	// 	 * Cannot have two consecutive digits
	// 	 * The sum of the digits cannot be 7, 11, or 13
	//

	int sum = sumDigits(id);

	return (
		id >= MIN_ID_NUM && id <= MAX_ID_NUM && 	// Requirements 1 and 2
		!hasConsecutiveDigits(id) && 				// Requirement 3
		sum != 7 && sum != 11 && sum != 13 			// Requirement 4
	);
}

int main() {
	static int totalValid = 0;

	// Start timing
	#ifdef WIN32
		int start = GetTickCount();
	#else
		auto start = std::chrono::high_resolution_clock::now();
	#endif

	// Parallelize using reduction
	#pragma omp parallel for reduction(+:totalValid) num_threads(NUM_THREADS)
  	{
		for (int threadID = 0; threadID < NUM_THREADS; threadID++) {
			int start = MIN_ID_NUM + threadID * SECTION_SIZE;
			int end = std::min(start + SECTION_SIZE, MAX_ID_NUM + 1);
			int validIDs = 0;

			for (int i = start; i < end; i++) {
				validIDs += isValid(i);
			}

			totalValid += validIDs;
		}
	}

	// Stop timing and calculate the duration
	#ifdef WIN32
		int end = GetTickCount();
		int duration = end - start;
	#else
		auto end = std::chrono::high_resolution_clock::now();
		int duration = std::chrono::duration_cast<std::chrono::milliseconds>(end - start).count();
	#endif

	cout << "Number of valid IDs: " << totalValid << "\n";
	cout << "Program ran in " << duration << " ms"<< "\n";
}