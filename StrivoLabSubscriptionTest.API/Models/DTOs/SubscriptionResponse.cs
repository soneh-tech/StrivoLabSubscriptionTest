namespace StrivoLabSubscriptionTest.API.Models.DTOs;
public class SubscriptionResponse
{
    public string? SubscriptionId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Message { get; set; }
    public DateTime? SubscribedAt { get; set; }
}
