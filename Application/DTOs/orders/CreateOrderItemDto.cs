using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.orders;

public class CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}