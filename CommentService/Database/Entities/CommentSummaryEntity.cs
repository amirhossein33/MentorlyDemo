namespace CommentService.Database.Entities;

public class CommentSummaryEntity
{
    public string Id { get; private set; }

    public string Text { get; private set; }

    public Guid UserId { get; private set; }

    public double AverageScore { get; private set; }

    public DateTimeOffset ModifiedDate { get; private set; }

    private CommentSummaryEntity()
    {

    }

    public static CommentSummaryEntity CreateDefault(Guid userId)
    {
        return new CommentSummaryEntity()
        {
            Id = Ulid.NewUlid(DateTimeOffset.Now).ToString(),
            Text = string.Empty,
            UserId = userId,
            AverageScore = 0d,
            ModifiedDate = DateTimeOffset.Now.ToUniversalTime()
        };
    }

    public void Update(string textSummary, double averageScore)
    {
        this.Text = textSummary;
        this.AverageScore = averageScore;
        this.ModifiedDate = DateTimeOffset.Now.ToUniversalTime();
    }
}
