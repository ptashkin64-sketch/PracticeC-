using NewProject32.Collectors;
using NewProject32.Collectors.DTO;
using NewProject32.Collectors.Interfaces;
using NewProject32.Controllers;
using NewProject32.Models;
using NewProject32.Repositories.Interfaces;
using NewProject32.Services.Interfaces;

namespace NewProject32.Services
{
    public class VersionCollectorService : IVersionCollectorService
    {
        private readonly IProductRepository _productRepository;
        private readonly IEnumerable<IVersionCollector> _collectors;
        private readonly ILogger<VersionCollectorService> _logger;

        public VersionCollectorService(
            IProductRepository productRepository,
            IEnumerable<IVersionCollector> collectors,
            ILogger<VersionCollectorService> logger)
        {
            _productRepository = productRepository;
            _collectors = collectors;
            _logger = logger;
        }

        public async Task<CollectorResult> CollectAndSaveAsync(string collectorName, CancellationToken cancellationToken = default)
        {
            var result = new CollectorResult { Success = false };

            try
            {
                // Находим нужный коллектор
                var collector = _collectors.FirstOrDefault(c =>
                    c.ProductName.Equals(collectorName, StringComparison.OrdinalIgnoreCase));

                if (collector == null)
                {
                    result.ErrorMessage = $"Collector for product '{collectorName}' not found";
                    return result;
                }

                result.ProductName = collector.ProductName;

                _logger.LogInformation("Starting collection for {ProductName}", collector.ProductName);

                // Получаем данные от коллектора
                var collectedVersions = await collector.CollectAsync(cancellationToken);
                result.TotalVersionsFound = collectedVersions.Count;

                _logger.LogInformation("Collected {Count} versions for {ProductName}",
                    result.TotalVersionsFound, collector.ProductName);

                // Проверяем существование продукта
                var product = await _productRepository.GetProductByNameAsync(collector.ProductName, cancellationToken);

                if (product == null)
                {
                    // Создаем новый продукт
                    product = new Product
                    {
                        Id = Guid.NewGuid(),
                        Name = collector.ProductName,
                        Vendor = ExtractVendorFromCollector(collector),
                        SourceUrl = ExtractSourceUrlFromCollector(collector),
                        CreatedAt = DateTime.UtcNow
                    };

                    await _productRepository.AddProductAsync(product, cancellationToken);
                    _logger.LogInformation("Created new product: {ProductName}", product.Name);
                }

                // Проверяем существующие версии и добавляем только новые
                var newVersions = new List<ProductVersion>();

                foreach (var collectedVersion in collectedVersions)
                {
                    var versionExists = await _productRepository.VersionExistsAsync(
                        product.Id,
                        collectedVersion.Version,
                        cancellationToken);

                    if (!versionExists)
                    {
                        newVersions.Add(new ProductVersion
                        {
                            Id = Guid.NewGuid(),
                            ProductId = product.Id,
                            Version = collectedVersion.Version,
                            ReleaseDate = collectedVersion.ReleaseDate,
                            SourceUrl = collectedVersion.SourceUrl,
                            CreatedAt = DateTime.UtcNow
                        });

                        result.AddedVersions.Add(collectedVersion.Version);
                    }
                }


                // Сохраняем новые версии
                if (newVersions.Any())
                {
                    await _productRepository.AddProductVersionsRangeAsync(newVersions, cancellationToken);
                    result.NewVersionsAdded = newVersions.Count;

                    _logger.LogInformation("Added {NewCount} new versions for {ProductName}",
                        result.NewVersionsAdded, collector.ProductName);
                }
                else
                {
                    _logger.LogInformation("No new versions found for {ProductName}", collector.ProductName);
                }

                await _productRepository.SaveChangesAsync(cancellationToken);

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error collecting and saving versions for {CollectorName}", collectorName);
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsWithVersionsAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllProductsWithVersionsAsync(cancellationToken);

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Vendor = p.Vendor,
                SourceUrl = p.SourceUrl,
                CreatedAt = p.CreatedAt,
                Versions = p.Versions.Select(v => new ProductVersionDto
                {
                    Id = v.Id,
                    Version = v.Version,
                    ReleaseDate = v.ReleaseDate,
                    SourceUrl = v.SourceUrl,
                    CreatedAt = v.CreatedAt
                }).OrderByDescending(v => v.ReleaseDate).ToList()
            });
        }

        private string ExtractVendorFromCollector(IVersionCollector collector)
        {
            if (collector is VaultwardenCollector)
                return "dani-garcia";
            if (collector is FreepbxCollector)
                return "FreePBX";
            if (collector is JenkinsCollector)
                return "Jenkins";
            if (collector is JitsiMeetCollector)
                return "jitsi-jenkins";
            if (collector is SuiteCrmCollector)
                return "jack7anderson7";


            return "Unknown";
        }

        private string ExtractSourceUrlFromCollector(IVersionCollector collector)
        {
            if (collector is VaultwardenCollector)
                return "https://github.com/dani-garcia/vaultwarden";
            if (collector is FreepbxCollector)
                return "https://github.com/freepbx";
            if (collector is JenkinsCollector)
                return "https://github.com/jenkinsci";
            if (collector is JitsiMeetCollector)
                return "https://github.com/jitsi/jitsi-meet";
            if (collector is SuiteCrmCollector)
                return "https://github.com/jack7anderson7/SuiteCRM";

            return string.Empty;
        }

        public async Task<IEnumerable<ProductsAndInformation>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
           var products = await _productRepository.GetAllProductsAsync(cancellationToken);
            return products.Select(p => new ProductsAndInformation
            {
                Id = p.Id,
                Name = p.Name,
                Vendor = p.Vendor,
                SourceUrl = p.SourceUrl,
                CreatedAt = p.CreatedAt   
            });
        }
        public async Task<PagedResponse<ProductVersionListItemDto>> GetProductVersionsPagedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _productRepository.GetProductVersionsPagedAsync(
                productId, page, pageSize, cancellationToken);

            var itemDtos = items.Select(v => new ProductVersionListItemDto
            {
                Version = v.Version,
                ReleaseDate = v.ReleaseDate,
                SourceUrl = v.SourceUrl
            });

            return new PagedResponse<ProductVersionListItemDto>
            {
                Total = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = itemDtos
            };
        }
    }
}
