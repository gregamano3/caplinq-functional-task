# Carrier Rates Aggregator API

A robust, production-ready .NET 8 Web API that aggregates shipping rates from multiple carriers (FedEx, UPS, DHL) into a unified format. This project is built following Clean Architecture principles and demonstrates professional design patterns.

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Installation & Running
1. **Clone the repository**:
   ```bash
   git clone https://github.com/gregamano3/caplinq-functional-task
   cd caplinq-functional-task
   ```

2. **Run the application**:
   ```bash
   cd CarrierRatesApp/CarrierRates.Api
   dotnet run
   ```

3. **Access Documentation**:
   Once the app is running, open your browser to:
   `http://localhost:5092/swagger` (Check your console for the exact port).

---

## 🏗 Architecture & Design

### Clean Architecture (Onion)
The project is divided into four distinct layers to ensure separation of concerns and high testability:
- **Core**: Contains Domain Entities, Interfaces, and DTOs.
- **Infrastructure**: Handles external API integrations (Adapters), Persistence (EF Core), and Caching.
- **Api**: RESTful endpoints, Middleware, and Dependency Injection.
- **Tests**: Unit tests for business logic and orchestration.

### Design Patterns Applied
- **Strategy Pattern**: Used for dynamic selection of carrier integrations at runtime.
- **Adapter Pattern**: Used to standardize inconsistent responses from various third-party shipping APIs into a unified internal format.
- **Result Pattern**: Used to handle business logic flow without relying on expensive exceptions.
- **Repository/Service Pattern**: Used to abstract data access and business logic.

---

## ✨ Key Features
- **Parallel Rate Aggregation**: Uses `Task.WhenAll` to fetch rates from all active carriers simultaneously for maximum performance.
- **Smart Caching**: Implements In-Memory caching to prevent redundant external API calls.
- **Business Rule Enforcement**:
  - Prevents disabling the last active carrier.
  - Validates ongoing shipments and pending invoices before carrier status changes.
  - Role-based authorization for administrative actions.
- **Global Error Handling**: Centralized middleware for consistent API error responses.
- **FluentValidation**: Robust input validation for all API requests.

---

## 🧪 Testing
Run the test suite using:
```bash
dotnet test
```
The project includes xUnit tests for:
- Carrier management business rules.
- Parallel aggregation logic.
- Mocking of external services using Moq.

---

## 🧠 Thought Process & Decisions
- **In-Memory Database**: Chosen for this assessment to ensure a "zero-setup" experience for reviewers. The database is automatically seeded with FedEx, DHL, and UPS configurations on startup.
- **Result vs Exceptions**: I chose the Result pattern to make error handling more explicit and performant, which is a standard in mid-to-senior level .NET development.
- **Domain-Driven Logic**: Validation rules for disabling carriers are placed within the `CarrierConfig` entity itself, ensuring that business integrity is maintained at the domain level.
