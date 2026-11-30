namespace Domain.Filters;

public class OrderFilter : PaginationParameters
{
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
