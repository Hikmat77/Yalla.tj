namespace Domain.Filters;

public class MenuFilter : PaginationParameters
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? IsActive { get; set; }
}
