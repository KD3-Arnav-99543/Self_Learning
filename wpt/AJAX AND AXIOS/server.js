
const express = require("express");

const app = express();
const PORT = 3000;

// Dummy book records
const books = [
    {
        id: 1,
        name: "The Alchemist",
        author: "Paulo Coelho",
        price: 350,
        booktype: "Fiction"
    },
    {
        id: 2,
        name: "Atomic Habits",
        author: "James Clear",
        price: 450,
        booktype: "Self Help"
    },
    {
        id: 3,
        name: "Wings of Fire",
        author: "A.P.J. Abdul Kalam",
        price: 300,
        booktype: "Biography"
    },
    {
        id: 4,
        name: "Rich Dad Poor Dad",
        author: "Robert Kiyosaki",
        price: 400,
        booktype: "Finance"
    }
];

// API endpoint
app.get("/api/books", (req, res) => {
    res.json(books);
});

// Serve frontend files
app.use(express.static("public"));

app.listen(PORT, () => {
    console.log(`Server running at http://localhost:${PORT}`);
});
