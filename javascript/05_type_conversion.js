console.log("=== TYPE CONVERSION ===");
const number = Number("5") + 10;
console.log(`Number("5") + 10 = ${number}`);

const text = "Age: " + String(25);
console.log(`Integer to string: ${text}`);

const pi = Number.parseFloat("3.14");
console.log(`parseFloat("3.14") * 2 = ${pi * 2}`);

try {
    const invalid = Number("banana");
    if (Number.isNaN(invalid)) throw new Error("Invalid number");
} catch (error) {
    console.log('Invalid conversion: "banana" cannot be converted to a number.');
}

console.log(`"5" + 1 = ${"5" + 1}`);
// JavaScript implicitly converts 1 to a string for + when one operand is a string, producing "51".
