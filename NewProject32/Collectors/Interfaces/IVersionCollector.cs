using NewProject32.Collectors.DTO;

namespace NewProject32.Collectors.Interfaces
{
    public interface IVersionCollector
    {
        string ProductName { get; }
        Task<IReadOnlyCollection<CollectedVersion>> CollectAsync(CancellationToken cancellationToken = default);

    }
}
