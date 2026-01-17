using MyBackendApp.Models;
using MyBackendApp.Services;
using System.Collections.Concurrent;

namespace MyBackendApp.Services
{
    public class InMemoryRefreshTokenStore : IRefreshTokenStore
    {
        private readonly ConcurrentDictionary<string, RefreshToken> _tokens = new();

        public Task SaveAsync(RefreshToken token)
        {
            _tokens[token.Token] = token;
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetAsync(string token)
        {
            _tokens.TryGetValue(token, out var rt);
            return Task.FromResult(rt);
        }

        public Task RevokeAsync(string token)
        {
            if (_tokens.TryGetValue(token, out var rt))
            {
                rt.IsRevoked = true;
            }
            return Task.CompletedTask;
        }

        public Task RevokeAllForUserAsync(string userId)
        {
            foreach (var kvp in _tokens)
            {
                if (kvp.Value.UserId == userId)
                {
                    kvp.Value.IsRevoked = true;
                }
            }
            return Task.CompletedTask;
        }
    }
}
