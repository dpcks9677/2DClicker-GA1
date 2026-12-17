using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력 칸과 안내 글, 로그인 버튼을 다루고, 성공하면 로딩 화면을 보이며 게임 씬을 여는 UI
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 슬라이더 막대가 끝까지 찬 값 (비동기 로딩의 progress는 씬이 켜지기 직전 0.9에서 멈춘다)
    private const float LoadReadyProgress = 0.9f;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private CanvasGroup _loginCanvasGroup;
    [SerializeField] private GameObject _restartPopup;
    [SerializeField] private Button _restartButton;

    // 가입과 로그인을 한 번에 처리하는 유스케이스
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    // 이메일과 비밀번호가 지켜야 할 규칙
    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

    // 게임 씬을 불러오는 중인지. 불러오는 동안 로그인 버튼을 또 눌러도 다시 불러오지 않게 한다.
    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 두고, 로딩 화면은 꺼 두고, 입력 전이므로 로그인 버튼은 비활성화한다.
        _messageText.text = string.Empty;
        _loadingPanel.SetActive(false);
        _restartPopup.SetActive(false);
        _loginButton.interactable = false;

        // 두 칸의 글자가 바뀔 때마다 OnInputChanged를 부른다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 로그인 버튼을 누르면 OnLoginButtonClicked를 부른다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼과 입력 칸 구독을 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
    }

    private void OnInputChanged(string _)
    {
        // 게임 씬을 불러오는 중에는 화면을 바꾸지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 이메일이 규칙을 어기면 이유를 보여 주고 로그인 버튼을 비활성화한다.
        if (!_emailSpecification.IsSatisfiedBy(_emailInputField.text))
        {
            ShowInvalid(_emailSpecification.ErrorMessage);
            return;
        }

        // 비밀번호가 규칙을 어기면 이유를 보여 주고 로그인 버튼을 비활성화한다.
        if (!_passwordSpecification.IsSatisfiedBy(_passwordInputField.text))
        {
            ShowInvalid(_passwordSpecification.ErrorMessage);
            return;
        }

        // 둘 다 규칙을 지키면 안내 글을 비우고 로그인 버튼을 활성화한다.
        _messageText.text = string.Empty;
        _loginButton.interactable = true;
    }

    private void ShowInvalid(string reason)
    {
        // 이유를 안내 글에 보여 주고 로그인 버튼을 비활성화한다.
        _messageText.text = reason;
        _loginButton.interactable = false;
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 아무것도 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 답을 기다리는 동안 버튼을 다시 누르거나 입력 칸이 버튼을 다시 켜지 않게 한다.
        _isLoading = true;
        _loginCanvasGroup.interactable = false;

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 하고, 답을 기다린다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 실패하면 버튼을 다시 켜고 이유를 안내 글에 보여 준 뒤 끝낸다.
        if (!result.IsSuccess)
        {
            _isLoading = false;
            _loginCanvasGroup.interactable = true;
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 안내 글과 Console에 로그인한 이메일을 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 게임 씬이 열리기 전에 서버에서 진행 데이터를 한 번에 받아 온다.
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (Exception exception)
        {
            // 재시도까지 모두 실패하면 잠금을 풀지 않고 재시작 안내 팝업을 띄운다.
            Debug.LogWarning(exception.Message);
            if (this != null)
            {
                _messageText.text = string.Empty;
                _restartPopup.SetActive(true);
            }

            return;
        }

        // 기다리는 사이 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    private void OnRestartButtonClicked()
    {
        // 지금 씬(LoginScene)을 처음부터 다시 연다.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중으로 표시해 두 번 불러오지 않게 하고, 로그인 화면 대신 로딩 화면을 보인다.
        _isLoading = true;
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 게임 씬을 비동기로 불러오되, 진행률을 100%로 보여 주기 전에는 켜지지 않게 한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 불러오기가 끝나기 직전까지 진행률을 계속 보여 준다.
        while (operation.progress < LoadReadyProgress)
        {
            ShowProgress(operation.progress / LoadReadyProgress);
            yield return null;
        }

        // 100%를 한 프레임 보여 준 뒤 게임 씬을 켠다.
        ShowProgress(1f);
        yield return null;
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 보인다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private string GetFailMessage(AuthFailReason? failReason)
    {
        // 실패 이유를 한국어 안내 글로 바꾼다.
        switch (failReason)
        {
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
