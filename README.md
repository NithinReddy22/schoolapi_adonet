# 🎓 School Management System — High-Performance ADO.NET Architecture

[![.NET](https://img.shields.io/badge/.NET-8.0%20%2F%2010.0-512BD4.svg?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120.svg?logo=c-sharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B.svg?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![AngularJS](https://img.shields.io/badge/Frontend-AngularJS-E23237.svg?logo=angularjs&logoColor=white)](https://angularjs.org/)
[![Testing](https://img.shields.io/badge/Unit_Tests-xUnit%20%7C%20Moq-blue.svg)](https://xunit.net/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A high-throughput enterprise school and student management system built with ASP.NET Core Web API utilizing raw **ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)** for microsecond-level query execution and zero-overhead database interaction.

---

## 📌 Architecture Overview

```mermaid
flowchart TD
    subgraph Client ["Client Presentation Layer"]
        UI[AngularJS SPA Frontend]
        Auth[JWT Token Interceptor]
    end

    subgraph API ["ASP.NET Core Web API Layer"]
        Controllers[Student & Auth Controllers]
        Filters[JWT Bearer & Role Filters]
        DTOs[Data Transfer Objects]
    end

    subgraph Data ["Data Access Layer (Raw ADO.NET)"]
        Conn[SQL Connection Pool]
        Cmd[Parameterized SQL Commands]
        Reader[SqlDataReader Streaming]
    end

    subgraph DB ["Database Engine"]
        SQL[(Microsoft SQL Server)]
    end

    UI --> Auth --> Controllers
    Controllers --> Filters --> DTOs
    DTOs --> Cmd
    Cmd <--> Conn
    Conn <--> SQL
    SQL --> Reader --> DTOs
```

---

## ✨ Key Features

- **Direct ADO.NET Pipeline**: Bypasses ORM overhead using direct parameterized `SqlCommand` execution for maximum throughput and explicit query optimization.
- **SQL Injection Prevention**: 100% parameterized SQL queries protecting all dynamic student filters and authentication lookups.
- **Role-Based Access Control (RBAC)**:
  - **Teachers**: Full CRUD capability (Create, Read, Update, Delete students).
  - **Students**: Read-only directory access.
- **Cryptographic Security**: SHA-256 password hashing with salt verification and stateless JWT token issuance.
- **Comprehensive Test Suite**:
  - Backend unit testing with **xUnit** and **Moq**.
  - Frontend component and routing tests with **Karma** and **Jasmine**.

---

## 🗄️ Database Schema & Setup

The database script is located in `SQLQuery2.sql`:

```sql
CREATE DATABASE SchoolDB_ADONET;
GO
USE SchoolDB_ADONET;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Dob DATE NOT NULL,
    Designation NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL
);

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Course NVARCHAR(100) NOT NULL
);
```

---

## 🚀 Getting Started

### Prerequisites

- **.NET 8.0 SDK** or later
- **Microsoft SQL Server** (LocalDB, Express, or Developer edition)
- **Node.js 18+**

### 1. Database Setup

Execute `SQLQuery2.sql` in SQL Server Management Studio (SSMS) or via `sqlcmd`.

### 2. Configure Connection String

Update `SchoolAPI_ADONET/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SchoolDB_ADONET;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretJWTKeyHereThatIsAtLeast32BytesLong!",
    "Issuer": "SchoolAPI",
    "Audience": "SchoolClient"
  }
}
```

### 3. Run Backend API

```bash
cd SchoolAPI_ADONET
dotnet restore
dotnet run
```

Access Swagger documentation at: `https://localhost:7001/swagger` (or port specified in `launchSettings.json`).

### 4. Run Frontend UI

```bash
cd angular-ui
npm install
npm start
```

Navigate to `http://localhost:4200`.

---

## 🧪 Testing

```bash
# Run backend xUnit test suite
dotnet test SchoolAPI_ADONET.Tests/SchoolAPI_ADONET.Tests.csproj

# Run frontend Karma/Jasmine tests
cd angular-ui
npm test
```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
