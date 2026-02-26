# Employee API

This is a technical assessment solution for a RESTful Employee Management API built with .NET 8.

## 📋 Prerequisites
- **.NET 8 SDK** (The project is built using the latest LTS version).
- **Visual Studio 2022** (v17.8 or later) or **VS Code** with C# Dev Kit.

## 🚀 How to Run
1. Open `PersonalRegister.sln` in Visual Studio 2022.
2. Press `F5` or click **Start** to run the project.
3. The Swagger UI will automatically open at `https://localhost:7163/swagger`, where you can test the endpoints.

## 🛠️ Tech Stack & Architecture
- **Framework:** ASP.NET Core Web API
- **Storage:** In-memory storage using `ConcurrentDictionary` to ensure thread safety without a physical database.
- **Patterns:** Repository Pattern and Service Layer separation for better maintainability.
- **Error Handling:** A custom Global Exception Middleware that captures business logic errors and returns standard RFC 7807 Problem Details.

## 🧪 Unit Tests
- The solution includes an xUnit test project (`ApiTests`).
- Focus: Testing core business logic in `EmployeeService`, including:
    - New employee registration.
    - Preventing duplicate active emails (409 Conflict).
    - Reactivating previously deactivated employees.
    - Handling 404 Not Found scenarios.

## 📝 Notes
- I have used "Soft Delete" logic (via an `IsActive` flag).
