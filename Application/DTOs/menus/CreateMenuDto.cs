using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.menus;

public class CreateMenuDto
{
    [Required]
    public DateTime MenuDate { get; set; }
    public bool IsActive { get; set; } = true;
}
