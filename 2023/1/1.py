import sys
import os

parent_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.append(parent_dir)
from helper import find_first_digit, import_data, find_numbers_in_string

data = import_data('1.txt')

# find the first and last digit of each line of input
# sum = 0
# for line in data.split('\n'):
#     if line:
#         first, i = find_first_digit(line)
#         line = line[::-1]
#         last, i = find_first_digit(line)
#         number = int(first + last)
#         sum += number
# print(sum)

sum = 0
for line in data.split('\n'):
    if line:
        numbers = find_numbers_in_string(line)
        print(line)
        print(numbers)
        increment = int(numbers[0]['number'] + numbers[-1]['number'])
        print(increment)
        sum += increment
print(sum)