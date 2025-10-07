using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Repositories;
using MotorcycleManagementApi.Domain.Services;

namespace MotorcycleManagementApi.Application.UseCases;

public class UpdateCourierCnhImage
{
    private readonly ICourierRepository _repo;
    private readonly IImageStorage _storage;

    public UpdateCourierCnhImage(ICourierRepository repo, IImageStorage storage)
    {
        _repo = repo;
        _storage = storage;
    }

    public async Task HandleAsync(string courierId, string fileName, Stream content, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (ext != ".png" && ext != ".bmp")
            throw new InvalidOperationException("Only PNG or BMP are allowed.");

        var courier = await _repo.GetByIdAsync(courierId, ct) ?? throw new InvalidOperationException("Courier not found.");
        var path = await _storage.SaveCnhImageAsync(fileName, content, ct);
        courier.UpdateCnhImage(path);
        await _repo.UpdateAsync(courier, ct);
    }
}
