import sys
import os

parent_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.append(parent_dir)
from helper import import_data, check_valid_game, find_minimum_colors

data = import_data('2.txt')

red = 12
green = 13
blue = 14
sum = 0
for line in data.split('\n'):
    if line:
        valid = check_valid_game(red, green, blue, line)
        sum += valid
# print(sum)


sum = 0
for line in data.split('\n'):
    if line:
        red, green, blue = find_minimum_colors(line)
        power = red * green * blue
        sum += power
print(sum)