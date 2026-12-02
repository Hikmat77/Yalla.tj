using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.subscriptions;

public class CreateSubscriptionDto
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    [Required, StringLength(100, MinimumLength = 1)]
    public string PlanType { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int MealsPerDay { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
}