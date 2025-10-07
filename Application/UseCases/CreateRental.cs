using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Application.UseCases;

public class CreateRental
{
    private readonly IRentalRepository _rentalRepo;
    private readonly ICourierRepository _courierRepo;

    public CreateRental(IRentalRepository rentalRepo, ICourierRepository courierRepo)
    {
        _rentalRepo = rentalRepo;
        _courierRepo = courierRepo;
    }

    public async Task<string> HandleAsync(string motorcycleId, string courierId, RentalPlan plan, DateTime createdAt, CancellationToken ct = default)
    {
        var courier = await _courierRepo.GetByIdAsync(courierId, ct) ?? throw new InvalidOperationException("Courier not found.");
        if (courier.CnhType != CnhType.A && courier.CnhType != CnhType.AandB)
            throw new InvalidOperationException("Courier must be enabled for category A.");

        if (await _rentalRepo.MotorcycleIsRentedAsync(motorcycleId, createdAt.Date, ct))
            throw new InvalidOperationException("Motorcycle is already rented for this period.");

        var rental = new Rental(string.Empty, motorcycleId, courierId, plan, createdAt.Date);
        await _rentalRepo.AddAsync(rental, ct);
        return rental.Id;
    }
}
