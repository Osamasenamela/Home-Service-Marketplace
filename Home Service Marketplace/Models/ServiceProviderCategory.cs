namespace Home_Service_Marketplace.Models
{
    public class ServiceProviderCategory
    {
        public int Id { get; set; }
        public int ServiceProviderId { get; set; }
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual ServiceProvider ServiceProvider { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
    }
}
