using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)
    // B: Browse
    // R: Read
    // E: Edit
    // A: Add
    // D: Delete

    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 잔액을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private ICurrencyRepository _repository;

    public Currency Get(CurrencyType type) => _balances[(int)type];


    // 골드나 젬이 바뀌면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 로그인한 이메일이 없으면(로그인 없이 GameScene을 바로 연 경우) 경고를 남기고 LoginScene을 연다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 PlayerPrefs 저장소를 만든다
        _repository = new PlayerPrefsCurrencyRepository(email);

        // 저장된 잔액을 재화마다 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(Currency amount)
    {
        // 0이면 바뀔 것이 없다 (음수는 Currency가 만들 때 막는다)
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(Currency cost)
    {
        // 잔액이 모자라면 쓰지 않는다
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 같은 종류의 잔액에서 뺀다
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}