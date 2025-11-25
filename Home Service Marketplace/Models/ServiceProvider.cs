using System.ComponentModel.DataAnnotations;

namespace Home_Service_Marketplace.Models
{
    public class ServiceProvider
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string InsuranceNumber { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public decimal Rating { get; set; } = 0;
        public int TotalJobs { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
        
        // Service areas
        public string ServiceAreas { get; set; } = string.Empty; // JSON array of areas
        public decimal HourlyRate { get; set; }
        public decimal CalloutFee { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
        public virtual ICollection<ServiceProviderCategory> Categories { get; set; } = new List<ServiceProviderCategory>();
    }
}
