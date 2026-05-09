namespace ProfileService . SearchService . ApiModel
{
    public record AddUserProfileModel(
        string FullName,
        string Email,
        string Bio,
        string[] Skills,
        string UserId
    );

}
