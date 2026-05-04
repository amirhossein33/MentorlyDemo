using Carter;
using Elastic.Clients.Elasticsearch;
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

            app.MapPost("/CreateUserProfile", async (CreateUserProfileIRequest request, ElasticsearchClient client) =>
            {
                var userProfile = new UserProfileEntityModel()
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Bio = request.Bio,
                    Skills = request.Skills,
                    UserId = request.UserId,
                };
                await client.IndexAsync(userProfile, descriptor => descriptor.Index(UserProfileEntityModel.IndexName));
                return Results.Created();
            });

        }
    }
}
