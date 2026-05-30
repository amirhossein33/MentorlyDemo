using ProfileService.EntityModel;

namespace ProfileService.OutBoxService.Interfaces;


public interface IOutboxService
{
    Task AddRequestAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default);
    Task<List<OutboxEntity>> GetUnFinishedRequestsAsync(int batchSize = 10, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(List<OutboxEntity> messages, CancellationToken cancellationToken);
}
