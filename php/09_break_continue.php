<?php
echo "=== BREAK AND CONTINUE ===" . PHP_EOL;
for ($number = 1; $number <= 20; $number++) {
    if ($number % 3 === 0) {
        echo "Skipped $number: multiple of 3" . PHP_EOL;
        continue;
    }
    if ($number === 15) {
        echo "Reached 15: breaking the loop" . PHP_EOL;
        break;
    }
    echo "Printed $number" . PHP_EOL;
}

echo "=== SEARCH ===" . PHP_EOL;
$items = ["Python", "JavaScript", "PHP", "C#", "Git"];
$target = "PHP";
$found = false;
foreach ($items as $item) {
    if ($item === $target) { $found = true; break; }
}
echo "$target found: " . ($found ? "true" : "false") . PHP_EOL;
