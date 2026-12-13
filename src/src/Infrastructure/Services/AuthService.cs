using Microsoft.AspNetCore.Identity;
using QuizApp.Application.DTOs.Auth;
using QuizApp.Application.Interfaces.Auth;
using QuizApp.Infrastructure.Identity;
using System.Security.Claims;

namespace QuizApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResult> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null)
            {
                return AuthResult.Failed("Invalid email or password.");
            }

            var signIn = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

            if (signIn.IsLockedOut)
                return AuthResult.LockedOut();


            if (!signIn.Succeeded)
                return AuthResult.Failed("Invalid email or password.");

            return AuthResult.Success(GenerateToken(user));
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Email,    
                Email = dto.Email,
                Name = dto.Name,
                LockoutEnabled = true

            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                return AuthResult.Failed(result.Errors.Select(e => e.Description).ToArray());
            }

            var token = GenerateToken(user);

            return AuthResult.Success(token);
        }

        private string GenerateToken(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Name, user.Name)


            };

            return _jwtTokenGenerator.GenerateToken(claims);
        }
    }
}