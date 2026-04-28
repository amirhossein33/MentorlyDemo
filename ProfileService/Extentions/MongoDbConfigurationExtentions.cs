using MongoDB.Driver;
using ProfileService.Configuration;

namespace UserProfile.Extentions
{
    public static class MongoDbConfigurationExtentions
    {
        public static WebApplicationBuilder ConfigureMongoDb(this WebApplicationBuilder builder)
        {
            var mongoClient = new MongoClient(builder.Configuration.GetConnectionString("ProfileDb"));
            var mongoDatabase = mongoClient.GetDatabase("MicroService_ProfileService");
            builder.Services.AddSingleton<IMongoDatabase>(mongoDatabase);
            return builder;
        }
        public static WebApplicationBuilder ConfigureMongoDbEntities(this WebApplicationBuilder builder)
        {
            var configurationTypeServices =
                AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(x => x.GetTypes())
                .Where(t => typeof(IMongoDbEntityConfiguration).IsAssignableFrom(t)
                && t is { IsInterface: false, IsAbstract: false })
                .Select(l => new ServiceDescriptor(typeof(IMongoDbEntityConfiguration), l, ServiceLifetime.Singleton));
            foreach (var configurationTypeService in configurationTypeServices)
            {
                builder.Services.Add(configurationTypeService);
            }
            return builder;

        }
        public static async Task UseMongoDbEntitiesAsync(this WebApplication app)
        {
            var mongoDb = app.Services.GetRequiredService<IMongoDatabase>();
            var configurations = app.Services.GetServices<IMongoDbEntityConfiguration>();

            foreach (var configuration in configurations)
            {
                await configuration.ConfigureAsync(mongoDb);
            }
        }
    }
}
