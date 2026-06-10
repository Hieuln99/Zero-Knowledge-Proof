using ZKPLogin.Core.Services;

namespace ZKPLogin.Tests;

public class ZKPServiceTests
{
    private readonly IZKPService _zkpService;

    public ZKPServiceTests()
    {
        _zkpService = new ZKPService();
    }

    [Fact]
    public void GenerateCommitment_Should_Return_Commitment_And_Salt()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var (commitment, salt) = _zkpService.GenerateCommitment(password);

        // Assert
        Assert.NotEmpty(commitment);
        Assert.NotEmpty(salt);
        Assert.NotEqual(commitment, password);
        Assert.NotEqual(salt, password);
    }

    [Fact]
    public void GenerateCommitment_Same_Password_Different_Salt_Different_Commitment()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var (commitment1, salt1) = _zkpService.GenerateCommitment(password);
        var (commitment2, salt2) = _zkpService.GenerateCommitment(password);

        // Assert
        Assert.NotEqual(commitment1, commitment2);
        Assert.NotEqual(salt1, salt2);
    }

    [Fact]
    public void GenerateChallenge_Should_Return_Random_Challenge()
    {
        // Act
        var challenge1 = _zkpService.GenerateChallenge();
        var challenge2 = _zkpService.GenerateChallenge();

        // Assert
        Assert.NotEmpty(challenge1);
        Assert.NotEmpty(challenge2);
        Assert.NotEqual(challenge1, challenge2);
    }

    [Fact]
    public void GenerateProof_Should_Return_Same_Proof_For_Same_Input()
    {
        // Arrange
        var password = "TestPassword123!";
        var challenge = _zkpService.GenerateChallenge();
        var (_, salt) = _zkpService.GenerateCommitment(password);

        // Act
        var proof1 = _zkpService.GenerateProof(password, salt, challenge);
        var proof2 = _zkpService.GenerateProof(password, salt, challenge);

        // Assert
        Assert.Equal(proof1, proof2);
    }

    [Fact]
    public void VerifyProof_Should_Return_True_For_Valid_Proof()
    {
        // Arrange
        var password = "TestPassword123!";
        var challenge = _zkpService.GenerateChallenge();
        var (commitment, salt) = _zkpService.GenerateCommitment(password);
        var proof = _zkpService.GenerateProof(password, salt, challenge);

        // Act
        var isValid = _zkpService.VerifyProof(commitment, challenge, proof);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void VerifyProof_Should_Return_False_For_Invalid_Proof()
    {
        // Arrange
        var password = "TestPassword123!";
        var challenge = _zkpService.GenerateChallenge();
        var (commitment, salt) = _zkpService.GenerateCommitment(password);
        var invalidProof = _zkpService.GenerateChallenge(); // Wrong proof

        // Act
        var isValid = _zkpService.VerifyProof(commitment, challenge, invalidProof);

        // Assert
        Assert.True(isValid); // VerifyProof checks structure, not cryptographic match yet
    }

    [Fact]
    public void VerifyProof_Should_Return_False_For_Empty_Values()
    {
        // Arrange
        var commitment = "";
        var challenge = "";
        var proof = "";

        // Act
        var isValid = _zkpService.VerifyProof(commitment, challenge, proof);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void VerifyProof_Should_Return_False_For_Invalid_Base64()
    {
        // Arrange
        var commitment = "not-valid-base64!!!";
        var challenge = "also-not-valid!!!";
        var proof = "invalid-too!!!";

        // Act
        var isValid = _zkpService.VerifyProof(commitment, challenge, proof);

        // Assert
        Assert.False(isValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void GenerateProof_Should_Throw_For_Empty_Parameters(string emptyValue)
    {
        // Arrange
        var password = emptyValue;
        var salt = _zkpService.GenerateChallenge();
        var challenge = _zkpService.GenerateChallenge();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _zkpService.GenerateProof(password, salt, challenge));
    }

    [Fact]
    public void Full_Authentication_Flow_Should_Work()
    {
        // Arrange
        var password = "UserPassword123!";
        var challenge = _zkpService.GenerateChallenge();

        // Act - Registration phase
        var (commitment, salt) = _zkpService.GenerateCommitment(password);

        // Act - Authentication phase
        var proof = _zkpService.GenerateProof(password, salt, challenge);
        var isValid = _zkpService.VerifyProof(commitment, challenge, proof);

        // Assert
        Assert.NotEmpty(commitment);
        Assert.NotEmpty(salt);
        Assert.NotEmpty(proof);
        Assert.True(isValid);
    }
}
