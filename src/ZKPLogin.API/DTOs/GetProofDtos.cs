namespace ZKPLogin.API.DTOs;

public class GetProofDtos
{
    public string Password { get; set; } = string.Empty;
    public string Challenge { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
}

public class GetProofResponse
{
    public string Message { get; set; } = string.Empty;
    public string Proof { get; set; } = string.Empty;
}
