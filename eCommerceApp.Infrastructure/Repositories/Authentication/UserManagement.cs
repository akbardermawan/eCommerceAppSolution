using System.Security.Claims;
using eCommerceApp.Domain.Entities.Identity;
using eCommerceApp.Domain.Interfaces.Authentication;
using eCommerceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApp.Infrastructure.Repositories.Authentication
{

    public class UserManagement : IUserManagement
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IRoleManagement _roleManagement;
        private readonly AppDbContext _dbContext;

        public UserManagement(IRoleManagement roleManagement,UserManager<AppUser> userManager,AppDbContext dbContext)
        {
            _roleManagement = roleManagement;
            _userManager = userManager;
            _dbContext = dbContext;
        }
        public async Task<IdentityResult> CreateUser(AppUser user, string password)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email tidak boleh kosong.", nameof(user.Email));

            var existingUser = await GetUserByEmail(user.Email);
            if (existingUser != null)
                return IdentityResult.Failed(new IdentityError { Description = "Email sudah dipakai." });

            var result = await _userManager.CreateAsync(user, password);
            return result; // langsung balikin IdentityResult
        }

     

        public async Task<IEnumerable<AppUser>> GetAllUsers()
        {
            return await _userManager.Users.ToListAsync();
        }


        public async Task<AppUser?> GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email tidak boleh kosong.", nameof(email));

            return await _userManager.FindByEmailAsync(email); // akan return null kalau tidak ketemu
        }

        public async Task<AppUser> GetUserById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("ID tidak boleh kosong.", nameof(id));

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                throw new KeyNotFoundException($"User dengan ID '{id}' tidak ditemukan.");

            return user;
        }

        public async Task<List<Claim>> GetUserClaims(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email tidak boleh kosong.", nameof(email));

            var user = await GetUserByEmail(email);
            if (user == null)
                throw new KeyNotFoundException($"User dengan email '{email}' tidak ditemukan.");

            string? roleName = await _roleManagement.GetUserRole(user.Email!);

            var claims = new List<Claim>
            {
                new Claim("Fullname", user.Fullname ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, roleName ?? string.Empty)
            };

            return claims;
        }

        public async Task<bool> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email tidak boleh kosong.", nameof(email));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password tidak boleh kosong.", nameof(password));

            var userLogin = await GetUserByEmail(email);
            if (userLogin == null)
                return false; // user tidak ditemukan

            // cek password
            var isPasswordValid = await _userManager.CheckPasswordAsync(userLogin, password);
            if (!isPasswordValid)
                return false; // password salah

            // cek role
            string? roleName = await _roleManagement.GetUserRole(userLogin.Email!);
            if (string.IsNullOrWhiteSpace(roleName))
                return false; // user tidak punya role

            return true;
        }

      

        public async Task<int> RemoveUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email tidak boleh kosong.", nameof(email));

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return 0; // user tidak ditemukan

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded ? 1 : 0;
        }
    }
}
