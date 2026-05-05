# 🛒 E-Commerce API

A robust and scalable backend API for an E-Commerce platform, built utilizing **ASP.NET Core** and **Clean Architecture** principles. 

## 🚀 Tech Stack
* **Framework:** ASP.NET Core Web API (C#)
* **Database:** SQL Server & Entity Framework Core
* **Security:** ASP.NET Core Identity & JWT Authentication
* **Architecture:** Clean Architecture & Repository Pattern

## ⚙️ Key Features
* **Secure Authentication:** User registration, login, and role-based access control.
* **Product Management:** Endpoints for browsing, searching, and filtering the product catalog.
* **Order Processing:** Shopping basket management and secure checkout flows.
* **API Documentation:** Interactive Swagger/OpenAPI integration for easy testing.

## 💻 How to Run Locally

1. Clone this repository to your local machine.
2. Navigate to the `E-Commerce.API` project folder and create a new file named `appsettings.Development.json`.
3. Add your local database connection string and secure JWT key:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
     },
     "Jwt": {
       "Key": "YOUR_SUPER_SECRET_JWT_KEY"
     }
   }

## Author
Khuzaima Salman — BS Computer Science