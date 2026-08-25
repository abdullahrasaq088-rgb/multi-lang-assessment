print("=== TYPE CONVERSION ===")
number = int("5") + 10
print(f'int("5") + 10 = {number}')

text = "Age: " + str(25)
print(f"Integer to string: {text}")

pi = float("3.14")
print(f'float("3.14") * 2 = {pi * 2}')

try:
    int("banana")
except ValueError:
    print('Invalid conversion: "banana" cannot be converted to an integer.')

try:
    print('"5" + 1 =', "5" + 1)
except TypeError:
    print('Python does not implicitly convert "5" to an integer in "5" + 1; it raises TypeError.')
