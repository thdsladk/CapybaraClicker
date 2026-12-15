// 시나리오
// "처음 쓰는 이메일이면 가입하고, 이미 가입된 이메일이면 로그인한다"처럼 AccountManager의 가입과 로그인을 이어 쓰는 책임

using Cysharp.Threading.Tasks;

public class LogInOrRegisterUseCase
{
    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

    public bool CanExecute(string email, string password)
    {
        // 이메일과 비밀번호가 모두 명세를 지킬 때만 할 수 있다.
        return _emailSpecification.IsSatisfiedBy(email) && _passwordSpecification.IsSatisfiedBy(password);
    }

    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 두 글자를 Account로 묶는다(명세를 어기면 Account가 예외를 던지므로 CanExecute가 참일 때만 부른다).
        var account = new Account(email, password);

        // 먼저 가입을 해 본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        var result = await AccountManager.Instance.Register(account);
        if (result.FailReason != AuthFailReason.EmailAlreadyExists)
        {
            return result;
        }

        // 이미 가입된 이메일이면 같은 Account로 로그인한다.
        return await AccountManager.Instance.LogIn(account);
    }
}
