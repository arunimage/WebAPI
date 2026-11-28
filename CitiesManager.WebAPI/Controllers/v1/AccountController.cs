using Asp.Versioning;
using CitiesManager.Core.DTO;
using CitiesManager.Core.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CitiesManager.WebAPI.Controllers.v1
{
  [AllowAnonymous]
  [ApiVersion("1.0")]
  public class AccountController : CustomControllerBase
  {
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, SignInManager<ApplicationUser> signInManager)
    {
      _userManager = userManager;
      _roleManager = roleManager;
      _signInManager = signInManager;
    }

    [HttpPost]
    [Route("register")]
    public async Task<ActionResult<ApplicationUser>> PostRegister(RegisterDTO registerDTO)
    {
      //Validation
      if (!ModelState.IsValid)
      {
        string errorMessage = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        return Problem(errorMessage);
      }

      //Create User
      ApplicationUser user = new ApplicationUser()
      {
        Email = registerDTO.Email,
        PhoneNumber = registerDTO.PhoneNumber,
        PersonName = registerDTO.PersonName,
        UserName = registerDTO.Email
      };

      var result = await _userManager.CreateAsync(user, registerDTO.Password);

      if (result.Succeeded)
      {
        //Sign in
        await _signInManager.SignInAsync(user, isPersistent: false);

        return Ok(user);
      }

      else
      {
        string errorMessage = string.Join(" | ", result.Errors.Select(e => e.Description));
        return Problem(errorMessage);
      }
    }

    [HttpPost("login")]
    public async Task<IActionResult> PostLogin(LoginDTO loginDTO)
    {
      if (!ModelState.IsValid)
      {
        string errorMessage = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

        return Problem(errorMessage);
      }

      var result = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, isPersistent: false, lockoutOnFailure: false);

      if (result.Succeeded)
      {
        ApplicationUser? user = await _userManager.FindByEmailAsync(loginDTO.Email);

        if (user == null)
        {
          return NoContent();
        }
        else
        {
          return Ok(new
          {
            personName = user.PersonName,
            email = user.Email
          });
        }
      }
      else
      {
        return Problem("Invalid email or Password");
      }
    }

    [HttpGet("logout")]
    public async Task<IActionResult> GetLogout()
    {
      await _signInManager.SignOutAsync();
      return NoContent();
    }


    [HttpGet]
    public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
    {
      ApplicationUser? user = await _userManager.FindByEmailAsync(email);

      if (user == null)
      {
        return Ok(true);
      }

      return Ok(false);
    }
  }
}
