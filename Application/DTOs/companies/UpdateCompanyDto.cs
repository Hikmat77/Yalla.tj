using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.companies;

public class UpdateCompanyDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(500, MinimumLength = 1)]
    public string Address { get; set; } = string.Empty;
    [Required, Phone, StringLength(50)]
    public string Phone { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;
}