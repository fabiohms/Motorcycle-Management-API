using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Domain.Repositories;

public interface IMotorcycleRepository
{
    Task<bool> PlateExistsAsync(string plate, CancellationToken ct = default);
    Task AddAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task<Motorcycle?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<Motorcycle?> GetByPlateAsync(string plate, CancellationToken ct = default);
    Task<IEnumerable<Motorcycle>> QueryAsync(string? plate, CancellationToken ct = default);
    Task UpdateAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task RemoveAsync(string id, CancellationToken ct = default);
    Task<bool> HasRentalsAsync(string id, CancellationToken ct = default);
}
