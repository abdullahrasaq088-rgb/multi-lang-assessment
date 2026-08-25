print("=== VARIABLES AND DATA TYPES ===")
age = 20
height = 1.75
name = "Rasaq"
is_student = True
print(f"age = {age}, type = {type(age).__name__}")
print(f"height = {height}, type = {type(height).__name__}")
print(f"name = {name}, type = {type(name).__name__}")
print(f"is_student = {is_student}, type = {type(is_student).__name__}")

MAX_SCORE = 100
print(f"constant MAX_SCORE = {MAX_SCORE}")
# Python has no enforced constant keyword. By convention, uppercase names are constants.
# Reassigning MAX_SCORE is allowed by Python, so it is not truly immutable.


def show_scope():
    local_message = "I exist only inside this function."
    print(f"Inside function: {local_message}")

show_scope()
# print(local_message)  # NameError: local_message is not accessible outside the function.
