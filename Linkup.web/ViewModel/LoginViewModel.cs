using System.ComponentModel.DataAnnotations;

namespace Linkup.web.ViewModel;

public class LoginViewModel
{
    [Required(ErrorMessage = "email is required")]
    [EmailAddress(ErrorMessage = "email is not valid")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "password is required")]
    [MinLength(6,ErrorMessage = "password must be at least 6 characters long")]
    public string Password { get; set; }
}