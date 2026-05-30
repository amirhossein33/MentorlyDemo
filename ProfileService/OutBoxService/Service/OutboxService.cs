using MongoDB.Driver;
using ProfileService.EntityModel;
using ProfileService.OutBoxService.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace ProfileService.OutBoxService.Service;

public class OutboxService(IMongoDatabase db) : IOutboxService
{
    public async Task AddRequestAsync<TRequest>([NotNull] TRequest request, CancellationToken cancellationToken = default)
    {
        var outbox = new OutboxEntity()
        {
            State = OutboxEntity.OutboxStates.Initialized,
            Task = JsonSerializer.Serialize(request),
            TaskType = request!.GetType().FullName!
        };
        var collection = db.GetCollection<OutboxEntity>(OutboxEntity.CollectionName);

        await collection.InsertOneAsync(outbox, cancellationToken: cancellationToken);
    }

    public async Task<List<OutboxEntity>> GetUnFinishedRequestsAsync(int batchSize = 10, CancellationToken cancellationToken = default)
    {
        var filters = Builders<OutboxEntity>.Filter
            .In(c => c.State, [OutboxEntity.OutboxStates.Initialized, OutboxEntity.OutboxStates.Error ]);

        var collection = db.GetCollection<OutboxEntity>(OutboxEntity.CollectionName);

        List<OutboxEntity> result = [];

        for (int i = 0; i < batchSize; i++)
        {
            var outbox = await collection.FindOneAndUpdateAsync(
                filter: filters,
                update: Builders<OutboxEntity>.Update.Set(x => x.State, OutboxEntity.OutboxStates.Processing),
                options: new FindOneAndUpdateOptions<OutboxEntity>
                {
                    ReturnDocument = ReturnDocument.After,
                    IsUpsert = false,
                },
                cancellationToken: cancellationToken);

            if (outbox is not null)
                result.Add(outbox);
        }

        return result;
    }

    public async Task UpdateRangeAsync(List<OutboxEntity> messages, CancellationToken cancellationToken)
    {
        var collection = db.GetCollection<OutboxEntity>(OutboxEntity.CollectionName);

        var bulkOps = messages.Select(message =>
            new ReplaceOneModel<OutboxEntity>(
                filter: Builders<OutboxEntity>.Filter.Eq(x => x.Id, message.Id),
                replacement: message
            )
            {
                IsUpsert = false
            }
        ).ToList();

        if (bulkOps.Count > 0)
        {
            await collection.BulkWriteAsync(bulkOps, cancellationToken: cancellationToken);
        }
    }
}
