using System.Text.Json;
using StackExchange.Redis;
using MotorcycleManagementApi.Domain.Events;
using MotorcycleManagementApi.Infrastructure.Redis;

namespace MotorcycleManagementApi.Infrastructure.Consumers.Projections;

public class RedisMotorcycleRegisteredProjection : IMotorcycleRegisteredProjection
{
    private readonly IDatabase _db;
    private readonly RedisOptions _options;

    public RedisMotorcycleRegisteredProjection(IConnectionMultiplexer mux, RedisOptions options)
    {
        _db = mux.GetDatabase();
        _options = options;
    }

    public async Task StoreAsync(MotorcycleRegistered evt, CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(evt, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await _db.ListRightPushAsync(_options.NotificationsListKey, payload);
    }
}
