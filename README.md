# Products Web API

A production-grade **.NET 8 Products Web API** with Clean Architecture, JWT Bearer authentication, automated tests, and a React frontend consumer.

## Tech Stack

| Layer          | Technology                                                                 |
|----------------|---------------------------------------------------------------------------|
| **Backend**    | .NET 8, ASP.NET Core Web API, C# 12                                      |
| **Database**   | SQLite via Entity Framework Core 8                                        |
| **Auth**       | JWT Bearer tokens (HMAC-SHA256)                                           |
| **Validation** | FluentValidation                                                          |
| **Logging**    | Serilog (console sink)                                                    |
| **API Docs**   | Swagger / OpenAPI (Swashbuckle)                                           |
| **Versioning** | Asp.Versioning.Mvc                                                        |
| **Frontend**   | React 19 + Vite                                                           |
| **Testing**    | xUnit, FluentAssertions, Moq, WebApplicationFactory, SQLite In-Memory     |

## Folder Structure

```
HomeAssessment/
├── .gitignore
├── HomeAssessment.slnx                  # Solution file
├── README.md
├── src/
│   ├── ProductsApi.Domain/              # Entities, value objects
│   │   ├── Common/BaseEntity.cs
│   │   └── Entities/Product.cs
│   ├── ProductsApi.Application/         # DTOs, interfaces, services, validators
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Mappings/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── DependencyInjection.cs
│   ├── ProductsApi.Infrastructure/      # EF Core, repository implementations
│   │   ├── Data/
│   │   ├── Repositories/
│   │   └── DependencyInjection.cs
│   └── ProductsApi.Api/                 # Controllers, middleware, Program.cs
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── HealthController.cs
│       │   └── V1/ProductsController.cs
│       ├── Middleware/
│       ├── Properties/launchSettings.json
│       ├── appsettings.json
│       └── Program.cs
├── tests/
│   ├── ProductsApi.UnitTests/           # 28 unit tests
│   └── ProductsApi.IntegrationTests/    # 10 integration tests
└── frontend/                            # React + Vite frontend
    ├── src/
    │   ├── components/
    │   │   ├── LoginForm.jsx
    │   │   ├── ProductList.jsx
    │   │   ├── ProductCard.jsx
    │   │   └── CreateProductModal.jsx
    │   ├── api.js
    │   ├── App.jsx
    │   └── index.css
    └── package.json
```

