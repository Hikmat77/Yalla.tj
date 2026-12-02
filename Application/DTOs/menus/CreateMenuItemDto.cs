using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.menus;

public class CreateMenuItemDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Description { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }
    [Required, StringLength(100, MinimumLength = 1)]
    public string Category { get; set; } = string.Empty;
}