# Food Ordering System – Backend API

## Project Overview
A Food Ordering System backend developed using ASP.NET Core Web API, Entity Framework Core and SQL Server. It provides user authentication, food management, image upload and order management.

## Technologies Used
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server LocalDB
- JWT Authentication
- BCrypt Password Hashing
- Swagger / OpenAPI
- Visual Studio 2022

## Features

### User Authentication
- User Registration
- User Login
- JWT Token Authentication
- Secure Password Hashing

### User Management
- View User Profile
- Update Mobile Number
- Delete Account

### Food Management
- Add Food Items
- Update Food Details
- Delete Food Items
- Upload Food Images
- Public Food Menu
- Search Food by Name
- Filter Food by Price

### Order Management
- Place Orders Using Cart Items
- Automatic Total Amount Calculation
- View My Orders
- View Order by ID
- Cancel Order

## Database
Database Name: `onlinefoodordering_db`

Tables:
- Users
- Food
- Orders
- OrderDetails

## Setup Instructions
1. Clone or download the project.
2. Open `FoodOrdering.sln` in Visual Studio 2022.
3. Configure the SQL Server connection string in `appsettings.json`.
4. Ensure SQL Server LocalDB is installed.
5. Restore NuGet packages.
6. Build the solution.
7. Run the application.
8. Open Swagger to explore the API endpoints.

## API Base URL
`https://localhost:7053`

## Image Storage
Uploaded food images are stored in:

`wwwroot/foodImages`

## Authentication
Protected endpoints require a JWT Bearer token.

## Developer
CDAC PGCP-AC Project – Food Ordering System Backend API