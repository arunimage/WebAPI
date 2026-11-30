using Asp.Versioning;
using CitiesManager.Core.DTO;
using CitiesManager.Core.Identity;
using CitiesManager.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CitiesManager.WebAPI.Controllers.v1
{
  [AllowAnonymous]
  [ApiVersion("1.0")]
  public class AccountController : CustomControllerBase
  {
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;

    public AccountController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, SignInManager<ApplicationUser> signInManager, IJwtService jwtService)
    {
      _userManager = userManager;
      _roleManager = roleManager;
      _signInManager = signInManager;
      _jwtService = jwtService;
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

        var authenticationResponse = _jwtService.CreateJwtToken(user);
        user.RefreshToken = authenticationResponse.RefreshToken;
        user.RefreshTokenExpirationDateTime = authenticationResponse.RefreshTokenExpirationDateTime;

        await _userManager.UpdateAsync(user);

        return Ok(authenticationResponse);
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
          await _signInManager.SignInAsync(user, isPersistent: false);

          var authenticationResponse = _jwtService.CreateJwtToken(user);

          user.RefreshToken = authenticationResponse.RefreshToken;
          user.RefreshTokenExpirationDateTime = authenticationResponse.RefreshTokenExpirationDateTime;

          await _userManager.UpdateAsync(user);

          return Ok(authenticationResponse);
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

    [HttpPost("generate-new-jwt-token")]
    public async Task<IActionResult> GenerateNewAccesstoken(TokenModel tokenModel)
    {
      if (tokenModel==null)
      {
        return BadRequest("Invalid Client Request");
      }

      string? jwtToken = tokenModel.Token;
      string? refreshToken = tokenModel.RefreshToken;

      ClaimsPrincipal? principal = _jwtService.GetPrincipalFromJwtToken(jwtToken);

      if (principal==null)
      {
        return BadRequest("Invalid jwt access token");
      }

      string? email = principal.FindFirstValue(ClaimTypes.Email);

     ApplicationUser? user= await _userManager.FindByEmailAsync(email);

      if (user==null||user.RefreshToken!=tokenModel.RefreshToken||user.RefreshTokenExpirationDateTime<=DateTime.Now)
      {
        return BadRequest("Invalid Refresh Token");
      }

     AuthenticationResponse authenticationResponse= _jwtService.CreateJwtToken(user);
      user.RefreshToken = authenticationResponse.RefreshToken;
      user.RefreshTokenExpirationDateTime = authenticationResponse.RefreshTokenExpirationDateTime;

      await _userManager.UpdateAsync(user);

      return Ok(authenticationResponse);
    }
  }
}
