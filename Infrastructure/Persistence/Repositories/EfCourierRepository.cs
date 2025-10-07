using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Domain.ValueObjects;

namespace MotorcycleManagementApi.Infrastructure.Persistence.Repositories;

public class EfCourierRepository : ICourierRepository
{
    private readonly AppDbContext _db;
    public EfCourierRepository(AppDbContext db) => _db = db;

    public Task<bool> CnpjExistsAsync(string cnpj, CancellationToken ct = default)
    {
        // Create a Cnpj value object for comparison (this will format the input)
        var cnpjValueObject = new Cnpj(cnpj);
        return _db.Couriers.AnyAsync(c => c.Cnpj == cnpjValueObject, ct);
    }

    public Task<bool> CnhNumberExistsAsync(string cnhNumber, CancellationToken ct = default)
        => _db.Couriers.AnyAsync(c => c.CnhNumber == cnhNumber, ct);

    public async Task AddAsync(Courier courier, CancellationToken ct = default)
    {
        await _db.Couriers.AddAsync(courier, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Courier?> GetByIdAsync(string id, CancellationToken ct = default)
        => _db.Couriers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task UpdateAsync(Courier courier, CancellationToken ct = default)
    {
        _db.Couriers.Update(courier);
        await _db.SaveChangesAsync(ct);
    }
}
