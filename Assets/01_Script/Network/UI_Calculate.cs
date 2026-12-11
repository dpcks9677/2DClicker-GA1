using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

// 입력창의 두 수와 버튼이 고른 연산을 서버로 보내고, 받은 결과를 텍스트로 보여주는 계산기 UI
public class UI_Calculate : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "10.20.0.19:8000";
    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private TMP_Text _resultText;

    // 버튼의 OnClick에서 add, sub, mul, div 중 하나를 넘겨 호출한다
    public void Calculate(string operation)
    {
        StartCoroutine(GetResult(operation));
    }

    private IEnumerator GetResult(string operation)
    {
        // 입력이 정수가 아니면 요청하지 않고 안내만 보여준다
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "숫자 두 개를 정수로 입력하세요";
            yield break;
        }

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/calculate/{operation}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 화면에 보여주고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            _resultText.text = $"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}";
            yield break;
        }

        // 받은 JSON 글자를 그대로 결과 텍스트에 보여준다
        _resultText.text = request.downloadHandler.text;
    }
}
