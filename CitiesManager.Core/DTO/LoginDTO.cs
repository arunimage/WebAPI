using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CitiesManager.Core.DTO
{
  public class LoginDTO
  {
    [Required(ErrorMessage = "UserName is required")]
    [EmailAddress(ErrorMessage = "Email address should be in proper format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
  }
}
