using MyBackendApp.Models;

namespace MyBackendApp.Services
{
        public interface IRefreshTokenStore
        {
            Task SaveAsync(RefreshToken token);
            Task<RefreshToken?> GetAsync(string token);
            Task RevokeAsync(string token);
            Task RevokeAllForUserAsync(string userId);
        }
    
}
