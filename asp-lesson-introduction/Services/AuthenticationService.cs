using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using asp_lesson_introduction.Configurations;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(
    IUserRepository userRepository, IOptions<JwtConfiguration> jwtConfigurationOptions
) : IAuthenticationService {
    
    private readonly JwtConfiguration _jwtConfiguration = jwtConfigurationOptions.Value;
    
    public async Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct)
    {
        if (await userRepository.ExistsByUsername(dto.Username, ct))
        {
            throw new ConflictException("User with that username already exists");
        }

        var user = await userRepository.Insert(dto.ToModel(), ct);
        
        return user.ToDto();
    }

    public async Task<TokenDto> LoginUser(UserLoginDto dto, CancellationToken ct)
    {
        var user = await userRepository.FindByUsername(dto.Username, ct);

        if (user is null || user.Username != dto.Username)
        {
            throw new AuthenticationException("Invalid username or password");
        }

        List<Claim> claims = [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Role, Enum.GetName(user.Role)!)
        ];
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtConfiguration.LifetimeMinutes);
        var token = new JwtSecurityToken(
            issuer: _jwtConfiguration.Issuer,
            audience: _jwtConfiguration.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(_jwtConfiguration.SigningKey, SecurityAlgorithms.HmacSha256)
        );
        var encodedToken = new JwtSecurityTokenHandler().WriteToken(token);
        
        return new TokenDto(encodedToken, expiresAt);
    }
}