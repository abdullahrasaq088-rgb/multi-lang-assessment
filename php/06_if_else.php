<?php
function gradeScore(int $score): void {
    if ($score >= 90) $grade = "A";
    elseif ($score >= 80) $grade = "B";
    elseif ($score >= 70) $grade = "C";
    elseif ($score >= 60) $grade = "D";
    else $grade = "F";

    if ($grade !== "F") {
        if ($score >= 75) echo "Score $score: Grade $grade, Pass" . PHP_EOL;
        else echo "Score $score: Grade $grade, Pass" . PHP_EOL;
    } else echo "Score $score: Grade $grade, Fail" . PHP_EOL;
}

function evenOrOdd(int $number): void {
    $result = $number % 2 === 0 ? "Even" : "Odd";
    echo "$number is $result" . PHP_EOL;
}

gradeScore(92);
gradeScore(55);
evenOrOdd(8);
evenOrOdd(7);
