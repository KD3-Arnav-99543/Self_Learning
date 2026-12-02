
// 1. Define User structure using Interface
interface User {
    id: number;
    firstName: string;
    lastName: string;
    age: number;
    email: string;
    gender: string;
    phone: string;
}

// 2. API response structure
interface UsersResponse {
    users: User[];
    total: number;
    skip: number;
    limit: number;
}

// 3. Typed Promise API function
async function getUsers(): Promise<User[]> {

    const response = await fetch(
        "https://dummyjson.com/users?limit=10"
    );

    if (!response.ok) {
        throw new Error("Failed to fetch users");
    }

    const data: UsersResponse = await response.json();

    return data.users;
}

// 4. Display users in HTML table
async function displayUsers(): Promise<void> {

    const tbody = document.getElementById("userData");

    if (!tbody) return;

    try {
        tbody.innerHTML = "<tr><td colspan='7'>Loading...</td></tr>";

        const users: User[] = await getUsers();

        tbody.innerHTML = users.map(user => `
            <tr>
                <td>${user.id}</td>
                <td>${user.firstName} ${user.lastName}</td>
                <td>${user.age}</td>
                <td>${user.email}</td>
                <td>${user.gender}</td>
                <td>${user.phone}</td>
            </tr>
        `).join("");

    } catch (error) {
        console.error(error);
        tbody.innerHTML =
            "<tr><td colspan='7'>Unable to load users</td></tr>";
    }
}

// 5. Load users on button click
const loadButton = document.getElementById("loadUsers");

loadButton?.addEventListener("click", displayUsers);
