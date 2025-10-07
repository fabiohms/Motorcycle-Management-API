using System;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Application.UseCases;

public class CalculateRentalTotal
{
    private readonly IRentalRepository _repo;

    public CalculateRentalTotal(IRentalRepository repo)
    {
        _repo = repo;
    }

    public async Task<decimal> HandleAsync(string rentalId, DateTime returnDate, CancellationToken ct = default)
    {
        var rental = await _repo.GetByIdAsync(rentalId, ct) ?? throw new InvalidOperationException("Rental not found.");
        return rental.CalculateTotal(returnDate);
    }
}
