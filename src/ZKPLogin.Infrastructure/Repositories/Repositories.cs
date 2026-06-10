using Microsoft.EntityFrameworkCore;
using ZKPLogin.Core.Models;
using ZKPLogin.Infrastructure.Data;

namespace ZKPLogin.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ZKPLoginContext _context;

    public UserRepository(ZKPLoginContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task CreateAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }
}

public class ZKPChallengeRepository : IZKPChallengeRepository
{
    private readonly ZKPLoginContext _context;

    public ZKPChallengeRepository(ZKPLoginContext context)
    {
        _context = context;
    }

    public async Task<ZKPChallenge> CreateAsync(ZKPChallenge challenge)
    {
        challenge.CreatedAt = DateTime.UtcNow;
        challenge.ExpiresAt = DateTime.UtcNow.AddMinutes(5); // 5 minute expiration
        _context.ZKPChallenges.Add(challenge);
        await _context.SaveChangesAsync();
        return challenge;
    }

    public async Task<ZKPChallenge?> GetByIdAsync(Guid id)
    {
        return await _context.ZKPChallenges.FindAsync(id);
    }

    public async Task<ZKPChallenge?> GetValidChallengeAsync(Guid userId, Guid challengeId)
    {
        return await _context.ZKPChallenges.FirstOrDefaultAsync(c =>
            c.Id == challengeId &&
            c.UserId == userId &&
            !c.IsUsed &&
            c.ExpiresAt > DateTime.UtcNow);
    }

    public async Task MarkAsUsedAsync(Guid challengeId)
    {
        var challenge = await _context.ZKPChallenges.FindAsync(challengeId);
        if (challenge != null)
        {
            challenge.IsUsed = true;
            _context.ZKPChallenges.Update(challenge);
            await _context.SaveChangesAsync();
        }
    }
}

public class ZKPProofRepository : IZKPProofRepository
{
    private readonly ZKPLoginContext _context;

    public ZKPProofRepository(ZKPLoginContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(ZKPProof proof)
    {
        proof.CreatedAt = DateTime.UtcNow;
        _context.ZKPProofs.Add(proof);
        await _context.SaveChangesAsync();
    }

    public async Task<ZKPProof?> GetByIdAsync(Guid id)
    {
        return await _context.ZKPProofs.FindAsync(id);
    }

    public async Task<IEnumerable<ZKPProof>> GetByUserIdAsync(Guid userId)
    {
        return await _context.ZKPProofs
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
