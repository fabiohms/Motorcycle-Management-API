# Motorcycle Management API

A complete REST API for managing motorcycles, couriers, and rentals built with .NET 8, Entity Framework Core, PostgreSQL, RabbitMQ, and Redis.

## ??? Architecture

- **API**: ASP.NET Core 8.0 Web API
- **Database**: PostgreSQL with Entity Framework Core
- **Messaging**: RabbitMQ for event-driven architecture
- **Cache**: Redis for notifications and caching
- **Containerization**: Docker & Docker Compose

## ?? Features

- **Motorcycle Management**: Register, query, update plates, and remove motorcycles
- **Courier Management**: Register couriers with CNH validation and image upload
- **Rental System**: Create rentals with different plans and calculate costs
- **Event-Driven Notifications**: Automatic notifications for 2024 motorcycles
- **API Documentation**: Swagger/OpenAPI integration
- **Health Checks**: Built-in health monitoring

## ??? Prerequisites

Before you begin, ensure you have the following installed:

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (required)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (optional, for local development)
- [Git](https://git-scm.com/) (to clone the repository)

## ?? Quick Start (Docker - Recommended)

### 1. Clone the Repository
```bash
git clone https://github.com/fabiohms/Motorcycle-Management-API.git
cd Motorcycle-Management-API
```

### 2. Start All Services
```bash
# Start all services (API + Database + Messaging)
docker-compose -f docker-compose.dev.yml up -d
```

### 3. Wait for Services to Initialize
```bash
# Wait about 30-60 seconds for all services to be ready
# You can monitor the startup process with:
docker-compose -f docker-compose.dev.yml logs -f
```

### 4. Verify Services Are Running
```bash
# Check service status
docker-compose -f docker-compose.dev.yml ps

# All services should show "Up" status
# The API might take a minute to fully start
```

### 5. Access the Application
- **API Documentation**: http://localhost:5000/swagger
- **Health Check**: http://localhost:5000/health
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

## ?? Service Endpoints

| Service | URL | Credentials |
|---------|-----|-------------|
| **API (Swagger)** | http://localhost:5000/swagger | - |
| **API Health** | http://localhost:5000/health | - |
| **RabbitMQ Management** | http://localhost:15672 | guest/guest |
| **PostgreSQL** | localhost:5432 | postgres/postgres |
| **Redis** | localhost:6379 | (no auth) |

## ?? API Endpoints

### Motorcycles (`/motos`)
- `POST /motos` - Register a new motorcycle
- `GET /motos` - Query motorcycles (with optional plate filter)
- `PUT /motos/{id}/placa` - Update motorcycle plate
- `DELETE /motos/{id}` - Remove motorcycle

### Couriers (`/entregadores`)
- `POST /entregadores` - Register a new courier
- `POST /entregadores/{id}/cnh` - Upload CNH image

### Rentals (`/locacao`)
- `POST /locacao` - Create a new rental
- `PUT /locacao/{id}/devolucao` - Return rental and calculate total

## ?? Testing the API

### 1. Register a Motorcycle
```json
POST http://localhost:5000/motos
Content-Type: application/json

{
  "identificador": "moto-001",
  "ano": 2024,
  "modelo": "Honda CB600F",
  "placa": "ABC1234"
}
```

### 2. Register a Courier
```json
POST http://localhost:5000/entregadores
Content-Type: application/json

{
  "identificador": "courier-001",
  "nome": "João Silva",
  "cnpj": "12.345.678/0001-90",
  "data_nascimento": "1990-05-15",
  "numero_cnh": "12345678901",
  "tipo_cnh": "A"
}
```

### 3. Create a Rental
```json
POST http://localhost:5000/locacao
Content-Type: application/json

{
  "entregador_id": "courier-001",
  "moto_id": "moto-001",
  "plano": 7
}
```

## ?? Development Setup (Local API)

If you prefer to run the API locally while using Docker for dependencies:

### 1. Start Dependencies Only
```bash
# Start only PostgreSQL, RabbitMQ, and Redis
docker-compose -f docker-compose.dev.yml up postgres rabbitmq redis -d
```

### 2. Run API Locally
```bash
# Run the API on your local machine
dotnet run --environment=Development --urls="http://localhost:5000"
```

This approach is useful for:
- Debugging with breakpoints
- Hot reload during development
- Direct access to application logs

## ?? Environment Configuration

The application uses different configurations for different environments:

- **Container Mode**: API runs in Docker with container networking
- **Local Mode**: API runs locally, connects to Docker services
- **Development**: Uses development credentials and detailed logging

### Default Credentials (Development)
- **PostgreSQL**: `postgres/postgres`
- **RabbitMQ**: `guest/guest`
- **Redis**: No authentication

## ?? Docker Commands

### Essential Commands
```bash
# Start all services
docker-compose -f docker-compose.dev.yml up -d

# View logs (all services)
docker-compose -f docker-compose.dev.yml logs -f

# View API logs only
docker-compose -f docker-compose.dev.yml logs -f api

# Stop all services
docker-compose -f docker-compose.dev.yml down

# Rebuild and restart
docker-compose -f docker-compose.dev.yml up -d --build

# Check service status
docker-compose -f docker-compose.dev.yml ps
```

### Troubleshooting Commands
```bash
# Remove all containers and volumes (reset)
docker-compose -f docker-compose.dev.yml down -v

# Check container resource usage
docker stats

# Access container shell
docker exec -it motorcycle-api bash
docker exec -it motorcyclemanagementapi-postgres-1 psql -U postgres -d motorcycle
```

## ?? Monitoring & Logs

### Health Checks
- API Health: http://localhost:5000/health
- Service Status: `docker-compose -f docker-compose.dev.yml ps`

### Logs
```bash
# All services
docker-compose -f docker-compose.dev.yml logs -f

# Specific service
docker-compose -f docker-compose.dev.yml logs -f api
docker-compose -f docker-compose.dev.yml logs -f postgres
docker-compose -f docker-compose.dev.yml logs -f rabbitmq
```

### Database Access
```bash
# Connect to PostgreSQL
docker exec -it motorcyclemanagementapi-postgres-1 psql -U postgres -d motorcycle

# View tables
\dt

# Query notifications
SELECT * FROM motorcycle_notifications;
```

## ?? Event System

The application includes an event-driven notification system:

1. **When a motorcycle is registered** ? Event is published to RabbitMQ
2. **Consumer processes events** ? Filters for motorcycles with year 2024
3. **Notifications are stored** ? Saved in PostgreSQL for future queries

### View Notifications
```sql
-- Connect to database and run:
SELECT * FROM motorcycle_notifications WHERE "Year" = 2024;
```

## ??? Troubleshooting

### Common Issues

#### ?? Database Connection Errors
```
Error: Failed to connect to 127.0.0.1:5432
Connection refused
```

**Symptoms:**
- API logs show PostgreSQL connection errors
- Health check fails
- API endpoints return 500 errors

**Solutions:**
```bash
# 1. Check if PostgreSQL container is running
docker-compose -f docker-compose.dev.yml ps postgres

# 2. Check PostgreSQL logs
docker-compose -f docker-compose.dev.yml logs postgres

# 3. Restart PostgreSQL container
docker-compose -f docker-compose.dev.yml restart postgres

# 4. Wait for health check to pass
docker-compose -f docker-compose.dev.yml ps
# Look for "(healthy)" status on postgres service

# 5. Restart API container after PostgreSQL is healthy
docker-compose -f docker-compose.dev.yml restart api
```

#### ?? Docker Desktop Not Running
```bash
# Error: Cannot connect to the Docker daemon
# Solution: Start Docker Desktop and wait for it to be ready
```

#### ?? Port Already in Use
```bash
# Error: Port 5000 is already allocated
# Solution: Stop other services or change ports in docker-compose.dev.yml
```

#### ?? API Container Keeps Restarting
```bash
# Check API logs for detailed error information
docker-compose -f docker-compose.dev.yml logs api

# Common causes:
# 1. Database not ready (wait for PostgreSQL health check)
# 2. RabbitMQ not ready (wait for RabbitMQ health check)
# 3. Configuration issues (check environment variables)
```

#### ?? RabbitMQ Connection Issues
```bash
# Check RabbitMQ status
docker-compose -f docker-compose.dev.yml ps rabbitmq

# Access RabbitMQ Management UI
# http://localhost:15672 (guest/guest)

# Restart RabbitMQ if needed
docker-compose -f docker-compose.dev.yml restart rabbitmq
```

### ? Startup Success Indicators

Look for these signs that everything is working:

#### 1. Container Status
```bash
docker-compose -f docker-compose.dev.yml ps
```
All services should show "Up" and PostgreSQL/RabbitMQ should show "(healthy)".

#### 2. API Logs (Success)
```
? Database connection successful
? Database migrations completed successfully
? RabbitMQ consumer connected
? Now listening on: http://[::]:8080
? Application started
```

#### 3. Health Check
```bash
curl http://localhost:5000/health
# Should return: {"status":"healthy","timestamp":"..."}
```

#### 4. Swagger UI
Open http://localhost:5000/swagger - you should see the API documentation.

### ?? Complete Reset Procedure
```bash
# If everything fails, start fresh:
docker-compose -f docker-compose.dev.yml down -v
docker system prune -f
docker-compose -f docker-compose.dev.yml up -d --build

# Wait 2-3 minutes for full initialization
# Monitor with: docker-compose -f docker-compose.dev.yml logs -f
```

## ?? Project Structure

```
MotorcycleManagementApi/
??? Controllers/              # API Controllers
??? Domain/                   # Domain entities and interfaces
?   ??? Entities/            # Business entities
?   ??? Events/              # Domain events
?   ??? Repositories/        # Repository interfaces
?   ??? ValueObjects/        # Value objects
??? Application/             # Application layer
?   ??? DTOs/               # Data Transfer Objects
?   ??? UseCases/           # Use case implementations
??? Infrastructure/         # Infrastructure layer
?   ??? Consumers/          # Event consumers
?   ??? Messaging/          # RabbitMQ implementation
?   ??? Persistence/        # EF Core & database
?   ??? Storage/            # File storage
??? docker-compose.dev.yml  # Docker services
??? Dockerfile             # API container definition
??? README.md              # This file
```

## ?? Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test your changes using Docker Compose
5. Submit a pull request

## ?? License

This project is licensed under the MIT License.

---

## ?? Need Help?

If you encounter any issues:

1. Check the [Troubleshooting](#-troubleshooting) section above
2. View service logs: `docker-compose -f docker-compose.dev.yml logs -f`
3. Verify all services are running: `docker-compose -f docker-compose.dev.yml ps`
4. Check the health endpoint: http://localhost:5000/health
5. Try the complete reset procedure if nothing else works

### ?? Support Checklist

Before seeking help, please provide:
- [ ] Output of `docker-compose -f docker-compose.dev.yml ps`
- [ ] API logs: `docker-compose -f docker-compose.dev.yml logs api`
- [ ] Health check result: `curl http://localhost:5000/health`
- [ ] Your operating system and Docker Desktop version

**Happy coding!** ??