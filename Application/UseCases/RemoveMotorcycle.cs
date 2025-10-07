using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Application.UseCases;

public class RemoveMotorcycle
{
    private readonly IMotorcycleRepository _repo;

    public RemoveMotorcycle(IMotorcycleRepository repo)
    {
        _repo = repo;
    }

    public async Task HandleAsync(string motorcycleId, CancellationToken ct = default)
    {
        if (await _repo.HasRentalsAsync(motorcycleId, ct))
            throw new InvalidOperationException("Cannot remove motorcycle with rentals.");
        await _repo.RemoveAsync(motorcycleId, ct);
    }
}
