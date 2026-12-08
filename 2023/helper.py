NUMBERS = ['one', 'two', 'three', 'four', 'five', 'six', 'seven', 'eight', 'nine']

# imports data
def import_data(filename):
    with open(filename, 'r') as file:
        data = file.read()
    return data

# helper function to find the first digit in a string
# assumes that there is at least one digit in the string
def find_first_digit(string):
    for index, char in enumerate(string):
        if char.isdigit():
            return char, index
    return 0, 0

def convert_to_digit(string):
    if string in NUMBERS:
        return str(NUMBERS.index(string) + 1)

def find_numbers_in_string(string):
    numbers_found = []

    # Check for each textual number in the string
    for number_text in NUMBERS:
        start = 0
        while start < len(string):
            index = string.find(number_text, start)
            if index == -1:  # No more occurrences found
                break
            number = convert_to_digit(number_text)
            numbers_found.append({"number": number, "index": index})
            start = index + 1  # Move past this occurrence

    # Check for and build multi-digit numbers
    current_number = ""
    current_index = -1
    for index, char in enumerate(string):
        if char.isdigit():
            if current_number == "":
                current_index = index  # Start of a new number
            current_number += char
        elif current_number:
            # End of the current number
            numbers_found.append({"number": current_number, "index": current_index})
            current_number = ""

    if current_number:
        for i in range(len(current_number)):
            numbers_found.append({"number": current_number, "index": current_index + i})

    # Sort the found numbers by their index
    numbers_found.sort(key=lambda x: x['index'])
    # print(numbers_found)
    return numbers_found


# Game structure is defined as {id: 0, games: [{red: 0, green: 0, blue: 0}]
def split_games(line):
    found_games = {}
    line = line.replace('Game ', '')
    id = line[:line.find(':')]
    line = line[line.find(':')+1:]
    games = line.split(';')
    found_games['id'] = int(id)
    found_games['games'] = []

    for game in games:
        red = 0
        green = 0
        blue = 0
        for color in game.split(','):
            if 'red' in color:
                red = find_numbers_in_string(color)[0]['number']
            if 'green' in color:
                green = find_numbers_in_string(color)[0]['number']
            if 'blue' in color:
                blue = find_numbers_in_string(color)[0]['number']
        found_games["games"].append({'red': int(red), 'green': int(green), 'blue': int(blue)})    
    return found_games

# given a game, returns the id if it is valid. otherwise 0
def check_valid_game(red, green, blue, line):
    valid = True
    games = split_games(line)
    for game in games['games']:
        if game['red'] <= red and game['green'] <= green and game['blue'] <= blue:
            continue
        else:
            valid = False
    if valid:
        return games['id']
    else:
        return 0
    
# returns the minimum number of colors needed to play all rounds of a game
def find_minimum_colors(line):
    games = split_games(line)
    red = 0
    green = 0
    blue = 0
    for game in games['games']:
        if game['red'] > red:
            red = game['red']
        if game['green'] > green:
            green = game['green']
        if game['blue'] > blue:
            blue = game['blue']
    return (red, green, blue)

# returns multi-digit numbers in a line. modified to assign the number to all indices the number takes up. 
def find_part_numbers(string):
    numbers_found = []
    current_number = ""
    current_index = -1

    for index, char in enumerate(string):
        if char.isdigit():
            if current_number == "":
                current_index = index  # Start of a new number
            current_number += char
        elif current_number:
            # End of the current number
            for i in range(len(current_number)):
                numbers_found.append({"value": current_number, "index": current_index + i})
            current_number = ""  # Reset the current number
            numbers_found.append({"value": char, "index": index})
        else:
            numbers_found.append({"value": char, "index": index})

    # Check if there's a number at the end of the line
    if current_number:
        for i in range(len(current_number)):
            numbers_found.append({"value": current_number, "index": current_index + i})

    return numbers_found
