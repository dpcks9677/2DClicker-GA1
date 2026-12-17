using Cysharp.Threading.Tasks;
using UnityEngine;

// 가입과 로그인을 게임 API 서버에 맡기는 인증 서비스.
public class ServerAuthService : IAuthService
{
    private const string LogInPath = "/auth/login";
    private const string RegisterPath = "/auth/register";

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 로그인 주소로 계정을 보내고 서버의 답을 기다린다.
        ServerResponse response = await PostAccount(LogInPath, account);

        // 200번대면 응답에서 이메일과 토큰을 읽는다. 하나라도 없으면 로그인 실패다.
        if (response.IsSuccess)
        {
            LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);
            if (login == null || string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.access_token))
            {
                return new AuthResult(false, null);
            }

            return new AuthResult(true, null, login.email, login.access_token);
        }

        // 서버는 비밀번호가 틀리면 401을 준다. 가입을 먼저 해 보고 로그인하므로 없는 계정인 경우는 없다.
        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        // 서버가 꺼져 있는 등 그 밖의 실패는 이유를 정하지 않는다. 화면은 「로그인에 실패했습니다.」를 보인다.
        return new AuthResult(false, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 가입 주소로 계정을 보내고 서버의 답을 기다린다.
        ServerResponse response = await PostAccount(RegisterPath, account);

        // 200번대면 가입 성공이다. 토큰은 로그인할 때만 발급되므로 바로 로그인까지 한다.
        if (response.IsSuccess)
        {
            return await LogIn(account);
        }

        // 서버는 이미 있는 이메일이면 400을 준다. 이 이유를 받아야 유스케이스가 이어서 로그인한다.
        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 실패는 이유를 정하지 않는다.
        return new AuthResult(false, null);
    }

    public void LogOut()
    {
        // 서버는 로그인 상태를 기억하지 않아 로그아웃 주소가 없다. 그래서 할 일이 없다.
    }

    // 가입과 로그인이 똑같이 하는 「계정을 JSON으로 바꿔 보내기」를 한곳에 모은다.
    private UniTask<ServerResponse> PostAccount(string path, Account account)
    {
        // 서버가 읽는 이름(email, password)을 가진 객체에 옮겨 담아 JSON 글자로 바꾼다.
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        string json = JsonUtility.ToJson(request);

        // 기다림은 부른 쪽의 await가 맡으므로 작업을 그대로 돌려준다.
        return ServerApi.PostAsync(path, json);
    }
}
