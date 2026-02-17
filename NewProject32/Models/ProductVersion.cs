namespace NewProject32.Models
{
    public class ProductVersion
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Version { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string SourceUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Product Product { get; set; } = null!;
    }
}
