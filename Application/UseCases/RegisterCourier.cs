using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Application.DTOs;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Domain.ValueObjects;

namespace MotorcycleManagementApi.Application.UseCases;

public class RegisterCourier
{
    private readonly ICourierRepository _repo;

    public RegisterCourier(ICourierRepository repo)
    {
        _repo = repo;
    }

    public async Task<string> HandleAsync(RegisterCourierRequest request, CancellationToken ct = default)
    {
        var cnpj = new Cnpj(request.Cnpj);

        if (await _repo.CnpjExistsAsync(cnpj.Value, ct))
            throw new InvalidOperationException("CNPJ already exists.");
        if (await _repo.CnhNumberExistsAsync(request.CnhNumber, ct))
            throw new InvalidOperationException("CNH number already exists.");

        var courier = new Courier(request.Id, request.Name, cnpj, request.BirthDate, request.CnhNumber, request.CnhType);
        await _repo.AddAsync(courier, ct);
        return courier.Id;
    }
}
