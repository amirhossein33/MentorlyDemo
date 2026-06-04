namespace CommentService.Database.Entities;



public class CommentEntity
{
    public string Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid CommenterId { get; private set; }
    public double Score { get; private set; }
    public string Text { get; private set; }
    public DateTimeOffset CommentDate { get; private set; }

    private CommentEntity()
    {

    }

    public static CommentEntity Create(Guid userId, Guid commenterId, double score, string text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);

        return new CommentEntity()
        {
            Id = Ulid.NewUlid(DateTime.Now).ToString(),
            CommentDate = DateTimeOffset.Now.ToUniversalTime(),
            CommenterId = commenterId,
            Score = score,
            Text = text,
            UserId = userId
        };
    }
}
