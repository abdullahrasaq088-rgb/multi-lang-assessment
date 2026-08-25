<?php
echo "=== VARIABLES AND DATA TYPES ===" . PHP_EOL;
$age = 20;
$height = 1.75;
$name = "Rasaq";
$isStudent = true;
echo "age = $age, type = " . gettype($age) . PHP_EOL;
echo "height = $height, type = " . gettype($height) . PHP_EOL;
echo "name = $name, type = " . gettype($name) . PHP_EOL;
echo "isStudent = " . ($isStudent ? "true" : "false") . ", type = " . gettype($isStudent) . PHP_EOL;

const MAX_SCORE = 100;
echo "constant MAX_SCORE = " . MAX_SCORE . PHP_EOL;
// MAX_SCORE = 90; // Error: constants cannot be reassigned.

function showScope(): void {
    $localMessage = "I exist only inside this function.";
    echo "Inside function: $localMessage" . PHP_EOL;
}
showScope();
// echo $localMessage; // Undefined variable outside the function.
