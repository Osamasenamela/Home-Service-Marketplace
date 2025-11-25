namespace Home_Service_Marketplace.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public string ServiceProviderId { get; set; } = string.Empty;
        public int Rating { get; set; } // 1-5 stars
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsVisible { get; set; } = true;
        
        // Navigation properties
        public virtual Job Job { get; set; } = null!;
        public virtual User Customer { get; set; } = null!;
        public virtual User ServiceProvider { get; set; } = null!;
    }
}
