using Elastic.Clients.Elasticsearch;
using Google.Protobuf.WellKnownTypes;
using SearchService.Entities;
using SearchService.GrpcModels;

namespace SearchService.GrpcEndPoints
{
    public class CreateUserProfileGrpcEndPoint : UserProfileSearchService.UserProfileSearchServiceBase
    {
        private readonly ElasticsearchClient _client;

        public CreateUserProfileGrpcEndPoint(ElasticsearchClient client)
        {
            _client = client;
        }

        public override async Task<Empty> CreateUserProfile(CreateUserSearchProfileModel request, Grpc.Core.ServerCallContext context)
        {
            var userProfile = new UserProfileEntityModel
            {
                FullName = request.FullName,
                Email = request.Email,
                Bio = request.Bio,
                Skills = request.Skills.ToArray(),
                UserId = request.UserId
            };

            await _client.IndexAsync(userProfile, descriptor => descriptor.Index(UserProfileEntityModel.IndexName));
            return new Empty();
        }
    }
}
