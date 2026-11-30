using Application.DTOs.subscriptions;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ISubscriptionService
{
    Task<PagedResponse<SubscriptionDto>> GetCompanySubscriptionsAsync(int companyId, SubscriptionFilter filter);
    Task<ApiResponse<string>> CreateSubscriptionAsync(CreateSubscriptionDto request);
    Task<ApiResponse<string>> UpdateSubscriptionStatusAsync(int id, UpdateSubscriptionStatusDto request);
    Task<PagedResponse<SubscriptionDto>> GetActiveSubscriptionsAsync(SubscriptionFilter filter);
}