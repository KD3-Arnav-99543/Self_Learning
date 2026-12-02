
const http = require("http");

// Dummy product data
let products = [
    { id: 1, name: "Laptop", price: 50000 },
    { id: 2, name: "Mobile", price: 20000 },
    { id: 3, name: "Keyboard", price: 1500 }
];

const server = http.createServer((req, res) => {

    res.setHeader("Content-Type", "application/json");

    // GET - All products
    if (req.method === "GET" && req.url === "/products") {
        res.writeHead(200);
        res.end(JSON.stringify(products));
    }

    // POST - Add product
    else if (req.method === "POST" && req.url === "/products") {

        let body = "";

        req.on("data", chunk => {
            body += chunk;
        });

        req.on("end", () => {
            const newProduct = JSON.parse(body);

            newProduct.id = products.length
                ? Math.max(...products.map(p => p.id)) + 1
                : 1;

            products.push(newProduct);

            res.writeHead(201);
            res.end(JSON.stringify(newProduct));
        });
    }

    // PUT - Update product
    else if (req.method === "PUT" && req.url.startsWith("/products/")) {

        const id = Number(req.url.split("/")[2]);

        let body = "";

        req.on("data", chunk => {
            body += chunk;
        });

        req.on("end", () => {
            const updatedData = JSON.parse(body);

            const product = products.find(p => p.id === id);

            if (!product) {
                res.writeHead(404);
                return res.end(JSON.stringify({ message: "Product not found" }));
            }

            product.name = updatedData.name ?? product.name;
            product.price = updatedData.price ?? product.price;

            res.writeHead(200);
            res.end(JSON.stringify(product));
        });
    }

    // DELETE - Delete product
    else if (req.method === "DELETE" && req.url.startsWith("/products/")) {

        const id = Number(req.url.split("/")[2]);

        const exists = products.some(p => p.id === id);

        if (!exists) {
            res.writeHead(404);
            return res.end(JSON.stringify({ message: "Product not found" }));
        }

        products = products.filter(p => p.id !== id);

        res.writeHead(200);
        res.end(JSON.stringify({ message: "Product deleted successfully" }));
    }

    // Invalid route
    else {
        res.writeHead(404);
        res.end(JSON.stringify({ message: "Route not found" }));
    }
});

server.listen(3000, () => {
    console.log("Server running at http://localhost:3000");
});
