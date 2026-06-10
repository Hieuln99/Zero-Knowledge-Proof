namespace ZKPLogin.Core.Models;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    // ZKP Commitment: H = hash(password || salt)
    // This stores the hash of password instead of actual password
    public string PasswordCommitment { get; set; } = string.Empty;
    
    // Salt used for commitment generation
    public string Salt { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;
}
