using ZKPLogin.Core.Models;

namespace ZKPLogin.Infrastructure.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
    Task<bool> ExistsAsync(string username);
}

public interface IZKPChallengeRepository
{
    Task<ZKPChallenge> CreateAsync(ZKPChallenge challenge);
    Task<ZKPChallenge?> GetByIdAsync(Guid id);
    Task<ZKPChallenge?> GetValidChallengeAsync(Guid userId, Guid challengeId);
    Task MarkAsUsedAsync(Guid challengeId);
}

public interface IZKPProofRepository
{
    Task CreateAsync(ZKPProof proof);
    Task<ZKPProof?> GetByIdAsync(Guid id);
    Task<IEnumerable<ZKPProof>> GetByUserIdAsync(Guid userId);
}
