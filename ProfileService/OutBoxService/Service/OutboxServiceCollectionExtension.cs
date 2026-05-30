using ProfileService.OutBoxService.Interfaces;

namespace ProfileService.OutBoxService.Service;

public static class OutboxServiceCollectionExtension
{
    public static IServiceCollection AddOutbox(this IServiceCollection services)
    {
        services.AddSingleton<IOutboxService, OutboxService>();


        services
            .Scan(scan => scan
                .FromAssemblyOf<OutboxService>()
                .AddClasses(classes => classes.AssignableTo(typeof(IOutBoxHandler<>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime());

        services.AddHostedService<OutboxWorkerService>();

        return services;
    }
}