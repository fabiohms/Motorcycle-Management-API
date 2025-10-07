using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Domain.Repositories;

public interface ICourierRepository
{
    Task<bool> CnpjExistsAsync(string cnpj, CancellationToken ct = default);
    Task<bool> CnhNumberExistsAsync(string cnhNumber, CancellationToken ct = default);
    Task AddAsync(Courier courier, CancellationToken ct = default);
    Task<Courier?> GetByIdAsync(string id, CancellationToken ct = default);
    Task UpdateAsync(Courier courier, CancellationToken ct = default);
}
