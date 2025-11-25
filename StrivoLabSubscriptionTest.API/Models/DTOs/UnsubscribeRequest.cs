namespace StrivoLabSubscriptionTest.API.Models.DTOs;
public class UnsubscribeRequest
{
    public string? ServiceId { get; set; }
    public string? TokenId { get; set; }
    public string? PhoneNumber { get; set; }
}
