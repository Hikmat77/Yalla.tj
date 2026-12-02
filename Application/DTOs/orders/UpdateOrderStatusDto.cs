using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.orders;

public class UpdateOrderStatusDto
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Status { get; set; } = string.Empty;
}