using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 입력창의 두 수와 누른 버튼의 연산을 서버에 보내고, 계산 결과를 화면에 보여주는 계산기 UI
public class UI_Calculate : MonoBehaviour
{
    // 버튼마다 다른 연산을 부르기 위한 종류
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 버튼마다 연산 종류를 넘겨 같은 메서드를 부른다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        // 입력이 정수가 아니면 요청하지 않고 안내만 보여준다
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "숫자 두 개를 정수로 입력하세요";
            return;
        }

        // 결과를 네트워크로 받아온 뒤 화면 글자에 넣는다
        string result = await GetCalculate(number1, number2, type);
        // 실패 안내(JSON이 아닌 글자)가 섞여 오므로 JSON일 때만 숫자를 꺼낸다
        if (result.StartsWith("{"))
        {
            // JSON 글자를 CalculateResult 객체로 바꿔 숫자만 화면에 넣는다
            result = JsonUtility.FromJson<CalculateResult>(result).result.ToString();
        }

        _resultText.text = result;
    }

    private async Task<string> GetCalculate(int number1, int number2, OperationType type)
    {
        // Add → add처럼 연산 이름을 경로로, 두 수를 쿼리 매개변수로 붙인다
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 비동기로 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);
        await request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 결과 글자로 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            return $"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}";
        }

        // 받은 JSON 글자를 그대로 돌려준다
        return request.downloadHandler.text;
    }
}
