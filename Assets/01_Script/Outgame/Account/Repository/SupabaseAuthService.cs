using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using Supabase.Gotrue.SignUp;
using UnityEngine;

// 게임 서버를 거치지 않고 Supabase에 바로 가입·로그인을 요청하는 IAuthService 구현. SDK의 결과와 예외를 AuthResult로 바꾼다.
public class SupabaseAuthService : IAuthService
{
    // 마지막 로그아웃 요청. 늦게 끝난 로그아웃이 새 세션을 지우지 않도록, 가입과 로그인은 이것이 끝난 뒤에 한다.
    private Task _logOutTask = Task.CompletedTask;

    public async UniTask<AuthResult> LogIn(Account account)
    {
        try
        {
            // 1. 앞선 로그아웃이 끝나기를 기다렸다가 로그인을 요청한다.
            await _logOutTask;
            Session session = await SupabaseManager.Instance.Client.Auth.SignInWithPassword(account.Email, account.Password);

            // 2. 세션을 AuthResult로 바꿔 돌려준다.
            return CreateResult(session);
        }
        catch (Exception exception)
        {
            // 3. 비밀번호가 틀린 것으로 본다. Supabase는 계정이 없을 때도 같은 이유를 주지만, 로그인은 가입에서 이미 있는 이메일임을 확인한 뒤에만 부른다.
            if (exception is GotrueException { Reason: FailureHint.Reason.UserBadLogin })
            {
                return new AuthResult(false, AuthFailReason.WrongPassword);
            }

            // 4. Supabase에 닿지 못했으면 연결할 수 없다고 알린다.
            if (exception is GotrueException { Reason: FailureHint.Reason.Offline })
            {
                Debug.LogError($"Supabase에 연결할 수 없습니다: {exception.Message}");
                return new AuthResult(false, AuthFailReason.ServerUnreachable);
            }

            // 5. 그 밖의 오류는 Console에 남기고 이유 없이 실패로 돌려준다.
            Debug.LogError($"Supabase 로그인에 실패했습니다: {exception.Message}");
            return new AuthResult(false, null);
        }
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        try
        {
            // 1. 앞선 로그아웃이 끝나기를 기다렸다가 가입을 요청한다.
            await _logOutTask;
            SignUpState state = await SupabaseManager.Instance.Client.Auth.SignUpAsync(Constants.SignUpType.Email, account.Email, account.Password);

            // 2. 세션을 AuthResult로 바꿔 돌려준다.
            return CreateResult(state.Session);
        }
        catch (Exception exception)
        {
            // 3. 이미 가입된 이메일이다.
            if (exception is GotrueException { Reason: FailureHint.Reason.UserAlreadyRegistered })
            {
                return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
            }

            // 4. Supabase에 닿지 못했으면 연결할 수 없다고 알린다.
            if (exception is GotrueException { Reason: FailureHint.Reason.Offline })
            {
                Debug.LogError($"Supabase에 연결할 수 없습니다: {exception.Message}");
                return new AuthResult(false, AuthFailReason.ServerUnreachable);
            }

            // 5. 그 밖의 오류는 Console에 남기고 이유 없이 실패로 돌려준다.
            Debug.LogError($"Supabase 가입에 실패했습니다: {exception.Message}");
            return new AuthResult(false, null);
        }
    }

    public void LogOut()
    {
        // 화면은 기다리지 않고 넘어가고, 다음 가입이나 로그인이 이 요청을 기다린다.
        _logOutTask = LogOutAsync();
    }

    private async Task LogOutAsync()
    {
        try
        {
            // 이 기기의 세션만 끝낸다. 서버에 닿지 못해도 기기에 있는 세션은 지워진다.
            await SupabaseManager.Instance.Client.Auth.SignOut(Constants.SignOutScope.Local);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Supabase 로그아웃을 서버에 알리지 못했습니다: {exception.Message}");
        }
    }

    private static AuthResult CreateResult(Session session)
    {
        // Supabase에서 이메일 인증이 켜져 있으면 가입해도 세션이 오지 않는다. 세션이 없으면 데이터를 불러올 수 없으므로 실패로 본다.
        if (session == null || string.IsNullOrEmpty(session.AccessToken))
        {
            Debug.LogError("Supabase가 로그인 세션을 주지 않았습니다. 이메일 인증이 켜져 있는지 확인해 주세요.");
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null, session.User.Email, session.AccessToken);
    }
}
