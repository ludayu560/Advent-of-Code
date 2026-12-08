import sys
import os

parent_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.append(parent_dir)
from helper import import_data

input = import_data('5.txt')

def parse_data(input):
    input = input.split('\n')
    seeds = input.pop(0).split(' ')[1:]
    input.pop(0)
    dictionary = []
    k = 0
    for i, line in enumerate(input):
        if line == '':
            k += 1
            continue
        elif "-to-" in line:
            index = line.index("-to-")
            dictionary.append({"from": line[:index], "to": line[index+4:].replace(" map:", ""), "ranges": []})
        else:
            line = line.split(' ')
            destination = range(int(line[0]), int(line[0]) + int(line[2]))
            source = range(int(line[1]), int(line[1]) + int(line[2]))
            dictionary[k]["ranges"].append({"destination": destination, "source": source})
    return seeds, dictionary

def part1(seeds, dictionary, start):
    seeds = [int(x) for x in seeds]
    new = []
    name = start
    ranges = []

    for d in dictionary:
        if d['from'] == name:
            ranges = d['ranges']
            name = d['to']
            break

    remaining_seeds = list(seeds)
    for s in seeds:
        for r in ranges:
            if s in r['source']:
                remaining_seeds.remove(s)
                new.append(r['destination'][s - r['source'][0]])

    new += remaining_seeds

    if name == 'location':
        return new, dictionary, name
    else:
        return part1(new, dictionary, name)

def convert_seeds_to_range(seeds):
    seeds = [int(x) for x in seeds]
    ranges = []
    for i in range(len(seeds)):
        curr = seeds[i]
        if i % 2 == 0:
            ranges.append(range(curr, curr + seeds[i+1]))
    return ranges

seeds = parse_data(input)[0]
dict = parse_data(input)[1]
s, seeds2, part_2 = 0, [], []
seeds2 = convert_seeds_to_range(seeds)
candidate = 0

# # Updated reverse_mapping function to work with the new dict structure
def reverse_mapping(candidate: int, maps: list) -> bool:
    for step in range(len(maps) - 1, -1, -1):  # Iterate through each step in reverse
        for d in maps[step]['ranges']:
            if candidate in d['source']:  # Check if candidate is within the source range
                # Calculate the reverse mapping
                offset = candidate - d['source'].start
                candidate = d['destination'].start + offset
                break  # Exit the inner loop once a match is found

    for seed_range in seeds2:
        if candidate in seed_range:  # Check if the candidate falls within any seed range
            return True

    return False

# The loop to find part_2
candidate = 0  # Start with an initial candidate value
while True:
    if not reverse_mapping(candidate, dict):  # Check the reverse mapping for each candidate
        candidate += 1
    else:
        part_2 = candidate  # Found the candidate that satisfies the condition
        break

print(part_2)



# while True:
#     if not reverse_mapping(candidate, dict): candidate+=1
#     else: part_2 = candidate; break

# print(part_2)


# seed_ranges = convert_seeds_to_range(seeds)
# seeds = [seed for range in seed_ranges for seed in range]
# res = part1(seeds, dict, 'seed')
# print(min(res[0]))
# print(convert_seeds_to_range(seeds))