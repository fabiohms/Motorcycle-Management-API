using MotorcycleManagementApi.Domain.Events;

namespace MotorcycleManagementApi.Domain.Services;

public interface IMessageBus
{
    Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IDomainEvent;
}
