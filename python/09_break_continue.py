print("=== BREAK AND CONTINUE ===")
for number in range(1, 21):
    if number % 3 == 0:
        print(f"Skipped {number}: multiple of 3")
        continue
    if number == 15:
        print("Reached 15: breaking the loop")
        break
    print(f"Printed {number}")

print("=== SEARCH ===")
items = ["Python", "JavaScript", "PHP", "C#", "Git"]
target = "PHP"
found = False
for item in items:
    if item == target:
        found = True
        break
print(f"{target} found: {found}")
