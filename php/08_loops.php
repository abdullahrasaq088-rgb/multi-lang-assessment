<?php
echo "=== FOR LOOP ===" . PHP_EOL;
for ($number = 1; $number <= 10; $number++) echo $number . PHP_EOL;

echo "=== WHILE LOOP ===" . PHP_EOL;
$total = 0; $number = 1;
while ($number <= 100) { $total += $number; $number++; }
echo "Sum 1 to 100 = $total" . PHP_EOL;

echo "=== ARRAY WITH INDEX ===" . PHP_EOL;
$items = ["Python", "JavaScript", "PHP", "C#", "Git"];
foreach ($items as $index => $item) echo "Index $index: $item" . PHP_EOL;

echo "=== NESTED LOOP ===" . PHP_EOL;
for ($row = 1; $row <= 5; $row++) {
    $line = "";
    for ($column = 1; $column <= 5; $column++) $line .= ($row * $column) . "\t";
    echo $line . PHP_EOL;
}
