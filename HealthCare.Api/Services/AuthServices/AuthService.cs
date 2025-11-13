using HealthCare.Api.DTOs.AuthDTOs;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HealthCare.Api.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IEmailService emailService,
            IConfiguration config,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _config = config;
            _unitOfWork = unitOfWork;
        }

        public async Task RegisterAsync(RegisterDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) throw new Exception("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                Role = dto.Role,
                IsApproved = dto.Role == "Client", // الممرضة تحتاج موافقة الأدمن
                IsEmailConfirmed = false,
                Address = dto.Address
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) throw new Exception(string.Join(", ", result.Errors));

            await _userManager.AddToRoleAsync(user, dto.Role);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmLink = $"{_config["AppSettings:FrontendUrl"]}/confirm-email?email={user.Email}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendEmailAsync(user.Email, "Confirm your email", $"Click here to confirm: {confirmLink}");
        }

        public async Task<TokenResponseDTO> LoginAsync(LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("Invalid credentials");
            if (!user.IsEmailConfirmed) throw new Exception("Email not confirmed");
            if (!user.IsApproved) throw new Exception("User not approved yet");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded) throw new Exception("Invalid credentials");

            return await GenerateJwtTokenAsync(user);
        }

        public async Task ConfirmEmailAsync(EmailConfirmationDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("User not found");

            var result = await _userManager.ConfirmEmailAsync(user, dto.Token);
            if (!result.Succeeded) throw new Exception("Email confirmation failed");
        }

        public async Task<TokenResponseDTO> RefreshTokenAsync(string refreshToken)
        {
            var tokenEntity = await _unitOfWork.Users.FindAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken && !t.IsRevoked));
            var user = tokenEntity.FirstOrDefault();
            if (user == null) throw new Exception("Invalid refresh token");

            return await GenerateJwtTokenAsync(user);
        }
        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var tokenEntity = await _unitOfWork.Users.FindAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken && !t.IsRevoked));
            var user = tokenEntity.FirstOrDefault();

            if (user == null) return; // لا يوجد خطأ، فقط تم تسجيل الخروج سابقًا أو التوكن غير صالح

            var token = user.RefreshTokens.First(t => t.Token == refreshToken);
            token.IsRevoked = true;

            await _unitOfWork.CommitAsync();
        }

        private async Task<TokenResponseDTO> GenerateJwtTokenAsync(User user)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["AccessTokenExpirationMinutes"])),
                signingCredentials: creds
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            var refreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),
                Expires = DateTime.UtcNow.AddDays(double.Parse(jwtSettings["RefreshTokenExpirationDays"])),
                UserId = user.Id,
                IsRevoked = false
            };

            user.RefreshTokens ??= new List<RefreshToken>();
            user.RefreshTokens.Add(refreshToken);
            await _unitOfWork.CommitAsync();

            return new TokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }
     
      
    }
}
