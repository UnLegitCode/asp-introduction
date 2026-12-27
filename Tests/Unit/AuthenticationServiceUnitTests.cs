using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using asp_lesson_introduction.Configurations;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Security;
using asp_lesson_introduction.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace Tests.Unit;

public class AuthenticationServiceUnitTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    
    private readonly Mock<IUserRepository> _userRepository = new(MockBehavior.Strict);
    private readonly Mock<IPasswordHasher> _passwordHasher = new(MockBehavior.Strict);
    private readonly JwtConfiguration _jwtConfiguration = new()
    {
        Issuer = "sample-issuer",
        Audience = "sample-audience",
        SecretKey = "h8aGLru2JXSss4560Qb123urhldSHUJu",
        LifetimeMinutes = 15
    };
    private readonly AuthenticationService _authenticationService;

    public AuthenticationServiceUnitTests()
    {
        _authenticationService = new AuthenticationService(
            _userRepository.Object, Options.Create(_jwtConfiguration), _passwordHasher.Object
        );
    }
    
        [Fact]
    public async Task RegisterUser_NewUsername_HashesPasswordAndReturnsUserDto()
    {
        var dto = new UserRegisterDto("user", "password");
        const string passwordHash = "hash";
        var savedUser = new User
        {
            Id = 1,
            Username = dto.Username,
            PasswordHash = passwordHash,
            Role = UserRole.User 
        };

        _userRepository
            .Setup(repository => repository.ExistsByUsername(dto.Username, Ct))
            .ReturnsAsync(false);

        _passwordHasher
            .Setup(hasher => hasher.HashPassword(dto.Password))
            .Returns(passwordHash);

        _userRepository
            .Setup(repository => repository.Insert(It.Is<User>(user =>
                user.Username == dto.Username &&
                user.PasswordHash == passwordHash &&
                user.Role == UserRole.User), Ct))
            .ReturnsAsync(savedUser);

        var result = await _authenticationService.RegisterUser(dto, Ct);

        Assert.Equal(
            new UserDto(savedUser.Id, dto.Username, nameof(UserRole.User)),
            result);

        _userRepository.Verify(
            repository => repository.ExistsByUsername(dto.Username, Ct),
            Times.Once);

        _passwordHasher.Verify(
            hasher => hasher.HashPassword(dto.Password),
            Times.Once);

        _userRepository.Verify(
            repository => repository.Insert(It.IsAny<User>(), Ct),
            Times.Once);

        _userRepository.VerifyNoOtherCalls();
        _passwordHasher.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterUser_ExistingUsername_ThrowsConflictException()
    {
        var dto = new UserRegisterDto("alice", "password");
        _userRepository
            .Setup(repository => repository.ExistsByUsername(dto.Username, Ct))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _authenticationService.RegisterUser(dto, Ct));

        _userRepository.Verify(
            repository => repository.ExistsByUsername(dto.Username, Ct),
            Times.Once);

        _passwordHasher.Verify(
            hasher => hasher.HashPassword(It.IsAny<string>()),
            Times.Never);

        _userRepository.Verify(
            repository => repository.Insert(It.IsAny<User>(), Ct),
            Times.Never);

        _userRepository.VerifyNoOtherCalls();
        _passwordHasher.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AuthenticateUser_LoginMismatchThrows()
    {
        _userRepository
            .Setup(repository => repository.FindByUsername(It.IsAny<string>(), Ct))
            .ReturnsAsync((User?) null);

        await Assert.ThrowsAsync<AuthenticationException>(
            () => _authenticationService.AuthenticateUser(new UserLoginDto("", ""), Ct)
        );
    }

    [Fact]
    public async Task AuthenticateUser_PasswordMismatchThrows()
    {
        var user = new User
        {
            Id = 1,
            Username = "Alice",
            PasswordHash = "hash",
            Role = UserRole.User
        };
        
        _userRepository
            .Setup(repository => repository.FindByUsername(It.IsAny<string>(), Ct))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(false);
        
        await Assert.ThrowsAsync<AuthenticationException>(
            () => _authenticationService.AuthenticateUser(new UserLoginDto("", ""), Ct)
        );
    }

    [Fact]
    public async Task GenerateAccessToken_Success()
    {
        var user = new User
        {
            Id = 1,
            Username = "Alice",
            PasswordHash = "hash",
            Role = UserRole.User
        };
        
        _userRepository
            .Setup(repository => repository.FindByUsername(It.IsAny<string>(), Ct))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        
        var result = await _authenticationService.GenerateAccessToken(new UserLoginDto("", ""), Ct);

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(result.AccessToken, new TokenValidationParameters
        {
            ValidIssuer = _jwtConfiguration.Issuer,
            ValidAudience = _jwtConfiguration.Audience,
            IssuerSigningKey = _jwtConfiguration.SigningKey,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero
        }, out _);
        
        Assert.Equal(user.Id, int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!));
        Assert.Equal(user.Username, principal.FindFirstValue(ClaimTypes.Name)!);
        Assert.Equal(Enum.GetName(user.Role), principal.FindFirstValue(ClaimTypes.Role)!);
        Assert.InRange(
            result.ExpiresAt,
            DateTime.UtcNow.AddMinutes(_jwtConfiguration.LifetimeMinutes - 1),
            DateTime.UtcNow.AddMinutes(_jwtConfiguration.LifetimeMinutes + 1)
        );
    }

    [Fact]
    public async Task GenerateMvcAuthentication_Success()
    {
        var user = new User
        {
            Id = 1,
            Username = "Alice",
            PasswordHash = "hash",
            Role = UserRole.User
        };
        
        _userRepository
            .Setup(repository => repository.FindByUsername(It.IsAny<string>(), Ct))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        
        var principal = await _authenticationService.GenerateMvcAuthenticationPrincipal(new UserLoginDto("", ""), Ct);
        
        Assert.Equal(user.Id, int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!));
        Assert.Equal(user.Username, principal.FindFirstValue(ClaimTypes.Name)!);
        Assert.Equal(Enum.GetName(user.Role), principal.FindFirstValue(ClaimTypes.Role)!);
    }
}