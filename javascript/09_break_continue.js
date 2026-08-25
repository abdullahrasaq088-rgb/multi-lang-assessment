console.log("=== BREAK AND CONTINUE ===");
for (let number = 1; number <= 20; number++) {
    if (number % 3 === 0) {
        console.log(`Skipped ${number}: multiple of 3`);
        continue;
    }
    if (number === 15) {
        console.log("Reached 15: breaking the loop");
        break;
    }
    console.log(`Printed ${number}`);
}

console.log("=== SEARCH ===");
const items = ["Python", "JavaScript", "PHP", "C#", "Git"];
const target = "PHP";
let found = false;
for (const item of items) {
    if (item === target) {
        found = true;
        break;
    }
}
console.log(`${target} found: ${found}`);
