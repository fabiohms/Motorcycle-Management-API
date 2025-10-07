using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Domain.Repositories;

public interface IRentalRepository
{
    Task<bool> MotorcycleIsRentedAsync(string motorcycleId, DateTime date, CancellationToken ct = default);
    Task AddAsync(Rental rental, CancellationToken ct = default);
    Task<Rental?> GetByIdAsync(string id, CancellationToken ct = default);
    Task UpdateAsync(Rental rental, CancellationToken ct = default);
}
