namespace StrivoLabSubscriptionTest.API.Services;

public interface ISubscriptionService
{
    Task<(bool Success, string? SubscriptionId, string? Message)> SubscribeAsync(int serviceId, string phoneNumber);
    Task<(bool Success, string? Message)> UnsubscribeAsync(int serviceId, string phoneNumber);
    Task<StatusResponse> GetStatusAsync(int serviceId, string phoneNumber);
}

public class SubscriptionService : ISubscriptionService
{
    private readonly ApplicationDbContext _context;

    public SubscriptionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string? SubscriptionId, string? Message)> SubscribeAsync(int serviceId, string phoneNumber)
    {
        // Check if user is already subscribed
        var existingSubscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId
                                   && s.PhoneNumber == phoneNumber
                                   && s.IsActive);

        if (existingSubscription != null)
        {
            return (false, null, "User is already subscribed");
        }

        // Check if there's an inactive subscription (previously unsubscribed)
        var inactiveSubscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId
                                   && s.PhoneNumber == phoneNumber
                                   && !s.IsActive);

        if (inactiveSubscription != null)
        {
            // Reactivate the subscription
            inactiveSubscription.IsActive = true;
            inactiveSubscription.SubscribedAt = DateTime.UtcNow;
            inactiveSubscription.UnsubscribedAt = null;

            await _context.SaveChangesAsync();

            return (true, inactiveSubscription.SubscriptionId, "User successfully re-subscribed");
        }

        // Create new subscription
        var subscription = new Subscription
        {
            SubscriptionId = Guid.NewGuid().ToString(),
            ServiceId = serviceId,
            PhoneNumber = phoneNumber,
            IsActive = true,
            SubscribedAt = DateTime.UtcNow
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return (true, subscription.SubscriptionId, "User successfully subscribed");
    }

    public async Task<(bool Success, string? Message)> UnsubscribeAsync(int serviceId, string phoneNumber)
    {
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId
                                   && s.PhoneNumber == phoneNumber
                                   && s.IsActive);

        if (subscription == null)
        {
            return (false, "User is not subscribed");
        }

        subscription.IsActive = false;
        subscription.UnsubscribedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (true, "User successfully unsubscribed");
    }

    public async Task<StatusResponse> GetStatusAsync(int serviceId, string phoneNumber)
    {
        var subscription = await _context.Subscriptions
            .OrderByDescending(s => s.SubscribedAt)
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId
                                   && s.PhoneNumber == phoneNumber);

        if (subscription == null)
        {
            return new StatusResponse
            {
                IsSubscribed = false,
                PhoneNumber = phoneNumber,
                Status = "Never subscribed"
            };
        }

        return new StatusResponse
        {
            IsSubscribed = subscription.IsActive,
            PhoneNumber = phoneNumber,
            SubscriptionId = subscription.SubscriptionId,
            SubscribedAt = subscription.SubscribedAt,
            UnsubscribedAt = subscription.UnsubscribedAt,
            Status = subscription.IsActive ? "Subscribed" : "Unsubscribed"
        };
    }
}