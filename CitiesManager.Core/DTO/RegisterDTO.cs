using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CitiesManager.Core.DTO
{
  public class RegisterDTO
  {
    [Required(ErrorMessage ="Person Name can't be blank")]
    public string PersonName { get; set; }

    [Required(ErrorMessage = "Email can't be blank")]
    [EmailAddress(ErrorMessage = "Email should be in proper format")]
    [Remote(action:"IsEmailAlreadyRegistered", controller:"Account", ErrorMessage ="Email Already is in use")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone Number can't be blank")]
    [RegularExpression("^[0-9]*$",ErrorMessage = "PhoneNumber should contain digits only")]
        public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Password can't be blank")]
    public string Password { get; set; }

    [Required(ErrorMessage = "ConfirmPassword should match with Password")]
    [Compare("Password",ErrorMessage ="Passord and confirmpassword must match")]
    public string ConfirmPassword { get; set; }
  }
}
