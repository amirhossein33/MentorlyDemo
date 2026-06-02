using Carter;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.AI;
using SearchService.Entities;

namespace SearchService.EndPoints;

public class GetUserByBio
{
    public class GetUserByBioRequest
    {
        public string Bio { get; set; } = null!;
    }

    class GetUserByBioResponse
    {
        public string FullName { get; set; } = null!;
        public string[] Skills { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }

        public class GetUserByBioEndpoint : ICarterModule
        {
            public void AddRoutes(IEndpointRouteBuilder app)
            {
                app.MapPost("/GetUserByBioDescription", async (GetUserByBioRequest model, ElasticsearchClient client
                    , IEmbeddingGenerator<string, Embedding<float>> embeddingService) =>
                {
                    var embeddedVector = await embeddingService.GenerateAsync(model.Bio);

                    var searchResponse = await client
                        .SearchAsync<UserProfileEntityModel>(s =>
                        {
                            s.Indices(UserProfileEntityModel.IndexName)
                                .Knn(k =>
                                    k.Field(user => user.Embeddings)
                                        .Similarity(0.6f)
                                        .QueryVector(embeddedVector.Vector.ToArray()));

                            s.Source(user => user
                                .Filter(f =>
                                    f.Includes(i => i.FullName, i => i.Skills, i => i.UserId)));
                        });


                    if (searchResponse.IsSuccess())
                    {
                        return Results.Ok(searchResponse.Documents.Select(c => new GetUserByBioResponse
                        {
                            FullName = c.FullName,
                            Skills = c.Skills,
                            UserId = c.UserId
                        }).ToList());
                    }

                    return Results.NotFound();
                });
            }
        }
    }