using Carter;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Microsoft.AspNetCore.Mvc;
using SearchService.Entities;

namespace SearchService.EndPoints
{
    public class GetUserByProfileEndPoint : ICarterModule
    {
        public class GetUserByProfileResponse
        {
            public string FullName = null!;
            public string[] Skills { get; set; } = null!;
            public string UserId { get; set; } = null!;
        }
        class GetUserBySkillOrFullNamesRequest
        {
            public string FullName { get; set; } = null!;
            public string[] Skills { get; set; } = null!;
        }
        class GetUserByFullNameResponse
        {
            public string FullName { get; set; } = null!;
            public string[] Skills { get; set; }
            public string UserId { get; set; }
        }

        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/GetUserByProfile", async (string fullName, ElasticsearchClient client) =>
            {
                var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
                {
                    s.Indices(UserProfileEntityModel.IndexName)
                        .Query(q => q.Match(m => m.Field(f => f.FullName).Query(fullName)));
                    s.Source(src =>
                   src.Filter(f => f.Includes(
                       c => c.FullName, c => c.Skills)));
                });

                if (searchResponse.IsSuccess())
                {
                    return Results.Ok(searchResponse.Documents.Select(d => new GetUserByProfileResponse()
                    {
                        Skills = d.Skills,
                        FullName = d.FullName,
                        UserId = d.UserId
                    }).ToList());
                }
                return Results.NotFound();
            });
            app.MapGet("/GetProfileBySkills", async ([FromQuery] string[] skills, ElasticsearchClient client) =>
            {
                var req = new GetProfileBySkillReq { Skills = skills };
                var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
                {
                    s.Indices(UserProfileEntityModel.IndexName)
                        .Query(q =>
                            q.Terms(t =>
                                t.Field(f => f.Skills)
                                    .Terms(new TermsQueryField(req.Skills.Select(FieldValue.String).ToList())))
                        );

                    s.Source(src =>
                        src.Filter(f => f.Includes(
                            c => c.FullName, c => c.Skills, c => c.UserId)));
                });


                if (searchResponse.IsSuccess())
                {
                    return Results.Ok(searchResponse.Documents.Select(c => new GetUserByFullNameResponse
                    {
                        FullName = c.FullName,
                        Skills = c.Skills,
                        UserId = c.UserId
                    }).ToList());
                }

                return Results.NotFound();
            });


            app.MapPost("/GetProfileByFullNameOrSkills",
                async (GetUserBySkillOrFullNamesRequest model, ElasticsearchClient client) =>
                {
                    var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
                    {
                        s.Indices(UserProfileEntityModel.IndexName)
                            .Query(q =>
                                q.Bool(b =>
                                    b.Should(bs =>
                                            bs.Match(t => t.Field(m => m.FullName).Query(model.FullName)),
                                        bs => bs.Terms(t =>
                                            t.Field(f => f.Skills)
                                                .Terms(new TermsQueryField(model.Skills.Select(FieldValue.String).ToList())))
                            )));

                        s.Source(src =>
                            src.Filter(f => f.Includes(
                                c => c.FullName, c => c.Skills, c => c.UserId)));
                    });


                    if (searchResponse.IsSuccess())
                    {
                        return Results.Ok(searchResponse.Documents.Select(c => new GetUserByFullNameResponse
                        {
                            FullName = c.FullName,
                            Skills = c.Skills,
                            UserId = c.UserId
                        }).ToList());
                    }

                    return Results.NotFound();
                });

            app.MapGet("/GetUserByBio", async (string bio, ElasticsearchClient client) =>
            {
                var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
                {
                    s.Indices(UserProfileEntityModel.IndexName)
                        .Query(q =>
                            q.Match(m => m.Field(f => f.Bio)
                                .Query(bio)));

                    s.Source(src =>
                        src.Filter(f => f.Includes(
                            c => c.FullName, c => c.Skills, c => c.UserId)));
                });


                if (searchResponse.IsSuccess())
                {
                    return Results.Ok(searchResponse.Documents.Select(c => new GetUserByFullNameResponse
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

    internal class GetProfileBySkillReq
    {
        public string[] Skills { get; set; } = null!;
    }
}
