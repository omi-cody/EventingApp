using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EventingApp.ApiService.Controllers.User.Dto;

public sealed record  CreateUserRequestDto
{
    [Required] //data annotation for validation
    [MaxLength(20)]
    [RegularExpression("^([A-Z][a-z]+)( [A-Z][a-z]+)*$", ErrorMessage = "The Full Name field is not in a valid format.")]
    [property: Description("The user's full name, up to 64 characters")]
    public string Name { get; set; }
    
    [Required]
    [EmailAddress]
    [property: Description("The user's email address")]
    public string Email { get; set; }
    [Required]
    [MaxLength(130)]
    public string Address { get; set; }
}