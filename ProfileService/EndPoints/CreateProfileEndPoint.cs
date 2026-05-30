using Carter;
using MongoDB.Driver;
using Polly;
using Polly.Retry;
using ProfileService.GrpcModels;
using ProfileService.OutBoxService.Interfaces;
using ProfileService.SearchService.ApiModel;
using ProfileService.SearchService.Interface;
using Refit;
using UserProfile.EntityModel;

namespace ProfileService.EndPoints
{
    public class CreateProfileEndPoint : ICarterModule
    {
        private static ResiliencePipeline _resiliencePipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(4),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<ApiException>(ex => ex.StatusCode >= System.Net.HttpStatusCode.InternalServerError),
                OnRetry = args =>// Retry only on 5xx errors
                {
                    Console.WriteLine($"kdpoewkopdckipedjcipwoerdjvhiolfuhhup;rijfgiorh{args.AttemptNumber} {args.RetryDelay.TotalMilliseconds}");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        public void AddRoutes(IEndpointRouteBuilder app)
        {
            _ = app.MapPost("/profile",
            async (CreateProfileRequest apiModel, IMongoDatabase db, ISearchService searchService , IOutboxService outboxService) =>
            {
                var collection = db.GetCollection<ProfileEntity>(ProfileEntity.CollectionName);

                var existsUserProfile = Builders<ProfileEntity>.Filter.Eq(c => c.UserId, apiModel.UserId);

                if (await collection.Find(existsUserProfile).AnyAsync())
                    return Results.Problem("Profile already exists", statusCode: StatusCodes.Status409Conflict);

                var entity = apiModel.ToEntity(apiModel.UserId);

                await collection.InsertOneAsync(entity);

              
                        //await searchService.AddUserProfileModel(new ProfileService.SearchService.ApiModel.AddUserProfileModel(
                        //    entity.FullName,
                        //    entity.Email,
                        //    entity.Bio,
                        //    entity.Skills.Select(s => s.Name).ToArray(),
                        //    entity.UserId
                        //));
              
                await outboxService.AddRequestAsync(new AddUserProfileModel(
                    entity.FullName,
                    entity.Email,
                    entity.Bio,
                    entity.Skills.Select(s => s.Name).ToArray(),
                    entity.UserId
                ));
                return Results.Created($"/Profiles/{entity.Id}", entity);
            });
        }

        public class CreateProfileRequest
        {
            public string UserId { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Bio { get; set; }
            public string Timezone { get; set; }

            public List<SkillModel> Skills { get; set; } = [];
            public List<ExperienceModel> Experiences { get; set; } = [];
            public List<SocialLink> SocialLinks { get; set; } = [];

            public class SkillModel
            {
                public string Name { get; set; }
                public int ProficiencyLevel { get; set; }
            }

            public class ExperienceModel
            {
                public string Title { get; set; }
                public string Company { get; set; }
                public string Description { get; set; }
                public DateTime From { get; set; }
                public DateTime? To { get; set; }
            }

            public class SocialLink
            {
                public string Platform { get; set; }
                public string Url { get; set; }
            }

            public ProfileEntity ToEntity(string userId)
            {
                return new ProfileEntity()
                {
                    UserId = userId,
                    Bio = this.Bio,
                    Email = this.Email,
                    Experiences = this.Experiences.Select(e => new ProfileEntity.Experience
                    {
                        Id = Guid.NewGuid(),
                        Title = e.Title,
                        Company = e.Company,
                        Description = e.Description,
                        From = e.From,
                        To = e.To
                    }).ToList(),

                    FullName = this.FullName,
                    Skills = this.Skills.Select(s => new ProfileEntity.Skill
                    {
                        Id = Guid.NewGuid(),
                        Name = s.Name,
                        ProficiencyLevel = s.ProficiencyLevel
                    }).ToList(),
                    SocialLinks = this.SocialLinks.Select(s => new ProfileEntity.SocialLink
                    {
                        Id = Guid.NewGuid(),
                        Platform = s.Platform,
                        Url = s.Url
                    }).ToList(),

                    Timezone = this.Timezone
                };
            }
        }

    }
}
