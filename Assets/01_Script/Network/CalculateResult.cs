using System;

// 서버 계산 결과 JSON({"result":33})과 같은 모양의 받기용 클래스. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class CalculateResult
{
    public float result;
}
