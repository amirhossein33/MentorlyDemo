using Carter;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.AI;
using SearchService.Entities;

namespace SearchService.EndPoints
{
    public class CreateUserProfileEndPoint : ICarterModule
    {
        public class CreateUserProfileIRequest
        {
            public string FullName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Bio { get; set; } = null!;
            public string[] Skills { get; set; } = null!;
            public string UserId { get; set; } = null!;
        }
        public void AddRoutes(IEndpointRouteBuilder app)
        {

            app.MapPost("/CreateUserProfile", async (CreateUserProfileIRequest request,
                ElasticsearchClient client ,  IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator) =>
            {
                var embedding = await embeddingGenerator.GenerateAsync(request.Bio);
                var userProfile = new UserProfileEntityModel()
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Bio = request.Bio,
                    Skills = request.Skills,
                    UserId = request.UserId,
                    Embeddings = embedding.Vector.ToArray()
                };
               var res =  await client.IndexAsync(userProfile, descriptor => descriptor.Index(UserProfileEntityModel.IndexName));
                if (!res.IsValidResponse)
                {
                    // ببین خطا چیه
                    Console.WriteLine(res.DebugInformation);
                    Console.WriteLine(res.ElasticsearchServerError?.Error?.Reason);
                }
                return Results.Created();
            });

        }
    }
}
