def never_runs():
    print("ERROR: short-circuit function ran")
    return True

print("=== ARITHMETIC ===")
a, b = 5, 2
print(f"5 + 2 = {a + b}")
print(f"5 - 2 = {a - b}")
print(f"5 * 2 = {a * b}")
print(f"5 / 2 = {a / b}")
print(f"5 % 2 = {a % b}")
print(f"5 // 2 = {a // b}")
print(f"5 ** 2 = {a ** b}")

print("=== COMPARISON ===")
print(f"5 == 5 = {5 == 5}")
print(f"5 != 2 = {5 != 2}")
print(f"5 > 2 = {5 > 2}")
print(f"5 < 2 = {5 < 2}")
print(f"5 >= 5 = {5 >= 5}")
print(f"5 <= 2 = {5 <= 2}")
# Python does not have JS/PHP-style loose equality; == compares values using Python's rules.
# Python's 'is' checks object identity, not loose/strict equality.

print("=== LOGICAL ===")
print(f"True and False = {True and False}")
print(f"True or False = {True or False}")
print(f"not True = {not True}")
print(f"False and never_runs() = {False and never_runs()}")
print("The function on the right did not execute because 'and' short-circuits.")
