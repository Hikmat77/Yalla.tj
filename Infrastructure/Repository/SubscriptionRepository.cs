using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class SubscriptionRepository(AppDbContext appDbContext) : ISubscriptionRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddSubscriptionAsync(Subscription subscription)
    {
        await _context.Subscriptions.AddAsync(subscription);
        return await _context.SaveChangesAsync() > 0;
    }

    public Task<PagedResult<Subscription>> GetActiveSubscriptionsAsync(SubscriptionFilter filter)
    {
        return GetSubscriptionsAsync(_context.Subscriptions.Where(x => x.IsActive), filter);
    }

    public Task<PagedResult<Subscription>> GetCompanySubscriptionsAsync(int companyId, SubscriptionFilter filter)
    {
        return GetSubscriptionsAsync(_context.Subscriptions.Where(x => x.CompanyId == companyId), filter);
    }

    private async Task<PagedResult<Subscription>> GetSubscriptionsAsync(
        IQueryable<Subscription> query,
        SubscriptionFilter filter)
    {
        query = query.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.PlanType))
        {
            var planType = filter.PlanType.Trim().ToLower();
            query = query.Where(x => x.PlanType.ToLower().Contains(planType));
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(x => x.IsActive == filter.IsActive.Value);
        }

        if (filter.StartDateFrom.HasValue)
        {
            var startDateFrom = filter.StartDateFrom.Value.Date;
            query = query.Where(x => x.StartDate >= startDateFrom);
        }

        if (filter.StartDateTo.HasValue)
        {
            var startDateTo = filter.StartDateTo.Value.Date;
            query = query.Where(x => x.StartDate <= startDateTo);
        }

        if (filter.EndDateFrom.HasValue)
        {
            var endDateFrom = filter.EndDateFrom.Value.Date;
            query = query.Where(x => x.EndDate >= endDateFrom);
        }

        if (filter.EndDateTo.HasValue)
        {
            var endDateTo = filter.EndDateTo.Value.Date;
            query = query.Where(x => x.EndDate <= endDateTo);
        }

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Subscription>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<bool> UpdateSubscriptionStatusAsync(int id, bool isActive)
    {
        var subscription = await _context.Subscriptions.FirstOrDefaultAsync(x => x.Id == id);
        if (subscription is null)
        {
            return false;
        }

        subscription.IsActive = isActive;
        subscription.UpdatedAt = DateTime.UtcNow;

        return await _context.SaveChangesAsync() > 0;
    }
}
