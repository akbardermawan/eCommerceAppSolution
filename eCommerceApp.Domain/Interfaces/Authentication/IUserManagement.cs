using System.Security.Claims;
using eCommerceApp.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace eCommerceApp.Domain.Interfaces.Authentication
{
    public interface IUserManagement
    {
        Task<IdentityResult> CreateUser(AppUser user, string password);
        Task<bool> Login(string email, string password );
        Task<AppUser?> GetUserByEmail(string email);
        Task<AppUser> GetUserById(string id);
        Task<IEnumerable<AppUser>> GetAllUsers();
        Task<int> RemoveUserByEmail(string email);
        Task<List<Claim>> GetUserClaims(string email);
    }

}
