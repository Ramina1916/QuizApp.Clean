using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace QuizApp.Infrastructure.DI;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        // Validate whether the required configuration values are present and not empty
        var secret = configuration["JwtSettings:Secret"];
        var issuer = configuration["JwtSettings:Issuer"];
        var audience = configuration["JwtSettings:Audience"];

        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Secret' is missing or empty.");
        if (string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Issuer' is missing.");
        if (string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Audience' is missing.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,       
                    ValidAudience = audience,   
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)) 
                };
                options.IncludeErrorDetails = true;


                
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["QuizApp.Auth"];
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        if (context.Request.Headers.Accept.ToString().Contains("text/html"))
                        {
                            context.HandleResponse();
                            var returnUrl = context.Request.Path + context.Request.QueryString;
                            context.Response.Redirect($"/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}");
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }
}