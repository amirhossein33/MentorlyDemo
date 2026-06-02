using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Mapping;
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
        public float[] Embeddings { get; set; } = [];
    }
    public class UserProfileEntityConfiguration : IElasticSearchConfigurationBuilder
    {
        public async Task ConfigureAsync(ElasticsearchClient client)
        {
            // اول index قدیمی رو حذف کن
            var exists = await client.Indices.ExistsAsync(UserProfileEntityModel.IndexName);
            if (exists.Exists)
                await client.Indices.DeleteAsync(UserProfileEntityModel.IndexName);

            await client.Indices.CreateAsync(UserProfileEntityModel.IndexName, c =>
                c.Mappings<UserProfileEntityModel>(m =>
                    m.Properties(ps => ps
                        .Text(p => p.FullName)
                        .Text(p => p.Bio)
                        .Keyword(p => p.Email)
                        .Keyword(p => p.Skills)
                        .Keyword(p => p.UserId)
                        .DenseVector(p => p.Embeddings, dv => dv
                            .Dims(1024)          // ← mxbai-embed-large
                            .Similarity(DenseVectorSimilarity.Cosine)  // ← مهم
                            .Index(true)         // ← برای KNN اجباریه
                        )
                    )));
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
