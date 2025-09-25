using Framework.Authentication.Settings;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Framework.Authentication.Services;

public class JwtProvider
{
    public string Generate(Guid userId, string userName, string roles, DateTime expiresIn)
    {
        List<Claim> claims = [
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, userName),
            .. roles.Split(",").Select(role => new Claim("roles", role))
        ];

        var privateKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings.PRIVATE_KEY));
        var signingCredentials = new SigningCredentials(privateKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiresIn,
            signingCredentials: signingCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}