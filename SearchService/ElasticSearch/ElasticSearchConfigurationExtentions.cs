using Elastic . Clients . Elasticsearch;
using SearchService . ElasticSearch . Interfaces;

namespace SearchService . ElasticSearch
{
    public static class ElasticSearchConfigurationExtentions
    {
        public static WebApplicationBuilder AddElasticSearchConfiguration(this WebApplicationBuilder builder)
        {
            var configurationSection = builder.Configuration.GetSection("ElasticSearch");
            var endpoint = configurationSection["Uri"];
            ArgumentNullException.ThrowIfNull(configurationSection);
            ArgumentNullException.ThrowIfNull (endpoint);
            var setting = new ElasticsearchClientSettings(new Uri(endpoint))
                .PingTimeout(TimeSpan.FromSeconds(10));
            var elasticSearchClient =  new ElasticsearchClient(setting);
            builder .Services.AddSingleton(elasticSearchClient);
            return builder;
        }
        public static WebApplicationBuilder AddElasticSearchConfigurations ( this WebApplicationBuilder builder )
        {
            var configurationTypeServices=
            AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => typeof(IElasticSearchConfigurationBuilder).IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false })
                .Select(c=>new ServiceDescriptor(typeof(IElasticSearchConfigurationBuilder),c,ServiceLifetime.Singleton));


            foreach ( var configurationTypeService in configurationTypeServices )
            {
                builder . Services . Add ( configurationTypeService );
            }

            return builder;
        }

        public static async Task UseElasticSearchAsync ( this WebApplication app )
        {
            var elasticsearch = app.Services.GetRequiredService<ElasticsearchClient>();
            var configurations = app.Services.GetServices<IElasticSearchConfigurationBuilder>();

            foreach ( var configuration in configurations )
            {
                await configuration . ConfigureAsync ( elasticsearch );
            }
        }
    }
}
