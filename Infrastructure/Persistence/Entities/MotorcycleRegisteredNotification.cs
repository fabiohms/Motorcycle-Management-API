using System;

namespace MotorcycleManagementApi.Infrastructure.Persistence.Entities;

public class MotorcycleRegisteredNotification
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string MotorcycleId { get; set; } = string.Empty;
    public string Plate { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
