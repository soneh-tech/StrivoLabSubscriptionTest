namespace StrivoLabSubscriptionTest.API.Models.DTOs;
public class StatusResponse
{
    public bool? IsSubscribed { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SubscriptionId { get; set; }
    public DateTime? SubscribedAt { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
    public string? Status { get; set; }
}
