print("=== FOR LOOP ===")
for number in range(1, 11):
    print(number)

print("=== WHILE LOOP ===")
total = 0
number = 1
while number <= 100:
    total += number
    number += 1
print(f"Sum 1 to 100 = {total}")

print("=== LIST WITH INDEX ===")
items = ["Python", "JavaScript", "PHP", "C#", "Git"]
for index, item in enumerate(items):
    print(f"Index {index}: {item}")

print("=== NESTED LOOP ===")
for row in range(1, 6):
    print(" ".join(str(row * column) for column in range(1, 6)))
