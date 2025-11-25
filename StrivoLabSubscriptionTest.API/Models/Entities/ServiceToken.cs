namespace StrivoLabSubscriptionTest.API.Models.Entities;
public class ServiceToken
{
    public int Id { get; set; }
    public string? TokenId { get; set; }
    public int ServiceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public Service? Service { get; set; }
}
