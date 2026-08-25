console.log("=== VARIABLES AND DATA TYPES ===");
let age = 20;
let height = 1.75;
let name = "Rasaq";
let isStudent = true;
console.log(`age = ${age}, type = ${typeof age}`);
console.log(`height = ${height}, type = ${typeof height}`);
console.log(`name = ${name}, type = ${typeof name}`);
console.log(`isStudent = ${isStudent}, type = ${typeof isStudent}`);

const MAX_SCORE = 100;
console.log(`constant MAX_SCORE = ${MAX_SCORE}`);
// MAX_SCORE = 90; // TypeError: Assignment to a constant variable.

function showScope() {
    const localMessage = "I exist only inside this function.";
    console.log(`Inside function: ${localMessage}`);
}
showScope();
// console.log(localMessage); // ReferenceError: localMessage is not defined.
