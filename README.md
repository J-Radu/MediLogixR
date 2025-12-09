# MediLogix - Refactored Architecture

## Overview

This project is a **refactored version** of the original MediLogix system, redesigned with modern architectural patterns to improve scalability, maintainability, and domain isolation.

### Architectural Patterns

- **Modular Monolith**: Business capabilities organized into independent, loosely-coupled modules
- **CQRS (Command Query Responsibility Segregation)**: Separation of read and write operations
- **Event-Driven Architecture**: Modules communicate through domain and integration events

## Architecture Overview

The system is organized into the following main directories:

### 📦 `/src/Modules`

Contains independent business modules, each representing a bounded context:

- **IdentityAccess**: User authentication, authorization, and access control
- **EmployeeManagement**: Employee profiles, roles, and organizational structure
- **DeviceManagement**: Medical device tracking, maintenance, and inventory
- **Compliance**: Regulatory compliance, certifications, and audit trails
- **Audit**: System-wide audit logging and activity tracking

Each module follows a vertical slice architecture with its own:
- Domain models and business logic
- Commands and queries (CQRS)
- Event handlers
- Data access layer
- Module-specific API endpoints

### 🔧 `/src/Infrastructure`

Cross-cutting infrastructure concerns:

- **Persistence**: Database configuration and Entity Framework Core setup
- **Migrations**: Database schema migrations
- Shared infrastructure services (messaging, logging, etc.)

### 🌐 `/src/Shared`

Reusable components shared across modules:

- **CQRS**: Base interfaces and abstractions for commands/queries
- **Events**: Domain event infrastructure
- **IntegrationEvents**: Cross-module event contracts
- **Common**: Shared utilities, extensions, and primitives

### 🚀 `/src/WebApi`

API Gateway and application entry point:

- Dependency injection configuration
- Middleware pipeline
- Module registration
- Swagger/OpenAPI documentation

## Technology Stack

- **.NET 8**: Application framework
- **PostgreSQL**: Relational database
- **RabbitMQ**: Message broker for event-driven communication
- **Entity Framework Core**: ORM and data access
- **MediatR**: In-process messaging for CQRS
- **Docker**: Containerization and orchestration

## Getting Started

### Prerequisites

- Docker Desktop installed
- Docker Compose v3.8+

### Running the Application

#### Start all services
```bash
docker-compose up -d
```

#### Stop services
```bash
docker-compose down
```

#### Stop and remove volumes (deletes all data)
```bash
docker-compose down -v
```

#### Rebuild API after code changes
```bash
docker-compose up -d --build webapi
```

#### View logs
```bash
# All services
docker-compose logs -f

# API only
docker-compose logs -f webapi

# PostgreSQL only
docker-compose logs -f postgres
```

#### Check service status
```bash
docker-compose ps
```

## Services

### PostgreSQL Database
- Port: `5432`
- Database: `medilogix`
- User: `postgres`
- Password: `postgres123`

### RabbitMQ (Event Bus)
- AMQP Port: `5672`
- Management UI: http://localhost:15672
- User: `guest`
- Password: `guest`

### MediLogix API
- Port: `5000`
- Swagger UI: http://localhost:5000/swagger
- Environment: `Docker`

## Database Migrations

Database migrations are automatically applied when the API starts.

## Module Communication

Modules communicate through:

1. **Integration Events** (asynchronous): For cross-module communication via RabbitMQ
2. **Domain Events** (in-process): For within-module communication
3. **Shared Abstractions**: Through contracts defined in `/src/Shared`

## Development Guidelines

- Each module should be **autonomous** and **loosely coupled**
- Avoid direct dependencies between modules
- Use **Integration Events** for cross-module communication
- Keep **domain logic** within module boundaries
- Follow **CQRS** patterns for separating reads and writes
- Maintain **clean architecture** principles within each module

## Troubleshooting

### API won't start
1. Check logs: `docker-compose logs -f webapi`
2. Verify PostgreSQL health: `docker-compose ps postgres`

### Database connection error
1. Check if PostgreSQL is running: `docker-compose ps postgres`
2. Wait a few seconds for PostgreSQL to be ready
3. Restart API: `docker-compose restart webapi`

### Port already in use
Modify ports in `docker-compose.yml`:
```yaml
ports:
  - "5001:8080"  # Change 5001 to any available port
```

## License

This is a refactored educational project based on the original MediLogix system.
