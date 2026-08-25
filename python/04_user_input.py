print("=== USER INPUT ===")
name = input("Enter your name: ")
age_text = input("Enter your age: ")
answer = input("Are you eligible? (yes/no): ").strip().lower()

try:
    age = int(age_text)
except ValueError:
    print("Invalid age: please enter a whole number.")
    raise SystemExit

if answer in ("yes", "y"):
    eligible = True
elif answer in ("no", "n"):
    eligible = False
else:
    print("Invalid yes/no answer. Using False.")
    eligible = False

print(f"Hello {name}, at {age} you are eligible: {str(eligible).lower()}")
