using System;

namespace MotorcycleManagementApi.Domain.Events;

public record MotorcycleRegistered(string MotorcycleId, int Year, string Model, string Plate) : IDomainEvent;
