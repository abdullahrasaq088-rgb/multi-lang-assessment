<?php
echo "=== USER INPUT ===" . PHP_EOL;
$name = trim(readline("Enter your name: "));
$ageText = trim(readline("Enter your age: "));
$answer = strtolower(trim(readline("Are you eligible? (yes/no): ")));

if (filter_var($ageText, FILTER_VALIDATE_INT) === false) {
    echo "Invalid age: please enter a whole number." . PHP_EOL;
    exit;
}
$age = (int)$ageText;

if ($answer === "yes" || $answer === "y") $eligible = true;
elseif ($answer === "no" || $answer === "n") $eligible = false;
else {
    echo "Invalid yes/no answer. Using false." . PHP_EOL;
    $eligible = false;
}

echo "Hello $name, at $age you are eligible: " . ($eligible ? "true" : "false") . PHP_EOL;
