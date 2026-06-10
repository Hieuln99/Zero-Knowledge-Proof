using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ZKPLogin.Core.Models;
using ZKPLogin.Core.Services;
using ZKPLogin.Infrastructure.Repositories;

namespace ZKPLogin.Infrastructure.Services;

public interface IAuthenticationService
{
    Task<(bool success, string message, Guid? userId)> RegisterAsync(string username, string email, string password);
    Task<(bool success, string message, string proof)> GenProof(string password, string challenge, string salt);
    Task<(bool success, string message, Guid? challengeId, string? challenge, string? salt)> RequestChallengeAsync(string username);
    Task<(bool success, string message, string? token)> VerifyProofAsync(string username, Guid challengeId, string proof);
    string GenerateJwtToken(Guid userId, string username);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IZKPChallengeRepository _challengeRepository;
    private readonly IZKPProofRepository _proofRepository;
    private readonly IZKPService _zkpService;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;

    public AuthenticationService(
        IUserRepository userRepository,
        IZKPChallengeRepository challengeRepository,
        IZKPProofRepository proofRepository,
        IZKPService zkpService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _challengeRepository = challengeRepository;
        _proofRepository = proofRepository;
        _zkpService = zkpService;
        _jwtSecret = configuration["JwtSettings:Secret"] ?? throw new InvalidOperationException("JWT secret not configured");
        _jwtIssuer = configuration["JwtSettings:Issuer"] ?? "ZKPLogin";
        _jwtAudience = configuration["JwtSettings:Audience"] ?? "ZKPLoginAPI";
    }

    public async Task<(bool success, string message, Guid? userId)> RegisterAsync(string username, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Username, email, and password are required", null);
        }

        if (await _userRepository.ExistsAsync(username))
        {
            return (false, "Username already exists", null);
        }

        var (commitment, salt) = _zkpService.GenerateCommitment(password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordCommitment = commitment,
            Salt = salt,
            IsActive = true
        };

        await _userRepository.CreateAsync(user);
        return (true, "Registration successful", user.Id);
    }

    public async Task<(bool success, string message, Guid? challengeId, string? challenge, string? salt)> RequestChallengeAsync(string username)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null)
        {
            return (false, "User not found", null, null, null);
        }

        if (!user.IsActive)
        {
            return (false, "User account is inactive", null, null, null);
        }

        var challenge = _zkpService.GenerateChallenge();
        var zkpChallenge = new ZKPChallenge
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            ChallengeValue = challenge,
            IsUsed = false
        };

        await _challengeRepository.CreateAsync(zkpChallenge);
        return (true, "Challenge generated", zkpChallenge.Id, challenge, user.Salt);
    }

    public async Task<(bool success, string message, string? token)> VerifyProofAsync(string username,Guid challengeId, string proof)
    {
        if (string.IsNullOrWhiteSpace(proof))
        {
            return (false, "Proof is required", null);
        }

        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null)
        {
            return (false, "User not found", null);
        }

        var challenge = await _challengeRepository.GetValidChallengeAsync(user.Id, challengeId);
        if (challenge == null)
        {
            return (false, "Invalid or expired challenge", null);
        }

        // Verify the ZKP proof
        var isValid = _zkpService.VerifyProof(user.PasswordCommitment, challenge.ChallengeValue, proof);
        
        var zkpProof = new ZKPProof
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            ChallengeId = challengeId,
            ProofValue = proof,
            IsValid = isValid
        };

        await _proofRepository.CreateAsync(zkpProof);

        if (!isValid)
        {
            return (false, "Proof verification failed", null);
        }

        // Mark challenge as used
        await _challengeRepository.MarkAsUsedAsync(challengeId);

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        // Generate JWT token
        var token = GenerateJwtToken(user.Id, user.Username);
        return (true, "Authentication successful", token);
    }

    public string GenerateJwtToken(Guid userId, string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim("sub", userId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<(bool success, string message, string proof)> GenProof(string password, string challenge, string salt)
    {
        try
        {
            string input = password + challenge + salt;

            using var sha256 = SHA256.Create();

            byte[] hashBytes = sha256.ComputeHash(
                Encoding.UTF8.GetBytes(input));

            string proof = Convert.ToHexString(hashBytes)
                .ToLowerInvariant();

            return (true, "Genarate proof success", proof);
        }
        catch(Exception ex)
        {
            return (true, ex.Message, null);
        }
    }
}
