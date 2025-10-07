using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Application.DTOs;
using MotorcycleManagementApi.Domain.Repositories;

namespace MotorcycleManagementApi.Application.UseCases;

public class QueryMotorcycles
{
    private readonly IMotorcycleRepository _repo;

    public QueryMotorcycles(IMotorcycleRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<MotorcycleResponse>> HandleAsync(string? plate, CancellationToken ct = default)
    {
        var list = await _repo.QueryAsync(plate?.Trim().ToUpperInvariant(), ct);
        return list.Select(m => new MotorcycleResponse(m.Id, m.Year, m.Model, m.Plate));
    }
}
