using Microsoft.AspNetCore.Mvc;
using ZKPLogin.API.DTOs;
using ZKPLogin.Infrastructure.Services;

namespace ZKPLogin.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message, userId) = await _authService.RegisterAsync(
            request.Username,
            request.Email,
            request.Password);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new RegisterResponse
        {
            UserId = userId!.Value,
            Username = request.Username,
            Message = message
        });
    }

    [HttpPost("challenge")]
    [ProducesResponseType(typeof(ChallengeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChallengeResponse>> RequestChallenge([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return BadRequest(new { message = "Username is required" });
        }

        var (success, message, challengeId, challenge, salt) = await _authService.RequestChallengeAsync(request.Username);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new ChallengeResponse
        {
            ChallengeId = challengeId!.Value,
            Challenge = challenge,
            Salt = salt,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5)
        });
    }

    [HttpPost("get-proof")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegisterResponse>> GetProof([FromBody] GetProofDtos request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message, proof) = await _authService.GenProof(
            request.Password,
            request.Challenge,
            request.Salt);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new GetProofResponse
        {
            Proof = proof,
            Message = message
        });
    }

    [HttpPost("verify-proof")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthenticationResponse>> VerifyProof([FromBody] ProofSubmissionRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message, token) = await _authService.VerifyProofAsync(
            request.Username,
            request.ChallengeId,
            request.Proof);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new AuthenticationResponse
        {
            Success = true,
            Token = token,
            Message = message
        });
    }

}
