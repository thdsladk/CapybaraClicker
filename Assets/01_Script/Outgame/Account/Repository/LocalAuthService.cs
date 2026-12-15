using System;
using System.Security.Cryptography;
using Cysharp.Threading.Tasks;
using UnityEngine;

// PlayerPrefs에 계정을 저장해 가입·로그인·로그아웃을 처리하는 IAuthService 구현. 비밀번호는 그대로 두지 않고 소금(salt)을 섞어 PBKDF2로 여러 번 해시한 값으로 저장한다.
public class LocalAuthService : IAuthService
{
    private const string KeyPrefix = "Account_";
    private const string CurrentEmailKey = "Auth_CurrentEmail";
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int HashIterations = 100000;

    public UniTask<AuthResult> LogIn(Account account)
    {
        // 가입되지 않은 이메일이면 실패로 돌려준다.
        var hashKey = GetKey(account.Email, "Hash");
        if (!PlayerPrefs.HasKey(hashKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        // 저장된 소금으로 입력한 비밀번호를 해시해 저장된 해시와 비교한다.
        var salt = PlayerPrefs.GetString(GetKey(account.Email, "Salt"));
        if (Hash(salt, account.Password) != PlayerPrefs.GetString(hashKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        // 로그인한 이메일을 적어 두고 바로 디스크에 쓴다.
        PlayerPrefs.SetString(CurrentEmailKey, account.Email);
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // 이미 가입된 이메일이면 실패로 돌려준다.
        var hashKey = GetKey(account.Email, "Hash");
        if (PlayerPrefs.HasKey(hashKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        // 계정마다 다른 소금을 만든다.
        var saltBytes = new byte[SaltSize];
        using (var generator = RandomNumberGenerator.Create())
        {
            generator.GetBytes(saltBytes);
        }

        var salt = Convert.ToBase64String(saltBytes);

        // 소금과 비밀번호 해시를 저장하고 바로 디스크에 쓴다.
        PlayerPrefs.SetString(GetKey(account.Email, "Salt"), salt);
        PlayerPrefs.SetString(hashKey, Hash(salt, account.Password));
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public void LogOut()
    {
        // 로그인한 이메일 기록을 지우고 바로 디스크에 쓴다.
        PlayerPrefs.DeleteKey(CurrentEmailKey);
        PlayerPrefs.Save();
    }

    private static string GetKey(string email, string field)
    {
        // Account_이메일_Hash처럼 계정과 항목을 붙인 키를 만든다.
        return KeyPrefix + email + "_" + field;
    }

    private static string Hash(string salt, string password)
    {
        // 소금을 섞어 SHA-256으로 10만 번 되풀이해 해시한다. 느리게 만들어 무작위 대입을 어렵게 한다.
        using (var derive = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), HashIterations,
                   HashAlgorithmName.SHA256))
        {
            return Convert.ToBase64String(derive.GetBytes(HashSize));
        }
    }
}