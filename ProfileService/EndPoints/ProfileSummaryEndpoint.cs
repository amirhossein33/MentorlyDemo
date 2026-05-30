using Carter;
using MongoDB.Driver;
using Polly;
using Polly.Hedging;
using System.Threading.RateLimiting;
using UserProfile.EntityModel;

namespace ProfileService.EndPoints
{
    public class ProfileSummaryEndpoint : ICarterModule
    {
        private static ResiliencePipeline<ProfileSummaryResult> _resiliencePipeline = new ResiliencePipelineBuilder<ProfileSummaryResult>()
            .AddHedging(new HedgingStrategyOptions<ProfileSummaryResult>
            {
                MaxHedgedAttempts = 3,
                Delay = TimeSpan.FromSeconds(4),
                Name = "Exponential",

            })
            .Build();
        private static ResiliencePipeline<ProfileSummaryResult> _bulkAhedPipeline = new ResiliencePipelineBuilder<ProfileSummaryResult>()
            .AddConcurrencyLimiter(new ConcurrencyLimiterOptions
            {
                PermitLimit = 3,
                QueueLimit = 5,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            })
            .Build();

        private static ResiliencePipeline<ProfileSummaryResult> _circiutPipeline = new ResiliencePipelineBuilder<ProfileSummaryResult>()
            .AddCircuitBreaker(new Polly.CircuitBreaker.CircuitBreakerStrategyOptions<ProfileSummaryResult>()
            {
                BreakDuration = TimeSpan.FromSeconds(10),
                FailureRatio = 0.20,
                SamplingDuration = TimeSpan.FromSeconds(10),
                OnHalfOpened = arg =>
                {
                    Console.WriteLine("Circuit is half-open. Testing the service...");
                    return ValueTask.CompletedTask;  
                }

            })
            .Build();

        public class ProfileSummaryResult
        {
            public string? ProfileId { get; set; }
            public string? FullName { get; set; }
            public string? Bio { get; set; }
            public string? UserId { get; set; }
            public string[] Skills { get; set; }
        }

        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/ProfileSummary/{userId}", async (IMongoDatabase db, string userId, ILogger<ProfileSummaryEndpoint> logger) =>
            {
                    var collection = db.GetCollection<ProfileEntity>(ProfileEntity.CollectionName);

                    var filter = Builders<ProfileEntity>.Filter.Eq(p => p.UserId, userId);

                    var result = await _circiutPipeline.ExecuteAsync(async _ =>
                    {
                        logger.LogWarning($"Processing circuit breaker request for userId: {userId} at {DateTime.UtcNow}");
                        var random = Random.Shared.Next(1, 10);
                        if (random >=6 )
                        {
                            Console.WriteLine("Ha Ha Ha Ha");
                        }
                        logger.LogInformation($"Simulating latency of {random} seconds for userId: {userId}", random, userId);
                        var profile = await collection.Find(filter)
                         .Project(p => new ProfileSummaryResult()
                         {
                             FullName = p.FullName,
                             Bio = p.Bio,
                             ProfileId = p.Id.ToString(),
                             UserId = p.UserId,
                             Skills = p.Skills.Select(s => s.Name).ToArray()
                         }).FirstOrDefaultAsync();

                        return profile;

                    });
                    return result != null ? Results.Ok(result) : Results.NotFound();
              
            });
    }
    }
}
