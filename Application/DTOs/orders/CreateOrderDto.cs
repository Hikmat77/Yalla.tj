using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.orders;

public class CreateOrderDto
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    [Required]
    public DateTime OrderDate { get; set; }
    [Required, MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = [];
}
