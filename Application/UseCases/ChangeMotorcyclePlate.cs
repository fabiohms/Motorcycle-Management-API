using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Application.UseCases;

public class ChangeMotorcyclePlate
{
    private readonly IMotorcycleRepository _repo;

    public ChangeMotorcyclePlate(IMotorcycleRepository repo)
    {
        _repo = repo;
    }

    public async Task HandleAsync(string motorcycleId, string newPlate, CancellationToken ct = default)
    {
        newPlate = newPlate.Trim().ToUpperInvariant();
        if (await _repo.PlateExistsAsync(newPlate, ct))
            throw new InvalidOperationException("Plate already exists.");

        var mc = await _repo.GetByIdAsync(motorcycleId, ct) ?? throw new InvalidOperationException("Motorcycle not found.");
        mc.ChangePlate(newPlate);
        await _repo.UpdateAsync(mc, ct);
    }
}
