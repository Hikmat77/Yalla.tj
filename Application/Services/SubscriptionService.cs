using System.Net;
using Application.DTOs.subscriptions;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;

namespace Application.Services;

public class SubscriptionService(
    ISubscriptionRepository subscriptionRepository,
    ICompanyRepository companyRepository) : ISubscriptionService
{
    private ISubscriptionRepository repository = subscriptionRepository;
    private ICompanyRepository _companyRepository = companyRepository;

    public async Task<PagedResponse<SubscriptionDto>> GetCompanySubscriptionsAsync(
        int companyId,
        SubscriptionFilter filter)
    {
        var company = await _companyRepository.GetCompanyAsync(companyId);
        if (company == null)
        {
            return new PagedResponse<SubscriptionDto>(
                HttpStatusCode.NotFound,
                "Company not found.",
                filter.PageNumber,
                filter.PageSize);
        }
        var subscriptions = await repository.GetCompanySubscriptionsAsync(companyId, filter);
        var items = subscriptions.Items.Select(ToDto).ToList();
        return new PagedResponse<SubscriptionDto>(
            items,
            subscriptions.TotalCount,
            subscriptions.PageNumber,
            subscriptions.PageSize,
            "List of subscriptions of the company.");
    }

    public async Task<ApiResponse<string>> CreateSubscriptionAsync(CreateSubscriptionDto request)
    {
        if (request.EndDate < request.StartDate)
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "EndDate cannot be earlier than StartDate.");
        }
        var company = await _companyRepository.GetCompanyAsync(request.CompanyId);
        if (company == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Company not found.");
        }
        var subscription = new Subscription()
        {
            CompanyId = request.CompanyId,
            PlanType = request.PlanType,
            MealsPerDay = request.MealsPerDay,
            Price = request.Price,
            StartDate = DateTime.SpecifyKind(request.StartDate.Date, DateTimeKind.Unspecified),
            EndDate = DateTime.SpecifyKind(request.EndDate.Date, DateTimeKind.Unspecified),
            IsActive = true
        };
        var res = await repository.AddSubscriptionAsync(subscription);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> UpdateSubscriptionStatusAsync(int id, UpdateSubscriptionStatusDto request)
    {
        var res = await repository.UpdateSubscriptionStatusAsync(id, request.IsActive);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Updated!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Subscription not found.");
    }

    public async Task<PagedResponse<SubscriptionDto>> GetActiveSubscriptionsAsync(SubscriptionFilter filter)
    {
        var subscriptions = await repository.GetActiveSubscriptionsAsync(filter);
        var items = subscriptions.Items.Select(ToDto).ToList();
        return new PagedResponse<SubscriptionDto>(
            items,
            subscriptions.TotalCount,
            subscriptions.PageNumber,
            subscriptions.PageSize,
            "List of active subscriptions.");
    }

    private SubscriptionDto ToDto(Subscription x)
    {
        return new SubscriptionDto()
        {
            Id = x.Id,
            CompanyId = x.CompanyId,
            PlanType = x.PlanType,
            MealsPerDay = x.MealsPerDay,
            Price = x.Price,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            IsActive = x.IsActive
        };
    }
}