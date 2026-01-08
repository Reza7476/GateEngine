using System.ComponentModel.DataAnnotations;

namespace GateEngine.Application.UseCases.Contracts.Dtos;
public class AddInitialAdminHandlerDto
{
    [Required]
    public string NationalId { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Email { get; set; }
    public string? FatherName { get; set; }
    [Required]
    public string Mobile { get; set; } = default!;
    public string CategoryId { get; set; } = default!;
    public string? Password { get; set; }
}
