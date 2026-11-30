using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface ISubscriptionRepository
{
    Task<bool> AddSubscriptionAsync(Subscription subscription);
    Task<bool> UpdateSubscriptionStatusAsync(int id, bool isActive);
    Task<PagedResult<Subscription>> GetCompanySubscriptionsAsync(int companyId, SubscriptionFilter filter);
    Task<PagedResult<Subscription>> GetActiveSubscriptionsAsync(SubscriptionFilter filter);
}