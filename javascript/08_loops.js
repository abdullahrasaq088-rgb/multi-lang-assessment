console.log("=== FOR LOOP ===");
for (let number = 1; number <= 10; number++) console.log(number);

console.log("=== WHILE LOOP ===");
let total = 0, number = 1;
while (number <= 100) {
    total += number;
    number++;
}
console.log(`Sum 1 to 100 = ${total}`);

console.log("=== ARRAY WITH INDEX ===");
const items = ["Python", "JavaScript", "PHP", "C#", "Git"];
items.forEach((item, index) => console.log(`Index ${index}: ${item}`));

console.log("=== NESTED LOOP ===");
for (let row = 1; row <= 5; row++) {
    let line = "";
    for (let column = 1; column <= 5; column++) line += `${row * column}\t`;
    console.log(line);
}
