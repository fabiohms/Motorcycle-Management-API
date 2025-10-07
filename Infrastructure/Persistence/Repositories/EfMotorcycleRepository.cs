using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Infrastructure.Persistence;

namespace MotorcycleManagementApi.Infrastructure.Persistence.Repositories;

public class EfMotorcycleRepository : IMotorcycleRepository
{
    private readonly AppDbContext _db;
    public EfMotorcycleRepository(AppDbContext db) => _db = db;

    public Task<bool> PlateExistsAsync(string plate, CancellationToken ct = default)
        => _db.Motorcycles.AnyAsync(m => m.Plate == plate, ct);

    public async Task AddAsync(Motorcycle motorcycle, CancellationToken ct = default)
    {
        await _db.Motorcycles.AddAsync(motorcycle, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Motorcycle?> GetByIdAsync(string id, CancellationToken ct = default)
        => _db.Motorcycles.FirstOrDefaultAsync(m => m.Id == id, ct);

    public Task<Motorcycle?> GetByPlateAsync(string plate, CancellationToken ct = default)
        => _db.Motorcycles.FirstOrDefaultAsync(m => m.Plate == plate, ct);

    public async Task<IEnumerable<Motorcycle>> QueryAsync(string? plate, CancellationToken ct = default)
    {
        var q = _db.Motorcycles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(plate)) q = q.Where(m => m.Plate == plate);
        return await q.ToListAsync(ct);
    }

    public async Task UpdateAsync(Motorcycle motorcycle, CancellationToken ct = default)
    {
        _db.Motorcycles.Update(motorcycle);
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(string id, CancellationToken ct = default)
    {
        var mc = await _db.Motorcycles.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (mc != null)
        {
            _db.Motorcycles.Remove(mc);
            await _db.SaveChangesAsync(ct);
        }
    }

    public Task<bool> HasRentalsAsync(string id, CancellationToken ct = default)
        => _db.Rentals.AnyAsync(r => r.MotorcycleId == id, ct);
}
