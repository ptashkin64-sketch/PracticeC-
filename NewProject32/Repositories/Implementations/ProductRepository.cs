using Microsoft.EntityFrameworkCore;
using NewProject32.Infrastraction;
using NewProject32.Models;
using NewProject32.Repositories.Interfaces;

namespace NewProject32.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly VersionCollectorDbContext _context;

        public ProductRepository(VersionCollectorDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetProductByNameAsync(string productName, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Name == productName, cancellationToken);
        }

        public async Task<Product?> GetProductWithVersionsAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Versions)
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
        }

        public async Task<IEnumerable<Product>> GetAllProductsWithVersionsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Versions)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<ProductVersion?> GetVersionByProductAndVersionAsync(Guid productId, string version, CancellationToken cancellationToken = default)
        {
            return await _context.ProductVersions
                .FirstOrDefaultAsync(pv => pv.ProductId == productId && pv.Version == version, cancellationToken);
        }

        public async Task<bool> ProductExistsAsync(string productName, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .AnyAsync(p => p.Name == productName, cancellationToken);
        }

        public async Task<bool> VersionExistsAsync(Guid productId, string version, CancellationToken cancellationToken = default)
        {
            return await _context.ProductVersions
                .AnyAsync(pv => pv.ProductId == productId && pv.Version == version, cancellationToken);
        }

        public async Task<Product> AddProductAsync(Product product, CancellationToken cancellationToken = default)
        {
            var entry = await _context.Products.AddAsync(product, cancellationToken);
            return entry.Entity;
        }

        public async Task<ProductVersion> AddProductVersionAsync(ProductVersion version, CancellationToken cancellationToken = default)
        {
            var entry = await _context.ProductVersions.AddAsync(version, cancellationToken);
            return entry.Entity;
        }

        public async Task AddProductVersionsRangeAsync(IEnumerable<ProductVersion> versions, CancellationToken cancellationToken = default)
        {
            await _context.ProductVersions.AddRangeAsync(versions, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products.ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<ProductVersion> Items, int TotalCount)> GetProductVersionsPagedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var productExists = await _context.Products.AnyAsync(p => p.Id == productId, cancellationToken);
            if (!productExists)
            {
                return (Enumerable.Empty<ProductVersion>(), 0);
            }

            var query = _context.ProductVersions
                .Where(v => v.ProductId == productId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(v => v.ReleaseDate)
                .ThenBy(v => v.Version)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
