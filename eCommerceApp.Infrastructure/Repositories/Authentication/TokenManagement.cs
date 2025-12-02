using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using eCommerceApp.Domain.Entities.Identity;
using eCommerceApp.Domain.Interfaces.Authentication;
using eCommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace eCommerceApp.Infrastructure.Repositories.Authentication
{
    public class TokenManagement : ITokenManagement
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public TokenManagement (AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<int> AddRefreshToken(string userId, string refreshToken)
        {
            var token = new RefreshToken
            {
                UserId = userId,
                Token = refreshToken,
                ExpiryDate = DateTime.UtcNow.AddDays(7), // refresh token valid 7 hari
                IsRevoked = false
            };

            await _context.RefreshToken.AddAsync(token);
            return await _context.SaveChangesAsync();
        }

        public string GenerateToken(List<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddHours(2);
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience:_configuration["JWT:Audience"],
                claims:claims,
                expires: expiration,
                signingCredentials: cred
                ); 
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<string> GetRefreshToken()
        {
            // generate random secure token 64 byte
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            // ubah ke base64 string (cukup aman untuk disimpan/ditransmisikan)
            var refreshToken = Convert.ToBase64String(randomNumber);

            // return sebagai Task<string>
            return await Task.FromResult(refreshToken);
        }

        public string GetToken()
        {
            const int byteSize = 64;
            byte[] randomBytes = new byte[byteSize];
            using(RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return Convert.ToBase64String(randomBytes);
        }

        public List<Claim> GetUserClaimsFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var jwtToken = tokenHandler.ReadJwtToken(token);
                return jwtToken.Claims.ToList();
            }
            catch (Exception)
            {
                // Kalau token invalid atau corrupt, return list kosong
                return new List<Claim>();
            }
        }

        public async Task<string> GetUserIdByRefreshToken(string refreshToken)
        {
            var token = await _context.RefreshToken.FirstOrDefaultAsync(t => t.Token == refreshToken && !t.IsRevoked);
            if (token == null || token.UserId == null)
                throw new InvalidOperationException("Refresh token not found or invalid.");

            return token.UserId;
        }

        public async Task<int> RemoveRefreshToken(string refreshToken)
        {
            var token = await _context.RefreshToken.FirstOrDefaultAsync(t => t.Token == refreshToken);
            if (token == null) return -1;

            _context.RefreshToken.Remove(token);
            return await _context.SaveChangesAsync();
        }
           
        

        public async Task<int> UpdateRefreshToken(string userId, string newRefreshToken)
        {
            var token = await _context.RefreshToken.FirstOrDefaultAsync(t => t.UserId == userId && !t.IsRevoked);
            if (token == null) return -1;

            token.Token = newRefreshToken;
            token.ExpiryDate = DateTime.UtcNow.AddDays(7);
            token.IsRevoked = false;

            _context.RefreshToken.Update(token);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> ValidateRefreshToken(string refreshToken)
        {
            var token = await _context.RefreshToken.FirstOrDefaultAsync(t => t.Token == refreshToken);

            if (token == null || token.IsRevoked) return false;
            if (token.ExpiryDate < DateTime.UtcNow) return false; // expired

            return true;
        }
    }
}
