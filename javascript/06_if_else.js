function gradeScore(score) {
    let grade;
    if (score >= 90) grade = "A";
    else if (score >= 80) grade = "B";
    else if (score >= 70) grade = "C";
    else if (score >= 60) grade = "D";
    else grade = "F";

    if (grade !== "F") {
        if (score >= 75) console.log(`Score ${score}: Grade ${grade}, Pass`);
        else console.log(`Score ${score}: Grade ${grade}, Pass`);
    } else {
        console.log(`Score ${score}: Grade ${grade}, Fail`);
    }
}

function evenOrOdd(number) {
    const result = number % 2 === 0 ? "Even" : "Odd";
    console.log(`${number} is ${result}`);
}

gradeScore(92);
gradeScore(55);
evenOrOdd(8);
evenOrOdd(7);
