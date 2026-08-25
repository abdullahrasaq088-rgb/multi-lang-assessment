<?php
echo "=== TYPE CONVERSION ===" . PHP_EOL;
$number = (int)"5" + 10;
echo '(int)"5" + 10 = ' . $number . PHP_EOL;

$text = "Age: " . (string)25;
echo "Integer to string: $text" . PHP_EOL;

$pi = (float)"3.14";
echo '(float)"3.14" * 2 = ' . ($pi * 2) . PHP_EOL;

try {
    if (!is_numeric("banana")) throw new InvalidArgumentException("Invalid number");
    $invalid = (float)"banana";
} catch (InvalidArgumentException $error) {
    echo 'Invalid conversion: "banana" cannot be converted to a number.' . PHP_EOL;
}

echo '"5" + 1 = ' . ("5" + 1) . PHP_EOL;
// PHP automatically converts numeric string "5" to number 5 for arithmetic, so the result is 6.
