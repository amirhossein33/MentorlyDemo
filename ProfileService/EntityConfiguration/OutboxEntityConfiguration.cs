using MongoDB.Driver;
using ProfileService.Configuration;
using ProfileService.EntityModel;

namespace ProfileService.EntityConfiguration
{
    public class OutboxEntityConfiguration : IMongoDbEntityConfiguration
    {
        public async Task ConfigureAsync(IMongoDatabase database)
        {
            var indexModel = new CreateIndexModel<OutboxEntity>(
                Builders<OutboxEntity>.IndexKeys.Text(m => m.State));

            var collection = database.GetCollection<OutboxEntity>(OutboxEntity.CollectionName);

            await collection.Indexes.CreateOneAsync(indexModel);


        }
    }
}
