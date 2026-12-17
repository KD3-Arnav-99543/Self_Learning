
import { useState } from "react";
import "./App.css";

function App() {
    const [foods, setFoods] = useState([
        { id: 1, name: "Pizza", category: "Fast Food", price: 250, quantity: 10 },
        { id: 2, name: "Burger", category: "Fast Food", price: 120, quantity: 15 },
        { id: 3, name: "Pasta", category: "Italian", price: 180, quantity: 8 }
    ]);

    const [name, setName] = useState("");
    const [category, setCategory] = useState("");
    const [price, setPrice] = useState("");
    const [quantity, setQuantity] = useState("");

    function addFood(e) {
        e.preventDefault();

        const newFood = {
            id: Date.now(),
            name,
            category,
            price: Number(price),
            quantity: Number(quantity)
        };

        setFoods([...foods, newFood]);

        setName("");
        setCategory("");
        setPrice("");
        setQuantity("");
    }

    function deleteFood(id) {
        setFoods(foods.filter(food => food.id !== id));
    }

    return (
        <div className="container">
            <h1>Food Ordering System</h1>
            <p>Manage your favourite food items</p>

            <form onSubmit={addFood}>
                <input placeholder="Food Name" value={name}
                    onChange={e => setName(e.target.value)} required />

                <input placeholder="Category" value={category}
                    onChange={e => setCategory(e.target.value)} required />

                <input type="number" placeholder="Price" value={price}
                    onChange={e => setPrice(e.target.value)} required />

                <input type="number" placeholder="Quantity" value={quantity}
                    onChange={e => setQuantity(e.target.value)} required />

                <button type="submit">Add Food</button>
            </form>

            <h2>Available Foods</h2>

            <div className="food-list">
                {foods.map(food => (
                    <div className="food-card" key={food.id}>
                        <h3>{food.name}</h3>
                        <p>Category: {food.category}</p>
                        <p>Price: ₹{food.price}</p>
                        <p>Quantity: {food.quantity}</p>

                        <button onClick={() => deleteFood(food.id)}>
                            Delete
                        </button>
                    </div>
                ))}
            </div>
        </div>
    );
}

export default App;


