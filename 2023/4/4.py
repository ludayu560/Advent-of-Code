import sys
import os
import copy

parent_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.append(parent_dir)
from helper import import_data

input = import_data('4.txt')

def parse_data(puzzle_input):
    data = []
    for line in puzzle_input.splitlines():
        elem = line.split()
        vbar = elem.index("|")
        card = elem[1].rstrip(":")
        have = set(elem[2:vbar])
        want = set(elem[vbar + 1 :])
        data.append((card, len(have & want)))
    return data

def part1(data):
    return sum([1 << wins >> 1 for _, wins in data])

def part2(data):
    score = [1] * len(data)
    for c, (_, wins) in enumerate(data):
        i, j = c + 1, c + 1 + wins
        score[i:j] = [x + score[c] for x in score[i:j]]
    return sum(score)

print(part2(parse_data(input)))