## How to Run

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Node.js 18+](https://nodejs.org/) with npm

### Backend

```bash
# From the repository root
cd src/ProductsApi.Api
dotnet run
```

The API starts at **http://localhost:5279** with Swagger UI at **http://localhost:5279/swagger**.

The SQLite database (`products.db`) is auto-created on first run.

### Frontend

```bash
# From the repository root
cd frontend
npm install
npm run dev
```

The frontend starts at **http://localhost:5173** (Vite dev server).

> **Note:** Start the backend first — the frontend checks API health on load.

### Run Tests

```bash
# All tests (28 unit + 10 integration)
dotnet test

# Unit tests only
dotnet test tests/ProductsApi.UnitTests

# Integration tests only
dotnet test tests/ProductsApi.IntegrationTests
```

## Authentication

The API uses **JWT Bearer tokens** for securing product endpoints.

### Demo Credentials

| Field    | Value           |
|----------|-----------------|
| Username | `admin`         |
| Password | `P@ssw0rd123!`  |

### Get a Token

```bash
curl -X POST http://localhost:5279/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "P@ssw0rd123!"}'
```

**Response:**
```json
{
  "success": true,
  "message": "Token generated successfully.",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2026-05-04T22:00:00Z"
  },
  "errors": []
}
```

### Use the Token

Include the token in the `Authorization` header:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## API Endpoints

### Health Check (Public)

| Method | Endpoint       | Auth | Description              |
|--------|---------------|------|--------------------------|
| GET    | `/api/health` | ❌   | Returns API health status |

### Authentication (Public)

| Method | Endpoint           | Auth | Description          |
|--------|-------------------|------|----------------------|
| POST   | `/api/auth/token` | ❌   | Generate JWT token    |

### Products (Secured — JWT Required)

| Method | Endpoint                        | Auth | Description                    |
|--------|---------------------------------|------|--------------------------------|
| POST   | `/api/v1/products`              | ✅   | Create a new product            |
| GET    | `/api/v1/products`              | ✅   | Get all products                |
| GET    | `/api/v1/products?colour={colour}` | ✅   | Get products filtered by colour |

### Example: Create a Product

```bash
curl -X POST http://localhost:5279/api/v1/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <your-token>" \
  -d '{
    "name": "Premium Widget",
    "description": "A high-quality widget",
    "colour": "Blue",
    "price": 29.99,
    "sku": "WDG-001"
  }'
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "Product created successfully.",
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Premium Widget",
    "description": "A high-quality widget",
    "colour": "Blue",
    "price": 29.99,
    "sku": "WDG-001",
    "createdAt": "2026-05-03T21:00:00Z",
    "updatedAt": null
  },
  "errors": []
}
```

### Example: Get Products by Colour

```bash
curl http://localhost:5279/api/v1/products?colour=Blue \
  -H "Authorization: Bearer <your-token>"
```

### Validation Error Response (400)

```json
{
  "success": false,
  "message": null,
  "data": null,
  "errors": [
    "Name is required.",
    "Price must be greater than 0.",
    "SKU must be between 3 and 50 characters."
  ]
}
```

## Product Model

| Field       | Type      | Constraints                                      |
|-------------|-----------|--------------------------------------------------|
| Id          | GUID      | Auto-generated                                   |
| Name        | string    | Required, max 200 chars                          |
| Description | string    | Optional, max 2000 chars                         |
| Colour      | string    | Required, max 50 chars                           |
| Price       | decimal   | Required, must be > 0                            |
| SKU         | string    | Required, 3–50 chars, alphanumeric + hyphens, unique |
| CreatedAt   | DateTime  | Auto-set on creation                             |
| UpdatedAt   | DateTime? | Auto-set on modification                         |

## Architecture Diagram

The following diagram shows how the Products Service fits into a distributed microservices architecture:

```mermaid
graph TB
    subgraph "Client Layer"
        FE["🖥️ React Frontend<br/>(Vite Dev Server)"]
    end

    subgraph "API Gateway Layer"
        GW["🌐 API Gateway<br/>(e.g. YARP / Ocelot)"]
    end

    subgraph "Service Layer"
        PS["📦 Products Service<br/>(.NET 8 Web API)"]
        OS["🛒 Orders Service"]
        PAY["💳 Payments Service"]
    end

    subgraph "Messaging Layer"
        MB["📨 Message Broker<br/>(RabbitMQ / Azure Service Bus)"]
    end

    subgraph "Data Layer"
        PDB[("🗄️ Products DB<br/>(SQLite / SQL Server)")]
        ODB[("🗄️ Orders DB")]
        PAYDB[("🗄️ Payments DB")]
    end

    FE -->|"HTTP/REST"| GW
    GW -->|"Route"| PS
    GW -->|"Route"| OS
    GW -->|"Route"| PAY

    PS -->|"Read/Write"| PDB
    OS -->|"Read/Write"| ODB
    PAY -->|"Read/Write"| PAYDB

    PS -->|"Publish: ProductCreated"| MB
    OS -->|"Publish: OrderPlaced"| MB
    PAY -->|"Publish: PaymentProcessed"| MB

    MB -->|"Subscribe"| PS
    MB -->|"Subscribe"| OS
    MB -->|"Subscribe"| PAY

    classDef frontend fill:#7c4dff,stroke:#651fff,color:#fff
    classDef gateway fill:#00e5ff,stroke:#00b8d4,color:#000
    classDef service fill:#1a237e,stroke:#3949ab,color:#fff
    classDef broker fill:#ff6d00,stroke:#e65100,color:#fff
    classDef database fill:#2e7d32,stroke:#1b5e20,color:#fff

    class FE frontend
    class GW gateway
    class PS,OS,PAY service
    class MB broker
    class PDB,ODB,PAYDB database
```

### Event-Driven Communication

| Event              | Publisher        | Subscribers              |
|--------------------|------------------|--------------------------|
| ProductCreated     | Products Service | Orders Service           |
| ProductUpdated     | Products Service | Orders Service           |
| OrderPlaced        | Orders Service   | Payments Service         |
| PaymentProcessed   | Payments Service | Orders Service           |

## Architecture Principles Applied

- **Clean Architecture** — Domain → Application → Infrastructure → API dependency flow
- **Dependency Injection** — All services registered via extension methods
- **Repository Pattern** — `IProductRepository` / `ProductRepository`
- **Service Layer** — `IProductService` / `ProductService` for business logic
- **DTOs** — Separate request/response contracts from domain entities
- **Centralized Error Handling** — `ExceptionHandlingMiddleware`
- **Consistent Response Format** — `ApiResponse<T>` envelope for all endpoints
- **FluentValidation** — Declarative validation rules
- **Manual Mapping** — Explicit `ToEntity()` / `ToResponse()` extension methods
- **API Versioning** — URL-based versioning (`/api/v1/products`)
- **Swagger/OpenAPI** — Interactive documentation with JWT support

## Testing

### Unit Tests (28 tests)

| Category         | Tests | Coverage                                      |
|-----------------|-------|-----------------------------------------------|
| ProductService  | 7     | Create, GetAll, GetByColour, SKU uniqueness   |
| Validators      | 13    | Required fields, price, SKU format, lengths    |
| Mappings        | 8     | Entity↔DTO mapping, normalization, lists      |

### Integration Tests (10 tests)

| Category        | Tests | Coverage                                       |
|----------------|-------|------------------------------------------------|
| Health Check   | 2     | Anonymous access, JSON content type             |
| Authentication | 4     | Valid/invalid credentials, 401 for secured endpoints |
| Product CRUD   | 4     | Create, list, filter by colour, validation errors |

## Security

- ✅ JWT Bearer authentication for product endpoints
- ✅ Health check remains publicly accessible
- ✅ Credentials configured via `appsettings.json` (not hardcoded in code)
- ✅ JWT key in config (override via environment variables in production)
- ✅ CORS restricted to configured frontend origins
- ✅ Global exception handling (no stack traces in production responses)
- ✅ Input validation via FluentValidation

### Production Security Notes

For production deployment, override these values via environment variables or a secrets manager:

```
Jwt__Key=<your-256-bit-secret-key>
Auth__Username=<your-admin-username>
Auth__Password=<your-admin-password>
ConnectionStrings__DefaultConnection=<your-production-db-connection-string>
```

## Assumptions & Trade-offs

| Decision                     | Rationale                                                       |
|-----------------------------|-----------------------------------------------------------------|
| SQLite over SQL Server      | Zero-config setup; easy for reviewers to clone and run          |
| Demo auth controller        | Simplified for coding test; production would use Identity/OAuth |
| Manual mapping over AutoMapper | Fewer dependencies, more explicit, easier to debug           |
| Colour as free text         | More flexible than enum; case-insensitive filtering applied     |
| No pagination               | Scope control for coding test; would add cursor/offset in production |
| SKU auto-uppercased         | Normalisation ensures uniqueness regardless of input casing     |
| API versioning (v1)         | Future-proofs the API surface for breaking changes              |

## Production-Readiness Considerations

- [ ] Replace SQLite with SQL Server or PostgreSQL
- [ ] Add full Identity/OAuth2 authentication (e.g., IdentityServer, Auth0)
- [ ] Add pagination, sorting, and searching for product listing
- [ ] Add product update/delete endpoints
- [ ] Add structured logging with Serilog sinks (Seq, Application Insights, etc.)
- [ ] Add health checks for database connectivity (ASP.NET Health Checks)
- [ ] Add rate limiting and request throttling
- [ ] Add CI/CD pipeline (GitHub Actions, Azure DevOps)
- [ ] Add Dockerfile and docker-compose for containerised deployment
- [ ] Add HTTPS enforcement and HSTS headers
- [ ] Move secrets to Azure Key Vault or AWS Secrets Manager
- [ ] Add response caching for product listing
- [ ] Add EF Core migrations for schema management
