using System;

// 로그인 응답 JSON을 읽는 클래스. JsonUtility는 이름으로 짝을 맞추므로 필드 이름이 응답의 키와 같아야 한다.
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
