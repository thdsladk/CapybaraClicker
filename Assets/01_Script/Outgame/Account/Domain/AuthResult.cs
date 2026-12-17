public class AuthResult
{
    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }

    public string Email { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReson, string email = null, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReson;
        Email = email;
        AccessToken = accessToken;
    }
}