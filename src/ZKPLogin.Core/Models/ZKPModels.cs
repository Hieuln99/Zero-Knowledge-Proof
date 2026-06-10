namespace ZKPLogin.Core.Models;

// ZKP Challenge: random value sent to client for proof
public class ZKPChallenge
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string ChallengeValue { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
}

// ZKP Proof: client's response to the challenge
public class ZKPProof
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ChallengeId { get; set; }
    public string ProofValue { get; set; } = string.Empty;
    public bool IsValid { get; set; }
    public DateTime CreatedAt { get; set; }
}
