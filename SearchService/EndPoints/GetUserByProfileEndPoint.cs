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
            app . MapPost ( "/GetProfileBySkills" , async ( GetProfileBySkillReq req , ElasticsearchClient client ) =>
            {
                var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
                {
                    s.Indices(UserProfileEntityModel.IndexName)
            .Query(q =>
                q.Bool(b =>
                    b.Should(
                        req.skills.Select(skill =>
                            (Action<QueryDescriptor<UserProfileEntityModel>>)(qs =>
                                qs.Match(m => m
                                    .Field(f => f.Skills)
                                    .Query(skill))
                            )
                        ).ToArray()
                    ).MinimumShouldMatch(1)
                )
            );

                    s.Source(src =>
            src.Filter(f => f.Includes(
                c => c.FullName, c => c.Skills, c => c.UserId)));
                });

                if ( searchResponse . IsSuccess ( )&&searchResponse . Documents . Any ( ) )
                    return Results . Ok ( searchResponse . Documents . Select ( c => new GetUserByFullNameResponse
                    {
                        FullName=c . FullName ,
                        Skills=c . Skills ,
                        UserId=c . UserId
                    } ) );

                return Results . NotFound ( new { Message = "No users found" } );
            } );


            app . MapPost ( "/GetProfileByFullNameOrSkills" ,
       async ( GetUserBySkillOrFullNamesRequest model , ElasticsearchClient client ) =>
       {
           var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
        {
            s.Indices(UserProfileEntityModel.IndexName)
                .Query(q =>
                    q.Bool(b =>
                        b.Should(
                            // FullName match
                            bs => bs.Match(t => t
                                .Field(m => m.FullName)
                                .Query(model.FullName ?? "")),

                            // Skills - هر skill جداگانه match می‌شه
                            bs => bs.Bool(innerB => innerB.Should(
                                model.Skills?.Select(skill =>
                                    (Action<QueryDescriptor<UserProfileEntityModel>>)(qs =>
                                        qs.Match(m => m
                                            .Field(f => f.Skills)
                                            .Query(skill))
                                    )
                                ).ToArray() ?? []
                            ).MinimumShouldMatch(1))
                        )
                    )
                );

            s.Source(src =>
                src.Filter(f => f.Includes(
                    c => c.FullName, c => c.Skills, c => c.UserId)));
        });

           if ( searchResponse . IsSuccess ( )&&searchResponse . Documents . Any ( ) )
           {
               return Results . Ok ( searchResponse . Documents . Select ( c => new GetUserByFullNameResponse
               {
                   FullName=c . FullName ,
                   Skills=c . Skills ,
                   UserId=c . UserId
               } ) . ToList ( ) );
           }

           return Results . NotFound ( );
       } );
            app .MapGet("/GetUserByBio", async (string bio, ElasticsearchClient client) =>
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
            app . MapGet ( "/DebugSkills" , async ( ElasticsearchClient client ) =>
            {
                var searchResponse = await client.SearchAsync<UserProfileEntityModel>(s =>
        s.Indices(UserProfileEntityModel.IndexName)
         .Query(q => q.MatchAll())
         .Size(100)
    );

                // برگردون همه داده‌ها تا ببینی دقیقاً چی ذخیره شده
                return Results . Ok ( searchResponse . Documents );
            } );
        }
    }

    internal class GetProfileBySkillReq
    {
        public string[] skills { get; set; } = null!;
    }
}
