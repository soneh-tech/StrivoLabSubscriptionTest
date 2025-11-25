namespace StrivoLabSubscriptionTest.API.Models.Entities;
public class Subscription
{
    public int Id { get; set; }
    public string? SubscriptionId { get; set; }
    public int ServiceId { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime SubscribedAt { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
    public Service Service { get; set; } = null!;
}
