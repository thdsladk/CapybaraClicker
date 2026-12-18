using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 로그인과 데이터 저장을 어디에서 할지. PlayerDataManager도 이 값을 보고 저장소를 고른다.
    [SerializeField] private BackendType _backendType = BackendType.Server;

    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    public BackendType BackendType => _backendType;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    // 서버가 로그인할 때 준 토큰. 플레이어 데이터를 주고받을 때 누구인지 알린다. 로그인 전에는 null이다.
    public string AccessToken { get; private set; }

    public bool IsSignedIn => Email != null;


    protected override void OnAwake()
    {
        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 고른 방식에 맞는 인증 서비스를 만든다.
        _authService = _backendType switch
        {
            BackendType.Local => new LocalAuthService(),
            BackendType.Supabase => new SupabaseAuthService(),
            BackendType.Server => new ServerAuthService(),
            _ => throw new InvalidOperationException($"알 수 없는 BackendType입니다: {_backendType}")
        };
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 끝날 때까지 기다린다.
        var result = await _authService.LogIn(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }


        // 결과를 그대로 돌려준다.
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 인증 서비스에 가입을 맡기고 끝날 때까지 기다린다.
        var result = await _authService.Register(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        _authService.LogOut();

        // 들고 있던 이메일을 비운다.
        Email = null;
        AccessToken = null;
    }
}