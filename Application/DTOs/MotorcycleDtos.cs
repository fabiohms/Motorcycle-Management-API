using System;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Application.DTOs;

public record RegisterMotorcycleRequest(string Id, int Year, string Model, string Plate);
public record MotorcycleResponse(string Id, int Year, string Model, string Plate);
