namespace ZKPLogin.API.DTOs;

// Step 1: Request challenge for login
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
}

public class ChallengeResponse
{
    public Guid ChallengeId { get; set; }
    public string Challenge { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

// Step 2: Submit ZKP proof
public class ProofSubmissionRequest
{
    public Guid ChallengeId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Proof { get; set; } = string.Empty;
}

public class AuthenticationResponse
{
    public bool Success { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
