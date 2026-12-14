using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // явное включение валидации издателя токена
        ValidateIssuer = true,
        // установка корректного издателя токена
        ValidIssuer = builder.Configuration["JWT:Issuer"]!,
        
        // явное включение валидации пользователя токена
        ValidateAudience = true,
        // явное включение валидации пользователя токена
        ValidAudience = builder.Configuration["JWT:Audience"]!,
        
        // явно включение валидации времени жизни токена
        ValidateLifetime = true,
        
        // явно включение валидации подписи токена
        ValidateIssuerSigningKey = true,
        // установка ключа шифрования для формирования подписи токена
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
        
        // обнуление погрешности при проверке времени истечения токена
        // ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "OnlyAdmin",
        policy => policy.RequireAuthenticatedUser().RequireClaim(ClaimTypes.Role, "ADMIN")
    );
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/login/{username}", (string username, [FromQuery] string role) =>
{
    List<Claim> claims =
    [
        new(ClaimTypes.Name, username),
        new(ClaimTypes.Role, role)
    ];
    var jwt = new JwtSecurityToken(
        // установка издателя токена (важно для проверки, если включили ValidateIssuer)
        issuer: app.Configuration["JWT:Issuer"]!,
        // установка пользователя токена (важно для проверки, если включили ValidateAudience)
        audience: app.Configuration["JWT:Audience"]!,
        // установка claim'ов для токена (пользователя, кому принадлежит токен)
        claims: claims,
        // время, когда токен станет просроченным
        expires: DateTime.UtcNow.AddSeconds(10),
        // ключ для создания подписи токена (3-го сегмента)
        signingCredentials: new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
            SecurityAlgorithms.HmacSha256
        )
    );
    // формирование строкового токена на основе объекта JwtSecurityToken
    var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);
    
    return encodedJwt;
});

app.MapGet("/profile", [Authorize(Policy = "OnlyAdmin")] (HttpContext context) =>
{
    var user = context.User;
    
    var claims = string.Join(
        Environment.NewLine,
        user.Claims.Select(claim => $"{claim.Type}: {claim.Value}")
    );

    return claims;
});

app.Run();