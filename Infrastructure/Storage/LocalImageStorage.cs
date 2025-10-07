using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Services;

namespace MotorcycleManagementApi.Infrastructure.Storage;

public class LocalImageStorage : IImageStorage
{
    private readonly string _root;

    public LocalImageStorage()
    {
        _root = "uploads/cnh";
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveCnhImageAsync(string fileName, Stream content, CancellationToken ct = default)
    {
        var extension = Path.GetExtension(fileName);
        var newFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(_root, newFileName);
        
        using var fs = File.Create(filePath);
        await content.CopyToAsync(fs, ct);
        return filePath;
    }
}
