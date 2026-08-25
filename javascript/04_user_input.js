const readline = require("readline");
const rl = readline.createInterface({ input: process.stdin, output: process.stdout });

function ask(question) {
    return new Promise(resolve => rl.question(question, resolve));
}

async function main() {
    console.log("=== USER INPUT ===");
    const name = await ask("Enter your name: ");
    const ageText = await ask("Enter your age: ");
    const answer = (await ask("Are you eligible? (yes/no): ")).trim().toLowerCase();
    const age = Number.parseInt(ageText, 10);

    if (Number.isNaN(age)) {
        console.log("Invalid age: please enter a whole number.");
        rl.close();
        return;
    }

    let eligible;
    if (answer === "yes" || answer === "y") eligible = true;
    else if (answer === "no" || answer === "n") eligible = false;
    else {
        console.log("Invalid yes/no answer. Using false.");
        eligible = false;
    }

    console.log(`Hello ${name}, at ${age} you are eligible: ${eligible}`);
    rl.close();
}

main();
