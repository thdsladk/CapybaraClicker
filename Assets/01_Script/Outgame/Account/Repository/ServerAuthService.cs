using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버에 가입·로그인을 요청하는 IAuthService 구현. 계정과 비밀번호 확인은 서버가 하고, 여기서는 응답의 상태 코드를 AuthResult로 바꾼다.
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LoginPath = "/auth/login";

    // 서버가 보내는 상태 코드. 가입은 이미 있는 이메일이면 400, 로그인은 계정이 없거나 비밀번호가 틀리면 401이다.
    private const long EmailAlreadyExistsCode = 400;
    private const long WrongPasswordCode = 401;

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 1. 계정을 JSON으로 바꿔 로그인을 요청하고 응답을 기다린다.
        string json = JsonUtility.ToJson(new AccountRequestDTO(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync(LoginPath, json);

        // 2. 성공했으면 서버가 준 이메일과 토큰을 담아 로그인 성공으로 돌려준다.
        if (response.IsSuccess)
        {
            return CreateSuccessResult(response);
        }

        // 3. 서버에 닿지 못했으면 연결할 수 없다고 알린다.
        if (response.IsUnreachable)
        {
            return new AuthResult(false, AuthFailReason.ServerUnreachable);
        }

        // 4. 401이면 비밀번호가 틀린 것으로 본다. 서버는 계정이 없을 때도 401을 주지만, 로그인은 가입에서 이미 있는 이메일임을 확인한 뒤에만 부른다.
        if (response.StatusCode == WrongPasswordCode)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        // 5. 그 밖의 오류는 이유 없이 실패로 돌려준다. 실패 응답은 본문이 비어 있을 수 있어 읽지 않는다. 자세한 이유는 ServerApi가 Console에 남긴다.
        return new AuthResult(false, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 1. 계정을 JSON으로 바꿔 가입을 요청하고 응답을 기다린다.
        string json = JsonUtility.ToJson(new AccountRequestDTO(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync(RegisterPath, json);

        // 2. 성공했으면 서버가 준 이메일과 토큰을 담아 가입 성공으로 돌려준다.
        if (response.IsSuccess)
        {
            return CreateSuccessResult(response);
        }

        // 3. 서버에 닿지 못했으면 연결할 수 없다고 알린다.
        if (response.IsUnreachable)
        {
            return new AuthResult(false, AuthFailReason.ServerUnreachable);
        }

        // 4. 400이면 이미 가입된 이메일이다.
        if (response.StatusCode == EmailAlreadyExistsCode)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        // 5. 그 밖의 오류는 이유 없이 실패로 돌려준다. 실패 응답은 본문이 비어 있을 수 있어 읽지 않는다. 자세한 이유는 ServerApi가 Console에 남긴다.
        return new AuthResult(false, null);
    }

    private static AuthResult CreateSuccessResult(ServerResponse response)
    {
        // 성공 응답의 {"email":..., "access_token":...}을 읽는다. 토큰이 없으면 데이터를 불러올 수 없으므로 실패로 본다.
        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
        if (loginResponse == null || string.IsNullOrEmpty(loginResponse.access_token))
        {
            Debug.LogError($"서버의 로그인 응답에 토큰이 없습니다: {response.Body}");
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public void LogOut()
    {
        // 서버에 로그아웃 API가 없고 로그인 상태를 기기에 따로 적어 두지 않으므로 할 일이 없다. 이메일은 AccountManager가 비운다.
    }
}