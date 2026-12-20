using System.ComponentModel.DataAnnotations;

namespace FaultTracking.Common.Dtos;

public class RegisterRequest
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), StringLength(100)]
    public string Password { get; set; } = string.Empty;
}
