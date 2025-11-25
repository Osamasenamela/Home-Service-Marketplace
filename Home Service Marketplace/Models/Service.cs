namespace Home_Service_Marketplace.Models
{
    public class Service
    {
        public int Id { get; set; }
        public int ServiceProviderId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public string PricingType { get; set; } = string.Empty; // "Fixed", "Hourly", "Per Item"
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual ServiceProvider ServiceProvider { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
