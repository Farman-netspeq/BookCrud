# 📚 BookCRUD API

A simple and well-structured **ASP.NET Core Web API** project that demonstrates complete **CRUD (Create, Read, Update, Delete)** operations for managing books. The project is built using **ASP.NET Core**, **Entity Framework Core**, and **Microsoft SQL Server**.

## 🚀 Features

* ➕ Create a new book
* 📖 Retrieve all books
* 🔍 Retrieve a single book by ID
* ✏️ Update an existing book
* 🗑️ Delete a book
* ✅ RESTful API design
* ✅ SQL Server database integration
* ✅ Entity Framework Core for data access
* ✅ Swagger UI for API testing and documentation

## 🛠️ Tech Stack

* ASP.NET Core Web API
* C#
* Entity Framework Core
* Microsoft SQL Server (SSMS)
* Swagger / OpenAPI

## 📂 Project Structure

```text
BookCRUD/
├── Controllers/
├── Models/
├── Data/
├── Migrations/
├── Properties/
├── appsettings.json
├── Program.cs
└── BookCRUD.csproj
```

## ⚙️ Getting Started

### Prerequisites

* .NET SDK (8.0 or later)
* Microsoft SQL Server
* SQL Server Management Studio (SSMS)
* Visual Studio 2022 or Visual Studio Code

### Setup

1. Clone the repository:

   ```bash
   git clone <repository-url>
   ```

2. Navigate to the project folder:

   ```bash
   cd BookCRUD
   ```

3. Update the SQL Server connection string in `appsettings.json`.

4. Apply Entity Framework migrations (if applicable):

   ```bash
   dotnet ef database update
   ```

5. Run the project:

   ```bash
   dotnet run
   ```

6. Open Swagger in your browser to test the APIs.

## 📌 Available API Endpoints

| Method   | Endpoint          | Description             |
| -------- | ----------------- | ----------------------- |
| `GET`    | `/api/books`      | Get all books           |
| `GET`    | `/api/books/{id}` | Get a book by ID        |
| `POST`   | `/api/books`      | Create a new book       |
| `PUT`    | `/api/books/{id}` | Update an existing book |
| `DELETE` | `/api/books/{id}` | Delete a book           |

## 🧪 Testing

All CRUD endpoints have been tested successfully using Swagger/Postman and perform the expected database operations.

## 🎯 Learning Objectives

This project demonstrates:

* Building RESTful APIs with ASP.NET Core
* Implementing CRUD operations
* Connecting to SQL Server
* Using Entity Framework Core
* API routing and model binding
* Basic backend development best practices

## 📄 License

This project is intended for learning and educational purposes.
