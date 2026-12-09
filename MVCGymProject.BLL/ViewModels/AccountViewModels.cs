using System.ComponentModel.DataAnnotations;

namespace MVCGymProject.BLL.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "User name is required.")]
    [Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
