# 🛍️ Company Portal API

## ⚙️ Technology Stack & Features

### Core Technologies
- [x] .NET Core 9 / C# 12
- [x] Entity Framework Core
- [x] CQRS with MediatR Pattern
- [x] JWT Authentication
- [x] ASP.NET Core Identity
- [x] Role-based Authorization
- [x] Fluent API
- [x] Fluent Validation
- [x] AutoMapper

### Development Features
- [x] Swagger Documentation
- [x] Pagination Implementation
- [x] Filter Implementation
- [x] Unified API Response Structure
- [x] Global Error Handling
- [x] Seq Logging (Development)
- [x] SQL Server (Development Database)

## 🏗️ Project Structure

```
CompanyPortal/
├── CompanyPortal.API/                 # API Layer - Main application entry point
│   ├── Controllers/                  # API endpoints controllers
│   ├── Configuration/                # API-specific configurations
│   ├── Properties/                  # Project properties
│   ├── appsettings.json            # Main configuration file
│   ├── appsettings.Development.json # Development environment settings
│   ├── Program.cs                   # Application startup configuration
│   └── CompanyPortal.Api.csproj      # API project file
│
├── CompanyPortal.Application/               # Application Layer - Business logic and domain
│   ├── Common/                        # Common classes and shared components
│   │   ├── Middleware/              # Custom middleware components
│   │   │   ├── ErrorHandlerMiddleware.cs  # Global error handling
│   │   │   └── ValidationBehavior.cs      # Request validation behavior
│   │   └── Response/
│   │       └── Response.cs          # Unified response structure
│   │
│   └── Features/             # CQRS handlers using MediatR
│       ├── Address/                 # Address feature module
│       │   ├── AddressDto.cs        # Address data transfer objects
│       │   ├── AddressMappingProfile.cs   # AutoMapper profile for Address
│       │   ├── Commands/            # Command handlers for Address
│       │   │   ├── CreateAddressHandler.cs
│       │   │   ├── DeleteAddressHandler.cs
│       │   │   └── UpdateAddressHandler.cs
│       │   └── Queries/             # Query handlers for Address
│       │       ├── GetAddressByIdHandler.cs
│       │       └── GetAddressesByCustomerIdHandler.cs
│
├── CompanyPortal.Domain/               # Domain Layer - Domain entities and data models
│   ├── Entities/                    # Domain entities
│   │   ├── ApplicationUser.cs
│   │   ├── Dapartment.cs
│   │   ├── Employee.cs
│   │   ├── LeaveRequest.cs
│   │   └── Salary.cs
│   └── Options/                     # Configuration options classes
│       └── SecretOptions.cs
│
├── CompanyPortal.Infrastructure/      # Infrastructure Layer
│   ├── Context/                     # Database context
│   │   └── ApplicationDbContext.cs
│   ├── Configurations/              # Entity configurations
│   ├── Migrations/                  # Database migrations
│
└── Readme.md               
```

## 🚀 Getting Started

**Set up the database**
```bash
cd CompanyPortal.Infrastructure

dotnet ef migrations add InitialCreate --startup-project ../CompanyPortal.API/CompanyPortal.API.csproj --context ApplicationDbContext

dotnet ef database update
```

4. **Run the application**
```bash
dotnet run
```

The API will be available at `http://localhost:5292/index.html`


## 📚 API Documentation

### Authentication

The API uses JWT Bearer token authentication. To access protected endpoints:

1. Register a new user at `POST /api/auth/register`
2. Login at `POST /api/auth/login` to receive a JWT token
3. Include the token in the Authorization header: `Bearer {token}`

### Available Endpoints

Detailed API documentation is available through Swagger UI at `/swagger` when running the application.

---
Made with ❤️ by [Abdalla Hassanin]


