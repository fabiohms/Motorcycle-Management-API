using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Events;
using MotorcycleManagementApi.Infrastructure.Consumers;
using MotorcycleManagementApi.Infrastructure.Persistence;
using MotorcycleManagementApi.Infrastructure.Persistence.Entities;

namespace MotorcycleManagementApi.Infrastructure.Consumers.Projections;

public class EfMotorcycleRegisteredProjection : IMotorcycleRegisteredProjection
{
    private readonly AppDbContext _db;
    public EfMotorcycleRegisteredProjection(AppDbContext db) => _db = db;

    public async Task StoreAsync(MotorcycleRegistered evt, CancellationToken ct = default)
    {
        var entity = new MotorcycleRegisteredNotification
        {
            MotorcycleId = evt.MotorcycleId,
            Plate = evt.Plate,
            Year = evt.Year
        };
        _db.MotorcycleRegisteredNotifications.Add(entity);
        await _db.SaveChangesAsync(ct);
    }
}
