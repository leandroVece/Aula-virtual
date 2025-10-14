using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Domain.Entities;


namespace Application.ingoing;

public interface ITokenService
{
    JwtSecurityToken GetToken(List<Claim> authClaims);
    string GenerateRefreshToken();
    ClaimsPrincipal GetClaimsPrincipal(string tokenAccess);
    Task<string> RenewAccessTokenAsync(IUser user);
}