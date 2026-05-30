namespace ProfileService.OutBoxService.Interfaces;

public interface IOutBoxHandler<in TOutbox>
{
    Task HandleAsync(TOutbox model, CancellationToken cancellation = default);
}
