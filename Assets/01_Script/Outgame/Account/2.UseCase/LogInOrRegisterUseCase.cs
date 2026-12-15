using Cysharp.Threading.Tasks;

// 이메일과 비밀번호로 가입을 해 보고, 이미 가입된 이메일이면 로그인하는 유스케이스 클래스.
public class LogInOrRegisterUseCase
{
    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 입력한 글자로 계정을 만든다.
        Account account = new Account(email, password);

        // 먼저 가입을 해 보고 답이 올 때까지 기다린다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = await AccountManager.Instance.Register(account);

        // 이미 가입된 이메일이면 같은 계정으로 로그인하고, 그 답을 기다린다.
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}
