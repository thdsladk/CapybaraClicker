// 비밀번호가 8~30자이고 영문과 숫자가 하나 이상씩 있는지 묻는 명세.
public sealed class PasswordSpecification : ISpecification<string>
{
    private const int MinLength = 8;
    private const int MaxLength = 30;

    public string ErrorMessage => $"비밀번호는 {MinLength}~{MaxLength}자이며 영문과 숫자가 하나 이상씩 있어야 합니다.";

    public bool IsSatisfiedBy(string candidate)
    {
        // 비어 있으면 예외 대신 틀렸다고 답한다.
        if (string.IsNullOrEmpty(candidate))
        {
            return false;
        }

        // 길이가 범위를 벗어나면 틀렸다고 답한다.
        if (candidate.Length < MinLength || candidate.Length > MaxLength)
        {
            return false;
        }

        // 영문과 숫자가 하나 이상씩 있는지 센다.
        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in candidate)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
            {
                hasLetter = true;
            }
            else if (c >= '0' && c <= '9')
            {
                hasDigit = true;
            }
        }

        // 영문과 숫자가 둘 다 있을 때만 맞다.
        return hasLetter && hasDigit;
    }
}
