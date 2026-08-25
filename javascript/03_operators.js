function neverRuns() {
    console.log("ERROR: short-circuit function ran");
    return true;
}

console.log("=== ARITHMETIC ===");
const a = 5, b = 2;
console.log(`5 + 2 = ${a + b}`);
console.log(`5 - 2 = ${a - b}`);
console.log(`5 * 2 = ${a * b}`);
console.log(`5 / 2 = ${a / b}`);
console.log(`5 % 2 = ${a % b}`);
console.log(`Math.floor(5 / 2) = ${Math.floor(a / b)}`);
console.log(`5 ** 2 = ${a ** b}`);

console.log("=== COMPARISON ===");
console.log(`5 == "5" = ${5 == "5"}`);
console.log(`5 === "5" = ${5 === "5"}`);
console.log(`5 != 2 = ${5 != 2}`);
console.log(`5 !== 2 = ${5 !== 2}`);
console.log(`5 > 2 = ${5 > 2}`);
console.log(`5 < 2 = ${5 < 2}`);
console.log(`5 >= 5 = ${5 >= 5}`);
console.log(`5 <= 2 = ${5 <= 2}`);
console.log('In JavaScript, == allows type coercion while === requires matching type and value.');

console.log("=== LOGICAL ===");
console.log(`true && false = ${true && false}`);
console.log(`true || false = ${true || false}`);
console.log(`!true = ${!true}`);
console.log(`false && neverRuns() = ${false && neverRuns()}`);
console.log("The function on the right did not execute because && short-circuits.");
