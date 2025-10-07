namespace MotorcycleManagementApi.Domain.Services;

public interface IImageStorage
{
    Task<string> SaveCnhImageAsync(string fileName, Stream content, CancellationToken ct = default);
}
