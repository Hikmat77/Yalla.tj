using Asp.Versioning;
using Application.DTOs.subscriptions;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class SubscriptionsController(
    ISubscriptionService subscriptionService,
    ILogger<SubscriptionsController> logger) : ControllerBase
{
    private ISubscriptionService service = subscriptionService;
    private ILogger<SubscriptionsController> _logger = logger;

    [HttpGet("company/{companyId:int}")]
    public async Task<PagedResponse<SubscriptionDto>> GetCompanySubscriptions(
        int companyId,
        [FromQuery] SubscriptionFilter filter)
    {
        _logger.LogInformation("GET api/Subscriptions/company/{companyId} {date}", companyId, DateTime.Now);
        var res = await service.GetCompanySubscriptionsAsync(companyId, filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> AddSubscription(CreateSubscriptionDto request)
    {
        _logger.LogInformation("POST api/Subscriptions {date}", DateTime.Now);
        var res = await service.CreateSubscriptionAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> UpdateSubscriptionStatus(int id, UpdateSubscriptionStatusDto request)
    {
        _logger.LogInformation("PUT api/Subscriptions/{id}/status {date}", id, DateTime.Now);
        var res = await service.UpdateSubscriptionStatusAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("active")]
    public async Task<PagedResponse<SubscriptionDto>> GetActiveSubscriptions(
        [FromQuery] SubscriptionFilter filter)
    {
        _logger.LogInformation("GET api/Subscriptions/active {date}", DateTime.Now);
        return await service.GetActiveSubscriptionsAsync(filter);
    }
}