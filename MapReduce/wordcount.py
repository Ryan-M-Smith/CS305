#
# Author: Ryan Smith
# Created: 11/20/24
# Filename: wordcount.py
# Description: Use a map reduce algorithm to count word appearances in a file
#

import string, sys
from typing import Any, Iterator, Literal

#
# NOTE: Because the pipes module has been deprecated since Python 3.11
# and removed in Python 3.13, this file must be run with Python 3.12
# or earlier.
#
try:
    from mrjob.job import MRJob
except ModuleNotFoundError as error:
    print("Because the pipes module has been deprecated since Python 3.11 "
        "and removed in\nPython 3.13, this file must be run with Python 3.12 "
        "or earlier.\n\nAborting."
    )
    
    exit()

class WordCount(MRJob):
    """ Count words in a given input file. """
    
    def mapper(self, _: Any, line: str) -> Iterator[tuple[str, Literal[1]]]:
        for word in line.split():
            # Treat words as lowercase, without trailing punctuation 
            yield (word.lower().rstrip(string.punctuation), 1)
    
    def reducer(self, word: str, counts: list[int]) -> Iterator[tuple[str, int]]:
        yield (word, sum(counts))

if __name__ == "__main__":
    sys.exit(WordCount.run()) # Run the algorithm