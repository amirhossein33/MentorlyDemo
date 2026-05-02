using Elastic . Clients . Elasticsearch;
using SearchService . ElasticSearch . Interfaces;

namespace SearchService . Entities
{
    public class UserProfileEntityModel
    {
        public const string IndexName = "userProfile";
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public string[ ] Skills { get; set; } = null!;
    }
    public class UserProfileEntityConfiguration : IElasticSearchConfigurationBuilder
    {
        public async Task ConfigureAsync ( ElasticsearchClient client )
        {
            await client . Indices . CreateAsync ( UserProfileEntityModel . IndexName , c =>
            c.Mappings<UserProfileEntityModel> ( m => m.Properties(ps =>
            ps.Text( p => p.FullName)). Properties ( ps =>
            ps . Text ( p => p . Bio )).
            Properties ( ps =>
            ps . Keyword ( p => p . Email ))
            . Properties ( ps =>
            ps . Keyword ( p => p . Skills ) ) ) );

            throw new NotImplementedException ( );
        }
    }
}
