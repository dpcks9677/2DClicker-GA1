using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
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

        // 서버의 답을 받아 온다
        ServerResponse response = await GetCalculateAsync(number1, number2, type);

        // 실패했으면 상태 코드와 서버가 보낸 본문을 보여 준다
        if (!response.IsSuccess)
        {
            _resultText.text = $"계산하지 못했습니다: {response.StatusCode}, {response.Body}";
            return;
        }

        // JSON 글자를 CalculateResult 객체로 바꿔 숫자만 화면에 넣는다
        _resultText.text = JsonUtility.FromJson<CalculateResult>(response.Body).result.ToString();
    }

    private UniTask<ServerResponse> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // 두 수는 쿼리 매개변수로 보낸다
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", number1.ToString() },
            { "number2", number2.ToString() }
        };

        // Add → add처럼 연산 이름을 경로로 쓴다
        return ServerApi.GetAsync($"/calculate/{type.ToString().ToLowerInvariant()}", parameters);
    }
}
