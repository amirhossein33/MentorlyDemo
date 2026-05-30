using ProfileService.OutBoxService.Interfaces;
using ProfileService.SearchService.ApiModel;
using ProfileService.SearchService.Interface;

namespace ProfileService.OutBoxService.Service
{
    public class AddProfileSearchInfoHandler(ISearchService searchService) : IOutBoxHandler<AddUserProfileModel>
    {
        public async Task HandleAsync(AddUserProfileModel model, CancellationToken cancellation = default)
        {
            await searchService.AddUserProfileModelAsync(model); 
        }
    }
}
