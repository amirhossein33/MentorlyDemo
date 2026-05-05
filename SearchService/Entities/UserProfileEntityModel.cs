using Elastic.Clients.Elasticsearch;
using SearchService.ElasticSearch.Interfaces;

namespace SearchService . Entities
{
    public class UserProfileEntityModel
    {
        public const string IndexName = "userprofile";
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public string [ ] Skills { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }
    public class UserProfileEntityConfiguration : IElasticSearchConfigurationBuilder
    {
        public async Task ConfigureAsync ( ElasticsearchClient client )
        {
            await client . Indices . CreateAsync ( UserProfileEntityModel . IndexName , c =>
            c . Mappings<UserProfileEntityModel> ( m => m . Properties ( ps =>
            ps . Text ( p => p . FullName ) ) . Properties ( ps =>
            ps . Text ( p => p . Bio ) ) .
            Properties ( ps =>
            ps . Keyword ( p => p . Email ) )
            . Properties ( ps =>
            ps . Keyword ( p => p . Skills ) ) .
            Properties ( ps =>
            ps . Keyword ( p => p . UserId ) ) ) );

        }
        //public async Task ConfigureAsync ( ElasticsearchClient client )
        //{
        //    // حذف index قدیمی
        //    var exists = await client.Indices.ExistsAsync(UserProfileEntityModel.IndexName);
        //    if ( exists . Exists )
        //        await client . Indices . DeleteAsync ( UserProfileEntityModel . IndexName );

        //    // ساخت با mapping صحیح - همه properties در یک زنجیره
        //    await client . Indices . CreateAsync ( UserProfileEntityModel . IndexName , c =>
        //        c . Mappings<UserProfileEntityModel> ( m =>
        //            m . Properties ( ps => ps
        //                . Text ( p => p . FullName )
        //                . Text ( p => p . Bio )
        //                . Keyword ( p => p . Email )
        //                . Keyword ( p => p . Skills )   // ✅ داخل یک chain
        //                . Keyword ( p => p . UserId )
        //            )
        //        )
        //    );
        //}
    }
}
