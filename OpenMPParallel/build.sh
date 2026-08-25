#!/bin/bash

CXXFLAGS="-O3 -Wall -std=c++23"
LDFLAGS="/opt/homebrew/opt/libomp/lib"
LFLAGS="-Xpreprocessor -fopenmp -lomp"
INCLUDE_PATH="/opt/homebrew/opt/libomp/include"

clang++ $CXXFLAGS -I $INCLUDE_PATH -L $LDFLAGS area.cpp -o area $LFLAGS 			# area.cpp
clang++ $CXXFLAGS -I $INCLUDE_PATH -L $LDFLAGS id_numbers.cpp -o idnumbers $LFLAGS	# id_numbers.cpp