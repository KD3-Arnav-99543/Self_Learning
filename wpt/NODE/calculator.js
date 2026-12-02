
const readline = require("readline");

const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

rl.question("Enter first number: ", (num1) => {

    rl.question("Enter second number: ", (num2) => {

        const a = Number(num1);
        const b = Number(num2);

        console.log("\nAddition:", a + b);
        console.log("Subtraction:", a - b);
        console.log("Multiplication:", a * b);

        if (b !== 0) {
            console.log("Division:", a / b);
        } else {
            console.log("Division: Cannot divide by zero");
        }

        rl.close();
    });
});
