namespace StrivoLabSubscriptionTest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SubscriptionController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogger<SubscriptionController> _logger;

    public SubscriptionController(
        IAuthService authService,
        ISubscriptionService subscriptionService,
        ILogger<SubscriptionController> logger)
    {
        _authService = authService;
        _subscriptionService = subscriptionService;
        _logger = logger;
    }


    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("Login attempt for service_id: {ServiceId}", request.ServiceId);

        var (success, token, expiresAt, error) = await _authService.LoginAsync(request.ServiceId, request.Password);

        if (!success)
        {
            _logger.LogWarning("Login failed for service_id: {ServiceId}. Error: {Error}", request.ServiceId, error);
            return Unauthorized(ApiResponse<object>.ErrorResponse(error ?? "Authentication failed"));
        }

        var response = new LoginResponse
        {
            Token = token!,
            ExpiresAt = expiresAt!.Value,
            Message = "Login successful"
        };

        _logger.LogInformation("Login successful for service_id: {ServiceId}", request.ServiceId);
        return Ok(ApiResponse<LoginResponse>.SuccessResponse(response, "Login successful"));
    }


    [HttpPost("subscribe")]
    public async Task<ActionResult<ApiResponse<SubscriptionResponse>>> Subscribe([FromBody] SubscribeRequest request)
    {
        // Validate token
        var (isValid, serviceId, error) = await _authService.ValidateTokenAsync(request.TokenId);

        if (!isValid)
        {
            _logger.LogWarning("Subscribe failed - Token validation error: {Error}", error);

            if (error?.Contains("expired") == true)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("Token has expired"));
            }

            return Unauthorized(ApiResponse<object>.ErrorResponse(error ?? "Invalid token"));
        }

        // Subscribe user
        var (success, subscriptionId, message) = await _subscriptionService.SubscribeAsync(serviceId!.Value, request.PhoneNumber);

        if (!success)
        {
            _logger.LogWarning("Subscribe failed for phone: {PhoneNumber}. Message: {Message}", request.PhoneNumber, message);
            return Conflict(ApiResponse<object>.ErrorResponse(message ?? "Subscription failed"));
        }

        var response = new SubscriptionResponse
        {
            SubscriptionId = subscriptionId!,
            PhoneNumber = request.PhoneNumber,
            Message = message!,
            SubscribedAt = DateTime.UtcNow
        };

        _logger.LogInformation("User subscribed successfully. Phone: {PhoneNumber}, SubscriptionId: {SubscriptionId}",
            request.PhoneNumber, subscriptionId);

        return Ok(ApiResponse<SubscriptionResponse>.SuccessResponse(response, message));
    }


    [HttpPost("unsubscribe")]
    public async Task<ActionResult<ApiResponse<UnsubscribeResponse>>> Unsubscribe([FromBody] UnsubscribeRequest request)
    {
        // Validate token
        var (isValid, serviceId, error) = await _authService.ValidateTokenAsync(request.TokenId);

        if (!isValid)
        {
            _logger.LogWarning("Unsubscribe failed - Token validation error: {Error}", error);

            if (error?.Contains("expired") == true)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("Token has expired"));
            }

            return Unauthorized(ApiResponse<object>.ErrorResponse(error ?? "Invalid token"));
        }

        // Unsubscribe user
        var (success, message) = await _subscriptionService.UnsubscribeAsync(serviceId!.Value, request.PhoneNumber);

        if (!success)
        {
            _logger.LogWarning("Unsubscribe failed for phone: {PhoneNumber}. Message: {Message}", request.PhoneNumber, message);
            return NotFound(ApiResponse<object>.ErrorResponse(message ?? "User is not subscribed"));
        }

        var response = new UnsubscribeResponse
        {
            Message = message!,
            UnsubscribedAt = DateTime.UtcNow
        };

        _logger.LogInformation("User unsubscribed successfully. Phone: {PhoneNumber}", request.PhoneNumber);

        return Ok(ApiResponse<UnsubscribeResponse>.SuccessResponse(response, message));
    }


    [HttpPost("check-status")]
    public async Task<ActionResult<ApiResponse<StatusResponse>>> CheckStatus([FromBody] CheckStatusRequest request)
    {
        // Validate token
        var (isValid, serviceId, error) = await _authService.ValidateTokenAsync(request.TokenId);

        if (!isValid)
        {
            _logger.LogWarning("Check status failed - Token validation error: {Error}", error);

            if (error?.Contains("expired") == true)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("Token has expired"));
            }

            return Unauthorized(ApiResponse<object>.ErrorResponse(error ?? "Invalid token"));
        }

        // Get status
        var status = await _subscriptionService.GetStatusAsync(serviceId!.Value, request.PhoneNumber);

        _logger.LogInformation("Status checked for phone: {PhoneNumber}. IsSubscribed: {IsSubscribed}",
            request.PhoneNumber, status.IsSubscribed);

        return Ok(ApiResponse<StatusResponse>.SuccessResponse(status, "Status retrieved successfully"));
    }
}