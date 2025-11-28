using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class UserManager : IUserService
    {
        private readonly IRepositoryManager _manager;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public UserManager(IRepositoryManager manager, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
        {
            _manager = manager;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }
        public void CreateUser(User user, string password)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            _manager.User.AddUser(user);
            _manager.Save();
        }

        public string Login(string email, string password)
        {
            var user = GetUserByEmail(email);
            if (user == null || !ValidateUserPassword(user, password))
                throw new UnauthorizedAccessException("Invalid credentials");

            // JWT token oluştur
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        public User GetUserByEmail(string email)
        {
            return _manager.User.FindByCondition(u => u.Email == email, false).SingleOrDefault();
        }

        public void UpdateUser(User user)
        {
            _manager.User.UpdateUser(user);
            _manager.Save();
        }

        public bool ValidateUserPassword(User user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
