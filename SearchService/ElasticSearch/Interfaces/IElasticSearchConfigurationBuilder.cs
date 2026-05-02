using Elastic . Clients . Elasticsearch;

namespace SearchService . ElasticSearch . Interfaces
{
    public interface IElasticSearchConfigurationBuilder
    {
        Task  ConfigureAsync(ElasticsearchClient client);
    }
}
