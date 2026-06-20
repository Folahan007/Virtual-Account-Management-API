using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Virtual_Account_Management_API.Infrastructure.Database;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext context;
        private readonly IConfiguration configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }

        public async Task<ApiResponse<string>> Register(UserRequestModel request) //Use the controller to return the appropriate response type
        {
            var existingUser = await context.Users.AnyAsync(u => u.Username == request.Username);
            if (existingUser)
            {
                ApiResponse<string>.Failure("Username already exists");
            }

            var newUser = new User();
           
            newUser.Username = request.Username;
            newUser.PasswordHash = new PasswordHasher<User>().HashPassword(newUser, request.Password);
            newUser.IsEnabled = true;
            newUser.RoleId = 3;


            context.Users.Add(newUser);
            context.SaveChanges();
          
            return ApiResponse<string>.Success(newUser.Username, "User registered successfully");
        }
            
        public async Task<ApiResponse<TokenResponse>> Login(UserRequestModel request)
        {
            var user = context.Users.Include(x => x.Role).FirstOrDefault(x => x.Username == request.Username);
            if (user == null)
            {
                return ApiResponse<TokenResponse>.Failure("User not found", StatusCodes.Status404NotFound);
            }

            var passwordVerificationResult = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                return ApiResponse<TokenResponse>.Failure("Invalid Username or Password", StatusCodes.Status400BadRequest);
            }
             return ApiResponse<TokenResponse>.Success(await CreateLoginResponse(user), "Login successful");
        }

        public async Task<TokenResponse> CreateLoginResponse(User user)
        {
            var tokenResponse = new TokenResponse
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
            };
            return tokenResponse;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                //new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescription = new JwtSecurityToken(

                claims: claims,
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            //Converts the JwtSecurityToken object into the actual string:
            //What WriteToken does is it takes the JwtSecurityToken object and serializes it into a compact, URL-safe string representation of the token.
            //it encodes the token's header, payload, and signature into a single string that can be easily transmitted in HTTP headers or other communication channels.
            //Refer to POSVAS Local code base for more details
            return new JwtSecurityTokenHandler().WriteToken(tokenDescription);
        }

        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken; // so compiler is helping you wrap the string in a Task.FromResult() for you, making it easier to work with async/await patterns without needing to manually wrap the result in a Task.
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<ApiResponse<User>> ValidateRefreshTokenAsync(RefreshTokenRequestModel request)
        {
            var user = context.Users.FirstOrDefault(x => x.Id == request.id && x.RefreshToken == request.RefreshToken);
            if (user is null)
            {
               return  ApiResponse<User>.Failure("Validation failed");
            }

            if ( user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return ApiResponse<User>.Failure("Refresh Token has expired");
            }

            return ApiResponse<User>.Success(user, "Validation successful");
        }
        public async Task<ApiResponse<TokenResponse>> RefreshToken(RefreshTokenRequestModel request)
        {
            var validateToken = await ValidateRefreshTokenAsync(request);
            if (!validateToken.IsSuccess)
            {
                return ApiResponse<TokenResponse>.Failure(validateToken.Message);
            }
            return ApiResponse<TokenResponse>.Success(await CreateLoginResponse(validateToken.Data), "Successful");
        }
    }
}
