<?php
function neverRuns(): bool {
    echo "ERROR: short-circuit function ran" . PHP_EOL;
    return true;
}

echo "=== ARITHMETIC ===" . PHP_EOL;
$a = 5; $b = 2;
echo "5 + 2 = " . ($a + $b) . PHP_EOL;
echo "5 - 2 = " . ($a - $b) . PHP_EOL;
echo "5 * 2 = " . ($a * $b) . PHP_EOL;
echo "5 / 2 = " . ($a / $b) . PHP_EOL;
echo "5 % 2 = " . ($a % $b) . PHP_EOL;
echo "5 integer division 2 = " . intdiv($a, $b) . PHP_EOL;
echo "5 ** 2 = " . ($a ** $b) . PHP_EOL;

echo "=== COMPARISON ===" . PHP_EOL;
echo '5 == "5" = ' . (5 == "5" ? "true" : "false") . PHP_EOL;
echo '5 === "5" = ' . (5 === "5" ? "true" : "false") . PHP_EOL;
echo "5 != 2 = " . (5 != 2 ? "true" : "false") . PHP_EOL;
echo "5 > 2 = " . (5 > 2 ? "true" : "false") . PHP_EOL;
echo "5 < 2 = " . (5 < 2 ? "true" : "false") . PHP_EOL;
echo "5 >= 5 = " . (5 >= 5 ? "true" : "false") . PHP_EOL;
echo "5 <= 2 = " . (5 <= 2 ? "true" : "false") . PHP_EOL;
echo 'In PHP, == performs loose comparison while === requires the same type and value.' . PHP_EOL;

echo "=== LOGICAL ===" . PHP_EOL;
echo "true && false = " . (true && false ? "true" : "false") . PHP_EOL;
echo "true || false = " . (true || false ? "true" : "false") . PHP_EOL;
echo "!true = " . (!true ? "true" : "false") . PHP_EOL;
echo "false && neverRuns() = " . (false && neverRuns() ? "true" : "false") . PHP_EOL;
echo "The function on the right did not execute because && short-circuits." . PHP_EOL;
