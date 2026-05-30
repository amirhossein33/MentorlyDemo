using ProfileService . SearchService . ApiModel;
using Refit;

namespace ProfileService . SearchService . Interface
{
    public interface ISearchService
    {
        [Post ("/CreateUserProfile" )]
        Task AddUserProfileModelAsync(AddUserProfileModel addUserProfileModel);
    }
}
