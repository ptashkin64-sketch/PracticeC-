namespace NewProject32.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Vendor { get; set; } = null!;
        public string SourceUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductVersion> Versions { get; set; } = new List<ProductVersion>();

    }
}
