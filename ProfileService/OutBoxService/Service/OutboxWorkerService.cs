using MongoDB.Driver;
using ProfileService.EntityModel;
using ProfileService.OutBoxService.Interfaces;
using System.Text.Json;

namespace ProfileService.OutBoxService.Service;

public class OutboxWorkerService(
    IOutboxService outboxService,
    IServiceScopeFactory serviceScopeFactory,
    ILogger<OutboxWorkerService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Yield();

            var outboxes = await outboxService.GetUnFinishedRequestsAsync(cancellationToken: stoppingToken);

            foreach (var outbox in outboxes)
            {
                var request = JsonSerializer.Deserialize(outbox.Task, Type.GetType(outbox.TaskType)!);

                logger.LogInformation("Executing outbox request for {requestType}", outbox.TaskType);

                var handlerType = typeof(IOutBoxHandler<>).MakeGenericType(request!.GetType());

                using var scope = serviceScopeFactory.CreateScope();

                var handlers = scope.ServiceProvider.GetServices(handlerType);

                if (!handlers.Any())
                {
                    outbox.State = OutboxEntity.OutboxStates.Ignore;
                    continue;
                }

                var method = handlerType.GetMethod(nameof(IOutBoxHandler<object>.HandleAsync));

                try
                {
                    foreach (var handler in handlers)
                    {
                        await (Task)method!.Invoke(handler, [request, stoppingToken])!;
                    }
                    outbox.State = OutboxEntity.OutboxStates.Completed;
                }
                catch (Exception e)
                {
                    outbox.State = OutboxEntity.OutboxStates.Error;
                    logger.LogError(e, "Error in calling handler for request {requestType}", outbox.TaskType);
                    continue;
                }
            }

            await outboxService.UpdateRangeAsync(outboxes, stoppingToken);

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        }
    }
}