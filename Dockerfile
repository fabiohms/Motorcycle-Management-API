# Dockerfile for MotorcycleManagementApi (Development/Production)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project file and restore dependencies
COPY ["MotorcycleManagementApi.csproj", "."]
RUN dotnet restore "./MotorcycleManagementApi.csproj"

# Copy source code and build
COPY . .
WORKDIR "/src/."
RUN dotnet build "./MotorcycleManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MotorcycleManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create uploads directory for images
RUN mkdir -p /app/uploads/cnh

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "MotorcycleManagementApi.dll"]