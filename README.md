# Flash API – Subscription Sales Platform

This is a C# ASP.NET Core API for **Flash**, a platform to sell subscriptions. The API supports **PayPal and Visa payments**, JWT authentication, and a simple database for managing users and products. The project uses **Clean Architecture, Unit of Work, and Specification patterns**.

## ✨ Features
- User registration & JWT authentication
- Role-based authorization
- Product and subscription management
- Payment integration:
  - PayPal
  - Visa (via PayPal/Stripe)
- Clean Architecture (API, Application, Domain, Infrastructure, Persistence)
- Unit of Work & Specification patterns for database operations

## 🛠 Technologies
- C#, .NET 6/7
- ASP.NET Core Web API
- Entity Framework Core with SQL Server
- JWT Authentication
- PayPal & Visa SDKs
- AutoMapper (optional)
- Swagger / OpenAPI

## 📦 Project Structure
API/ → Controllers, Swagger setup
Application/ → DTOs, Services, Interfaces
Domain/ → Entities, Specifications
Infrastructure/ → External services (Payments, Email)
Persistence/ → DbContext, Repositories, Unit of Work


## 🚀 Setup Instructions
1. Clone the repository
2. Open Flash-project.sln in Visual Studio
3. Restore NuGet packages
4. Configure your appsettings.json for:
   - Connection string
   - PayPal/Stripe sandbox credentials
5. Apply migrations or restore database
6. Run the API. Swagger UI is available at /swagger.

## 📌 Future Improvements
Add subscription expiration and renewal logic
Implement notifications (email/SMS) after payment
Add unit & integration tests
