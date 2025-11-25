namespace StrivoLabSubscriptionTest.API.Models.Entities;

public class Service
{
    public int Id { get; set; }
    public string? ServiceId { get; set; } 
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
