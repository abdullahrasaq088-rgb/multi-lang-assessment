def grade_score(score):
    if score >= 90:
        grade = "A"
    elif score >= 80:
        grade = "B"
    elif score >= 70:
        grade = "C"
    elif score >= 60:
        grade = "D"
    else:
        grade = "F"

    if grade in ("A", "B", "C", "D"):
        if score >= 75:
            print(f"Score {score}: Grade {grade}, Pass")
        else:
            print(f"Score {score}: Grade {grade}, Pass")
    else:
        print(f"Score {score}: Grade {grade}, Fail")

def even_or_odd(number):
    result = "Even" if number % 2 == 0 else "Odd"
    print(f"{number} is {result}")

grade_score(92)
grade_score(55)
even_or_odd(8)
even_or_odd(7)
