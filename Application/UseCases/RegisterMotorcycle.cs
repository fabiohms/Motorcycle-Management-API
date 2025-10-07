using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Application.DTOs;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Events;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Domain.Services;

namespace MotorcycleManagementApi.Application.UseCases;

public class RegisterMotorcycle
{
    private readonly IMotorcycleRepository _repo;
    private readonly IMessageBus _bus;

    public RegisterMotorcycle(IMotorcycleRepository repo, IMessageBus bus)
    {
        _repo = repo;
        _bus = bus;
    }

    public async Task<MotorcycleResponse> HandleAsync(RegisterMotorcycleRequest request, CancellationToken ct = default)
    {
        var normalizedPlate = request.Plate.Trim().ToUpperInvariant();
        if (await _repo.PlateExistsAsync(normalizedPlate, ct))
            throw new InvalidOperationException("Plate already exists.");

        var mc = new Motorcycle(request.Id, request.Year, request.Model, normalizedPlate);
        await _repo.AddAsync(mc, ct);

        await _bus.PublishAsync(new MotorcycleRegistered(mc.Id, mc.Year, mc.Model, mc.Plate), ct);

        return new MotorcycleResponse(mc.Id, mc.Year, mc.Model, mc.Plate);
    }
}
