using System.Threading;
using System.Threading.Tasks;
using MotorcycleManagementApi.Domain.Events;

namespace MotorcycleManagementApi.Infrastructure.Consumers;

public interface IMotorcycleRegisteredProjection
{
    Task StoreAsync(MotorcycleRegistered evt, CancellationToken ct = default);
}