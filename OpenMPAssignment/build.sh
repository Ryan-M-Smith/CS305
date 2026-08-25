#!/bin/bash

CXXFLAGS="-O3 -Wall -std=c++23"
LDFLAGS="/opt/homebrew/opt/libomp/lib"
LFLAGS="-Xpreprocessor -fopenmp -lomp"
INCLUDE_PATH="/opt/homebrew/opt/libomp/include"

clang++ $CXXFLAGS -I $INCLUDE_PATH -L $LDFLAGS main.cpp -o main $LFLAGS