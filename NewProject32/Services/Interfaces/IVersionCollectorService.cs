using NewProject32.Collectors.DTO;
using NewProject32.Controllers;

namespace NewProject32.Services.Interfaces
{
    public interface IVersionCollectorService
    {
        Task<CollectorResult> CollectAndSaveAsync(string collectorName, CancellationToken cancellationToken = default);
        Task<IEnumerable<ProductDto>> GetAllProductsWithVersionsAsync(CancellationToken cancellationToken = default);
        Task<PagedResponse<ProductVersionListItemDto>> GetProductVersionsPagedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<IEnumerable<ProductsAndInformation>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    }

    public class CollectorResult
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalVersionsFound { get; set; }
        public int NewVersionsAdded { get; set; }
        public List<string> AddedVersions { get; set; } = new();
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<ProductVersionDto> Versions { get; set; } = new();
    }

    public class ProductVersionDto
    {
        public Guid Id { get; set; }
        public string Version { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string SourceUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class ProductsAndInformation
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Vendor { get; set; } = null!;
        public string SourceUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
