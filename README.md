# Marketplace API

A multi-vendor marketplace backend built with **ASP.NET Core 10**, **Clean Architecture**, and **Domain-Driven Design (DDD)**.

The application provides the backend functionality for a marketplace where customers can browse products, manage carts, place orders, make payments, and leave reviews. Vendors can manage their products, while administrative features support platform-level user management.

The project uses CQRS with MediatR to organize application operations and keeps business rules separate from infrastructure concerns.

## Table of Contents

- [Overview](#overview)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Core Features](#core-features)
- [Main Business Flows](#main-business-flows)
- [Infrastructure](#infrastructure)
- [Running Locally](#running-locally)
- [Configuration](#configuration)
- [API and Monitoring Endpoints](#api-and-monitoring-endpoints)
- [Development Notes](#development-notes)

## Overview

This project is organized around the main responsibilities of a multi-vendor marketplace.

| Actor | Responsibilities |
|---|---|
| Customer | Register, browse products, manage cart, place orders, make payments, and submit reviews |
| Vendor | Create a vendor profile and manage product listings |
| Admin | Manage users and platform-level operations |

The application is built as a modular monolith. Its business capabilities are organized into separate feature areas while sharing one application and database infrastructure.

The main goal is to keep business operations maintainable as the marketplace grows, without introducing unnecessary distributed-system complexity.

## Technology Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core 10 |
| Language | C# |
| Architecture | Clean Architecture, DDD |
| Application pattern | CQRS, MediatR |
| Validation | FluentValidation |
| Database | PostgreSQL |
| ORM | Entity Framework Core 10 |
| Authentication | ASP.NET Core Identity, JWT |
| Payment gateway | Khalti |
| Background jobs | Hangfire |
| Email | SMTP |
| Image storage | Cloudinary |
| HTTP resilience | Microsoft.Extensions.Http.Resilience / Polly |
| Logging | Serilog |
| Metrics | OpenTelemetry, Prometheus |
| Dashboards | Grafana |
| Containerization | Docker, Docker Compose |

## Architecture

The solution is divided into four projects. Each project has a specific responsibility.

```text
                 MarketPlace.API
                       |
                       v
              MarketPlace.Application
                       |
                       v
                MarketPlace.Domain

        MarketPlace.Infrastructure
          implements Application
          interfaces and persistence
```

### API

`MarketPlace.API` is the entry point of the application.

Its responsibilities include:

- Exposing HTTP endpoints through controllers.
- Handling authentication and authorization middleware.
- Sending commands and queries to MediatR.
- Converting application results into HTTP responses.
- Registering presentation-related services.
- Exposing health and metrics endpoints.

Controllers should remain thin. Business rules belong in the application and domain layers.

### Application

`MarketPlace.Application` contains the use cases of the system.

It is organized around features rather than technical operations alone.

Responsibilities include:

- Commands and queries.
- Command and query handlers.
- Request validation.
- DTOs and application models.
- Application interfaces for repositories and external services.
- Coordination of domain operations.
- Handling domain events.

MediatR is used to dispatch commands and queries to their respective handlers.

The Application layer defines abstractions for infrastructure dependencies without depending on their concrete implementations.

### Domain

`MarketPlace.Domain` contains the core business model.

It includes:

- Domain entities and aggregates.
- Value objects.
- Enums representing business states.
- Domain events.
- Domain exceptions and errors.
- Result pattern and common domain abstractions.

The domain layer is responsible for enforcing business rules and protecting valid state transitions.

It does not depend on the API, database implementation, or external service providers.

### Infrastructure

`MarketPlace.Infrastructure` implements the technical details required by the application.

It contains:

- EF Core database context and configurations.
- Repository implementations.
- Unit of Work.
- ASP.NET Core Identity and JWT services.
- External payment integration.
- Email and image storage services.
- Hangfire background processing.
- Hosted workers.
- Database and infrastructure configuration.

This keeps database access, external integrations, and background processing out of the domain model.

## Project Structure

The main solution structure is:

```text
Marketplace/
│
├── src/
│   │
│   ├── MarketPlace.API/
│   │   ├── Controllers/
│   │   ├── Extensions/
│   │   ├── Handlers/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── MarketPlace.Application/
│   │   ├── Common/
│   │   │   ├── Behaviors/
│   │   │   ├── Interfaces/
│   │   │   └── Models/
│   │   │
│   │   ├── Features/
│   │   │   ├── Admin/
│   │   │   ├── Auth/
│   │   │   ├── Carts/
│   │   │   ├── Categories/
│   │   │   ├── Orders/
│   │   │   ├── Payments/
│   │   │   ├── Products/
│   │   │   ├── Reservations/
│   │   │   ├── Reviews/
│   │   │   └── Vendors/
│   │   │
│   │   └── Extensions/
│   │
│   ├── MarketPlace.Domain/
│   │   ├── Carts/
│   │   ├── Categories/
│   │   ├── Common/
│   │   ├── Orders/
│   │   ├── Payments/
│   │   ├── Products/
│   │   ├── Reviews/
│   │   └── Vendors/
│   │
│   └── MarketPlace.Infrastructure/
│       ├── BackgroundJobs/
│       ├── Extensions/
│       ├── ExternalServices/
│       ├── Identity/
│       ├── Migrations/
│       └── Persistence/
│
├── docker/
│   └── prometheus/
│       └── prometheus.yml
│
├── docs/
│   └── infrastructure-and-complexity-guide.md
│
├── Dockerfile
├── docker-compose.yml
├── Marketplace.sln
└── README.md
```

### Application feature organization

Each feature contains the operations related to that part of the marketplace.

For example:

```text
Features/
└── Products/
    ├── Command/
    │   ├── Create/
    │   ├── Update/
    │   └── Delete/
    │
    ├── Queries/
    │   ├── GetProductDetail/
    │   └── GetProductsList/
    │
    ├── DomainEvents/
    └── Dtos/
```

Commands represent operations that change application state. Queries retrieve data without changing it.

This organization makes individual use cases easier to locate, test, and maintain.

## Core Features

### Authentication and Identity

Authentication is implemented using ASP.NET Core Identity and JWT.

Current functionality includes:

- User registration.
- User login.
- Access token generation.
- Refresh token handling.
- Role management.
- Current-user access through the authenticated request context.

The initial roles are:

- `Customer`
- `Vendor`
- `Admin`

Role-based authorization policies are registered for protecting endpoints.

### Vendor Management

The vendor feature manages vendor profiles.

It includes:

- Vendor creation.
- Vendor detail retrieval.
- Vendor listing.
- Vendor profile management.

Vendor-related business rules are maintained in the Domain layer.

### Product Management

The product feature manages marketplace listings.

It includes:

- Product creation.
- Product updates.
- Product deletion.
- Product detail retrieval.
- Product listing.

Products contain information such as name, description, price, stock, SKU, images, tags, and status.

Product operations must respect vendor ownership and product business rules.

### Categories

Categories organize products into groups.

The category feature provides category creation and domain-level category management.

### Cart

The cart feature manages the customer's selected products.

It includes:

- Adding products to a cart.
- Changing item quantities.
- Removing cart items.
- Cart-related validation.

Cart operations must account for product availability and valid quantities.

### Orders

The order feature handles the order lifecycle.

It includes:

- Order creation.
- Order retrieval.
- Retrieving a customer's orders.
- Order cancellation.
- Order confirmation.
- Order processing.
- Order shipping.
- Order delivery.

Order operations coordinate product availability, stock reservation, payment state, and order status transitions.

### Payments

The payment feature manages payment-related operations.

It includes:

- Payment creation.
- Payment completion.
- Payment failure handling.
- Refund processing.
- Pending refund processing.
- Khalti payment integration.

The Khalti integration uses the provider's payment initiation and lookup flow to verify payment status.

Payment operations are kept separate from the order lifecycle and coordinate with orders through application operations and domain events.

### Reviews

The review feature allows customers to submit reviews and retrieve review information.

Review-related business rules are handled by the application and domain layers.

### Reservations

The reservation feature handles expiration of reserved order stock.

An `ExpiredReservationWorker` periodically checks for expired reservations and dispatches the corresponding application command.

### Admin

The admin feature contains administrative use cases.

The current application structure includes user-management operations such as:

- Retrieving users.
- Changing user roles.
- Updating user status.

Administrative endpoints should be protected by the `AdminOnly` authorization policy.

## Main Business Flows

### 1. Registration and Authentication

```text
Client
  |
  v
AuthController
  |
  v
Register / Login Command
  |
  v
Application Handler
  |
  v
IdentityAuthService
  |
  v
ASP.NET Core Identity
  |
  v
JWT Access Token
```

The authentication service uses ASP.NET Core Identity for user management and the JWT service for token generation.

### 2. Order and Payment Flow

```text
Customer
   |
   v
Add products to cart
   |
   v
Create Order
   |
   v
Reserve stock
   |
   v
Create Payment
   |
   v
Khalti Payment
   |
   v
Verify payment
   |
   v
Payment completed
   |
   v
Commit reserved stock
   |
   v
Confirm Order
```

The order flow uses stock reservation to avoid permanently deducting stock before payment succeeds.

If payment is unsuccessful or the reservation expires, the corresponding failure and expiration workflows handle the reserved stock.

### 3. Background Processing

Some operations should not block an HTTP request.

Hangfire is used for background jobs such as email processing. Hosted workers handle periodic tasks such as expired reservations and pending refunds.

```text
Application operation
        |
        v
Background job requested
        |
        v
Hangfire queue
        |
        v
Hangfire worker
        |
        v
Job execution
        |
        v
External service
```

The application uses a background-job abstraction so application handlers do not need to depend directly on Hangfire.

## Infrastructure

### Database and Persistence

PostgreSQL is used as the primary relational database.

Entity Framework Core provides database access through:

- `ApplicationDbContext`
- Entity configurations.
- Repository implementations.
- Unit of Work.
- EF Core migrations.

The database context is registered with context pooling and Npgsql retry configuration.

Repositories are used to access domain entities, while Unit of Work coordinates persistence.

### Identity and Authorization

ASP.NET Core Identity handles user and role management.

JWT bearer authentication is used to authenticate API requests.

Authorization policies are defined for the main marketplace roles.

### Payment Integration

Khalti is integrated as the payment provider.

The integration uses HTTP clients and resilience configuration for handling transient failures.

Retry behavior is configured carefully so that unsafe payment operations are not automatically repeated.

### Background Jobs

Hangfire uses PostgreSQL storage for job persistence.

The application uses it for background execution, while hosted background workers handle recurring application tasks.

Current workers include:

- `ExpiredReservationWorker`
- `PendingRefundWorker`

### Email

Email delivery is implemented through an SMTP-based service.

Email operations can be executed through background jobs instead of making the API request wait for delivery.

### Image Storage

Cloudinary is used through an image-storage abstraction.

This keeps image storage implementation details outside the Application and Domain layers.

### Logging and Monitoring

Serilog is used for structured application logging.

OpenTelemetry collects application metrics, including:

- ASP.NET Core request metrics.
- HTTP client metrics.
- .NET runtime metrics.

Prometheus exposes metrics for scraping, and Grafana provides dashboards for monitoring.

### Health Checks

The application exposes separate liveness and readiness endpoints.

- `/health/live` checks whether the application process is running.
- `/health/ready` checks readiness, including database connectivity.

## Running Locally

### Prerequisites

Make sure the following tools are installed:

- .NET 10 SDK.
- PostgreSQL.
- Git.

Docker and Docker Compose can also be used to run the containerized application and monitoring services.

### 1. Clone the repository

```bash
git clone https://github.com/sachinpoudel/marketplace-dotnet.git

cd marketplace-dotnet
```

### 2. Restore dependencies

```bash
dotnet restore Marketplace.sln
```

### 3. Configure application settings

Configure the required database connection, JWT settings, and external service credentials.

See the [Configuration](#configuration) section below.

Keep secrets in environment variables or local configuration files that are not committed to the repository.

### 4. Apply database migrations

The migrations are maintained in the Infrastructure project.

From the repository root, run:

```bash
dotnet ef database update \
  --project src/MarketPlace.Infrastructure \
  --startup-project src/MarketPlace.API
```

Make sure the EF Core CLI tool is installed before running this command.

### 5. Run the API

```bash
dotnet run --project src/MarketPlace.API
```

The API will start using the configured ASP.NET Core environment and application settings.

## Running with Docker Compose

The repository includes a Dockerfile and Docker Compose configuration.

The Compose setup defines:

| Service | Purpose | Port |
|---|---|---|
| API | Marketplace backend | `8080` |
| Prometheus | Metrics collection | `9090` |
| Grafana | Monitoring dashboards | `3000` |
| Elasticsearch | Search infrastructure container | `9200` (localhost only) |

Create the `.env` file required by `docker-compose.yml` and provide the application configuration before starting the containers.

Start the services:

```bash
docker compose up --build
```

Stop the services:

```bash
docker compose down
```

Persistent Docker volumes are configured for Prometheus, Grafana, and Elasticsearch data.

The Elasticsearch container is present in the Compose configuration; a complete product-search integration should be treated as a separate application capability.

## Configuration

The application uses configuration sections for its database and external services.

The main settings include:

| Configuration section | Purpose |
|---|---|
| `ConnectionSettings` | PostgreSQL connection string |
| `JwtSettings` | JWT signing key, issuer, audience, and token lifetimes |
| `KhaltiSettings` | Khalti API and callback configuration |
| `EmailSettings` | SMTP server and sender configuration |
| `HangfireSettings` | Background worker configuration |
| `CloudinarySettings` | Image storage credentials |

For Docker Compose, configuration can be supplied through environment variables using the standard ASP.NET Core configuration format.

For example:

```text
ConnectionSettings__ConnectionString
JwtSettings__SigningKey
JwtSettings__Issuer
JwtSettings__Audience
KhaltiSettings__SecretKey
KhaltiSettings__BaseUrl
EmailSettings__Host
EmailSettings__Port
EmailSettings__Username
EmailSettings__Password
HangfireSettings__WorkerCount
```

Use your own credentials and values. Do not commit real secrets, API keys, signing keys, or database passwords.

## API and Monitoring Endpoints

The API currently exposes controllers for the following areas:

| Controller | Responsibility |
|---|---|
| `AuthController` | Registration, login, and token refresh |
| `VendorController` | Vendor operations |
| `ProductController` | Product operations |
| `CategoryController` | Category operations |
| `CartController` | Cart operations |
| `OrderController` | Order lifecycle |
| `PaymentController` | Payment and Khalti callback |
| `ReviewController` | Review operations |

Additional endpoints:

| Endpoint | Purpose |
|---|---|
| `/` | Basic API response |
| `/health/live` | Liveness check |
| `/health/ready` | Readiness check |
| `/metrics` | Prometheus metrics |
| `/openapi/v1.json` | OpenAPI document in development |

## Development Notes

A few architectural decisions guide the implementation:

**Keep business rules in the Domain layer.**

Entities and aggregates should protect their own valid state transitions. Handlers coordinate use cases but should not become containers for all business rules.

**Keep handlers focused on one use case.**

Commands and queries should have clear responsibilities. Avoid combining unrelated operations into large services.

**Use interfaces for infrastructure dependencies.**

Application handlers should depend on abstractions for repositories, payment gateways, email, image storage, and background jobs.

**Use domain events for important business facts.**

Events allow other parts of the application to react to operations such as payment completion or order state changes without tightly coupling those operations.

**Treat background processing as a separate execution path.**

Jobs can fail independently of the original HTTP request. They should be designed with retries and safe repeated execution in mind.

**Keep infrastructure proportional to the problem.**

The project uses PostgreSQL, Hangfire, and monitoring tools without requiring every feature to become a separate service. Additional infrastructure should be introduced when there is a clear need.

---

## Project Documentation

Additional implementation and architecture notes are maintained in the [`docs`](docs/) directory.

- [Infrastructure and Complexity Guide](docs/infrastructure-and-complexity-guide.md)

## License

