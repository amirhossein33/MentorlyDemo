using MongoDB.Driver;
using ProfileService.Configuration;
using UserProfile.EntityModel;

namespace ProfileService.EntityConfiguration
{
    public class ProfileEntityConfiguration : IMongoDbEntityConfiguration
    {
        public async Task ConfigureAsync(IMongoDatabase database)
        {
            var indexModel = new CreateIndexModel<ProfileEntity>(
                Builders<ProfileEntity>.IndexKeys.Text(p => p.UserId));
            var collection = database.GetCollection<ProfileEntity>(ProfileEntity.CollectionName);
            await collection.Indexes.CreateOneAsync(indexModel);
        }

    }
}
