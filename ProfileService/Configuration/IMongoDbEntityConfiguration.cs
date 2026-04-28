using MongoDB.Driver;

namespace ProfileService.Configuration
{
    public interface IMongoDbEntityConfiguration
    {
        Task ConfigureAsync(IMongoDatabase database);
    }
}
