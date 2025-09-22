using System.ComponentModel.DataAnnotations;

namespace Linkup.web.ViewModel;

public class RegisterViewModel
{
    [Required(ErrorMessage = "fullname is required")]
    [MaxLength(20, ErrorMessage = "fullname must be less than 20 characters")]
    [MinLength(2, ErrorMessage = "fullname must be greater than 2 characters")]
    public string Fullname { get; set; }
    
    [Required(ErrorMessage = "email is required")]
    [EmailAddress(ErrorMessage = "email is not valid")]
    public string Email { get; set; }
    [Required(ErrorMessage = "password is required")]
    [MinLength(6,ErrorMessage = "password must be at least 6 characters long")]
    public string Password { get; set; }
}