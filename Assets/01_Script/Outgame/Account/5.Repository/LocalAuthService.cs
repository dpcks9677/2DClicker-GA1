using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 가입한 계정을 PlayerPrefs에 저장해 가입·로그인·로그아웃을 처리하는 인증 서비스
public class LocalAuthService : IAuthService
{
    private const string PasswordKeyPrefix = "Account_Password_";
    private const string CurrentEmailKey = "Account_CurrentEmail";

    public UniTask<AuthResult> LogIn(Account account)
    {
        // 가입되지 않은 이메일이면 실패
        string passwordKey = GetPasswordKey(account.Email);
        if (!PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        // 저장된 해시와 입력한 비밀번호의 해시를 비교해 다르면 실패
        string savedHash = PlayerPrefs.GetString(passwordKey);
        if (savedHash != HashPassword(account))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        // 로그인한 이메일을 기록한다
        PlayerPrefs.SetString(CurrentEmailKey, account.Email);
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // 이미 가입된 이메일이면 실패
        string passwordKey = GetPasswordKey(account.Email);
        if (PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        // 비밀번호는 그대로 두지 않고 해시로 저장한다
        PlayerPrefs.SetString(passwordKey, HashPassword(account));

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public void LogOut()
    {
        // 로그인한 이메일 기록을 지운다
        PlayerPrefs.DeleteKey(CurrentEmailKey);
        PlayerPrefs.Save();
    }

    private string GetPasswordKey(string email)
    {
        // 예: Account_Password_user@example.com
        return PasswordKeyPrefix + email;
    }

    private string HashPassword(Account account)
    {
        // 이메일을 섞어(salt) 같은 비밀번호도 계정마다 다른 해시가 되게 한다
        byte[] bytes = Encoding.UTF8.GetBytes(account.Email + ":" + account.Password);

        // SHA256 해시를 문자열로 바꾼다
        using (SHA256 sha256 = SHA256.Create())
        {
            return Convert.ToBase64String(sha256.ComputeHash(bytes));
        }
    }
}
