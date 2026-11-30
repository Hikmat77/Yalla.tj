using Application.DTOs.orders;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IOrderService
{
    Task<PagedResponse<OrderDto>> GetCompanyOrdersAsync(int companyId, OrderFilter filter);
    Task<ApiResponse<string>> CreateOrderAsync(CreateOrderDto request);
    Task<ApiResponse<string>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto request);
    Task<ApiResponse<DailySummaryDto>> GetDailySummaryAsync(DateTime date);
    Task<ApiResponse<List<CompanyStatisticsDto>>> GetCompanyOrderStatisticsAsync();
}