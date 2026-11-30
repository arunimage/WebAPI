using CitiesManager.Core.DTO;
using CitiesManager.Core.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace CitiesManager.Core.ServiceContracts
{
  public interface IJwtService
  {
    AuthenticationResponse CreateJwtToken(ApplicationUser user);

    ClaimsPrincipal? GetPrincipalFromJwtToken(string? token);
  }
}
