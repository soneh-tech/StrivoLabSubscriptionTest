namespace StrivoLabSubscriptionTest.API.Services;

public interface IAuthService
{
    Task<(bool Success, string? Token, DateTime? ExpiresAt, string? Error)> LoginAsync(string serviceId, string password);
    Task<(bool IsValid, int? ServiceId, string? Error)> ValidateTokenAsync(string tokenId);
}

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, ITokenService tokenService, IConfiguration configuration)
    {
        _context = context;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    public async Task<(bool Success, string? Token, DateTime? ExpiresAt, string? Error)> LoginAsync(string serviceId, string password)
    {
        // Find the service
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId);

        if (service == null)
        {
            return (false, null, null, "Invalid service_id or password");
        }

        if (!service.IsActive)
        {
            return (false, null, null, "Service is not active");
        }

        // Verify password
        if (!BCrypt.Net.BCrypt.Verify(password, service.PasswordHash))
        {
            return (false, null, null, "Invalid service_id or password");
        }

        // Check for existing valid token
        var existingToken = await _context.ServiceTokens
            .Where(t => t.ServiceId == service.Id
                     && !t.IsRevoked
                     && t.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(t => t.ExpiresAt)
            .FirstOrDefaultAsync();

        if (existingToken != null)
        {
            // Return existing valid token
            return (true, existingToken.TokenId, existingToken.ExpiresAt, null);
        }

        // Generate new token
        var tokenExpirationHours = _configuration.GetValue("JwtSettings:TokenExpirationHours", 1);
        var expiresAt = DateTime.UtcNow.AddHours(tokenExpirationHours);
        var tokenId = _tokenService.GenerateToken(serviceId, service.Id, expiresAt);

        // Save token to database
        var serviceToken = new ServiceToken
        {
            TokenId = tokenId,
            ServiceId = service.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            IsRevoked = false
        };

        _context.ServiceTokens.Add(serviceToken);
        await _context.SaveChangesAsync();

        return (true, tokenId, expiresAt, null);
    }

    public async Task<(bool IsValid, int? ServiceId, string? Error)> ValidateTokenAsync(string tokenId)
    {
        var token = await _context.ServiceTokens
            .Include(t => t.Service)
            .FirstOrDefaultAsync(t => t.TokenId == tokenId);

        if (token == null)
        {
            return (false, null, "Invalid token");
        }

        if (token.IsRevoked)
        {
            return (false, null, "Token has been revoked");
        }

        if (token.ExpiresAt <= DateTime.UtcNow)
        {
            return (false, null, "Token has expired");
        }

        if (!token.Service.IsActive)
        {
            return (false, null, "Service is not active");
        }

        return (true, token.ServiceId, null);
    }
}