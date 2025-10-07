using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Infrastructure.Persistence.Repositories;

public class EfRentalRepository : IRentalRepository
{
    private readonly AppDbContext _db;
    public EfRentalRepository(AppDbContext db) => _db = db;

    public Task<bool> MotorcycleIsRentedAsync(string motorcycleId, DateTime date, CancellationToken ct = default)
        => _db.Rentals.AnyAsync(r => r.MotorcycleId == motorcycleId && r.StartDate <= date && r.ExpectedEndDate >= date, ct);

    public async Task AddAsync(Rental rental, CancellationToken ct = default)
    {
        await _db.Rentals.AddAsync(rental, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Rental?> GetByIdAsync(string id, CancellationToken ct = default)
        => _db.Rentals.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task UpdateAsync(Rental rental, CancellationToken ct = default)
    {
        _db.Rentals.Update(rental);
        await _db.SaveChangesAsync(ct);
    }
}
