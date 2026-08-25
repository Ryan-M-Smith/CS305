//
// Author: Ryan Smith
// Created: 11/18/24
// Filename: main.cpp
// Description: Calculate the sum of an array of integers using both serial and parallel approaches
//

#include <cmath>
#include <cstdlib>
#include <ctime>
#include <iostream>

#include <omp.h>

using std::cout;

long long sum(int* input, std::size_t size) {
	long long sum = 0;

	for (int i = 0; i < size; i++) {
		sum += input[i];
	}

	return sum;
}

long long sum(int* input, std::size_t size, int numThreads) {
	long long sum = 0;
	const int SECTION_SIZE = size / numThreads;

	omp_set_num_threads(numThreads); // Set the OMP_NUM_THREADS environment variable

	#pragma omp parallel for reduction(+:sum)
	{
		// Evenly split the array among the available threads
		for (int threadID = 0; threadID < numThreads; threadID++) {
			int start = threadID * SECTION_SIZE;
			int end = std::min(start + SECTION_SIZE, static_cast<int>(size) + 1);
			int partialSum = 0;

			// Sum each the section
			for (int i = start; i < end; i++) {
				sum += input[i];
			}

			#pragma omp critical
			sum += partialSum;
		}
	}

	return sum;
}

int main() {
	constexpr static size_t INPUT_SIZE = 1000000;
	omp_wtime_t start, end;

	//
	// Populate an array of size 1,000,000 with random integers
	//

	cout << "Populating input array...";

	int input[INPUT_SIZE];
	srand(static_cast<unsigned int>(time(0))); // Seed the random number generator

	start = omp_get_wtime();

	// Fill the array
	for (int i = 0; i < INPUT_SIZE; i++) {
		input[i] = rand();
	}

	end = omp_get_wtime();

	cout << "Done (" << end - start << "s)\n";

	cout << "\nSumming the array\n\n";

	//
	// Sum the integers in the array using a serial solution
	//

	cout << "Serial solution...";

	start = omp_get_wtime();
	long long serialSum = sum(input, INPUT_SIZE);
	end = omp_get_wtime();

	cout << "Done (" << end - start << "s)\n";
	cout << "Sum: " << serialSum << "\n";

	//
	// Sum the integers in the array using a parallel solution with OpenMP
	//

	cout << "\nParallel solution...";

	start = omp_get_wtime();
	long long parallelSum = sum(input, INPUT_SIZE, 32);
	end = omp_get_wtime();

	cout << "Done (" << end - start << "s)\n";
	cout << "Sum: " << parallelSum << "\n";

	return 0;
}