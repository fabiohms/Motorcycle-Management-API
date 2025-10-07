using Microsoft.EntityFrameworkCore;
using MotorcycleManagementApi.Application.UseCases;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Domain.Services;
using MotorcycleManagementApi.Infrastructure.Consumers; // for IMotorcycleRegisteredProjection
using MotorcycleManagementApi.Infrastructure.Consumers.Hosted;
using MotorcycleManagementApi.Infrastructure.Consumers.Projections;
using MotorcycleManagementApi.Infrastructure.Messaging.RabbitMq;
using MotorcycleManagementApi.Infrastructure.Persistence;
using MotorcycleManagementApi.Infrastructure.Persistence.Repositories;
using MotorcycleManagementApi.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Motorcycle Management API", Version = "v1" });
});

// EF Core PostgreSQL - prioritize environment variables for containers
var connStr = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION") ??
              builder.Configuration.GetConnectionString("Postgres") ??
              builder.Configuration["POSTGRES_CONNECTION"] ??
              "Host=localhost;Port=5432;Database=motorcycle;Username=postgres;Password=postgres";

Console.WriteLine($"Using connection string: {connStr.Replace("Password=postgres", "Password=***")}");

builder.Services.AddDbContext<AppDbContext>(opt => 
{
    opt.UseNpgsql(connStr);
    if (builder.Environment.IsDevelopment())
    {
        opt.EnableSensitiveDataLogging();
        opt.EnableDetailedErrors();
    }
});

// Repositories
builder.Services.AddScoped<IMotorcycleRepository, EfMotorcycleRepository>();
builder.Services.AddScoped<ICourierRepository, EfCourierRepository>();
builder.Services.AddScoped<IRentalRepository, EfRentalRepository>();

// Domain Services
builder.Services.AddScoped<IImageStorage, LocalImageStorage>();

// Use Cases
builder.Services.AddScoped<RegisterMotorcycle>();
builder.Services.AddScoped<QueryMotorcycles>();
builder.Services.AddScoped<ChangeMotorcyclePlate>();
builder.Services.AddScoped<RemoveMotorcycle>();
builder.Services.AddScoped<RegisterCourier>();
builder.Services.AddScoped<UpdateCourierCnhImage>();
builder.Services.AddScoped<CreateRental>();
builder.Services.AddScoped<CalculateRentalTotal>();

// RabbitMQ configuration - prioritize environment variables for containers
var rabbitOptions = new RabbitMqOptions
{
    HostName = Environment.GetEnvironmentVariable("RabbitMQ__HostName") ?? "localhost",
    Port = int.TryParse(Environment.GetEnvironmentVariable("RabbitMQ__Port"), out var port) ? port : 5672,
    UserName = Environment.GetEnvironmentVariable("RabbitMQ__UserName") ?? "guest",
    Password = Environment.GetEnvironmentVariable("RabbitMQ__Password") ?? "guest",
    VirtualHost = Environment.GetEnvironmentVariable("RabbitMQ__VirtualHost") ?? "/",
    Exchange = Environment.GetEnvironmentVariable("RabbitMQ__Exchange") ?? "domain-events"
};

builder.Services.AddSingleton(rabbitOptions);
builder.Services.AddSingleton<IMessageBus, RabbitMqMessageBus>();

// Always register EF projection as primary
builder.Services.AddScoped<IMotorcycleRegisteredProjection, EfMotorcycleRegisteredProjection>();

// Consumer for MotorcycleRegistered events using RabbitMQ
builder.Services.AddHostedService<MotorcycleRegisteredHostedService>();

var app = builder.Build();

// Database initialization with retry logic
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var dbLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    var maxRetries = 5;
    var retryDelay = TimeSpan.FromSeconds(2);
    
    for (int retry = 1; retry <= maxRetries; retry++)
    {
        try
        {
            dbLogger.LogInformation("Attempt {Retry}/{MaxRetries}: Checking database connection...", retry, maxRetries);
            await context.Database.CanConnectAsync();
            dbLogger.LogInformation("Database connection successful.");
            
            dbLogger.LogInformation("Running database migrations...");
            await context.Database.MigrateAsync();
            dbLogger.LogInformation("Database migrations completed successfully.");
            break; // Success, exit retry loop
        }
        catch (Exception ex)
        {
            dbLogger.LogWarning(ex, "Attempt {Retry}/{MaxRetries}: Database setup failed.", retry, maxRetries);
            
            if (retry == maxRetries)
            {
                dbLogger.LogError("All database connection attempts failed. Application will continue but database operations may fail.");
                if (app.Environment.IsProduction())
                {
                    throw; // In production, fail fast if database is not available
                }
            }
            else
            {
                dbLogger.LogInformation("Retrying in {Delay} seconds...", retryDelay.TotalSeconds);
                await Task.Delay(retryDelay);
            }
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Motorcycle Management API v1");
        c.RoutePrefix = "swagger"; // Traditional Swagger path
        c.DisplayRequestDuration();
        c.EnableTryItOutByDefault();
    });
}

// Enable Swagger in production for testing
if (app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Motorcycle Management API v1");
        c.RoutePrefix = "swagger";
    });
}

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { 
    status = "healthy", 
    timestamp = DateTime.UtcNow,
    environment = app.Environment.EnvironmentName,
    version = "1.0.0"
}));

// Root endpoint redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);
logger.LogInformation("Connection String: {ConnectionString}", connStr.Replace("Password=postgres", "Password=***"));
logger.LogInformation("Application starting...");

if (app.Environment.IsDevelopment())
{
    logger.LogInformation("Swagger UI: http://localhost:5000/swagger");
    logger.LogInformation("Health Check: http://localhost:5000/health");
}
else
{
    logger.LogInformation("Swagger UI: http://localhost:8080/swagger");
    logger.LogInformation("Health Check: http://localhost:8080/health");
}

logger.LogInformation("Message Bus: RabbitMQ (Host: {RabbitHost})", rabbitOptions.HostName);
logger.LogInformation("Consumer: RabbitMQ MotorcycleRegistered (Year 2024 filter)");
logger.LogInformation("Projection: EF Core (PostgreSQL database)");

app.Run();
