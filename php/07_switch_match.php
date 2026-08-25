<?php
function dayName(int $dayNumber): string {
    return match ($dayNumber) {
        1 => "Monday",
        2 => "Tuesday",
        3 => "Wednesday",
        4 => "Thursday",
        5 => "Friday",
        6, 7 => "Weekend",
        default => "Invalid day number",
    };
}

foreach ([1, 6, 7, 9] as $day) {
    echo "Day $day: " . dayName($day) . PHP_EOL;
}
