using System.Security.Claims;

namespace eCommerceApp.Domain.Interfaces.Authentication
{
    public interface ITokenManagement
    {
        // Menghasilkan JWT token berdasarkan klaim
        string GenerateToken(List<Claim> claims);

        // Mengambil token JWT yang sedang aktif (jika ada mekanisme penyimpanan)
        string GetToken();

        // Mengambil refresh token untuk user tertentu
        Task<string> GetRefreshToken();

        // Mengekstrak klaim user dari token
        List<Claim> GetUserClaimsFromToken(string token);

        // Validasi refresh token
        Task<bool> ValidateRefreshToken(string refreshToken);

        // Mendapatkan UserId dari refresh token
        Task<string> GetUserIdByRefreshToken(string refreshToken);

        // Menyimpan refresh token baru
        Task<int> AddRefreshToken(string userId, string refreshToken);

        // Menghapus refresh token
        Task<int> RemoveRefreshToken(string refreshToken);

        // Update refresh token untuk user tertentu
        Task<int> UpdateRefreshToken(string userId, string refreshToken);
    }

}
