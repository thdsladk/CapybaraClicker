public class AuthResult
{
    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReson)
    {
        IsSuccess = isSuccess;
        FailReason = failReson;
    }
}