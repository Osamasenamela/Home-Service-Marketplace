namespace Home_Service_Marketplace.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public int? ServiceProviderId { get; set; }
        public int ServiceId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public decimal EstimatedCost { get; set; }
        public decimal FinalCost { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Assigned, InProgress, Completed, Cancelled
        public DateTime RequestedDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string SpecialInstructions { get; set; } = string.Empty;
        public bool IsUrgent { get; set; } = false;
        
        // Payment information
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Refunded
        public decimal PlatformCommission { get; set; }
        public decimal ServiceProviderEarnings { get; set; }
        
        // Navigation properties
        public virtual User Customer { get; set; } = null!;
        public virtual ServiceProvider? ServiceProvider { get; set; }
        public virtual Service Service { get; set; } = null!;
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
