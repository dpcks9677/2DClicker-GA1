using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 보상표와 저장된 상태로 룰렛 엔티티를 만들고 읽기 전용으로 내주며, 돌리기를 기록·저장하는 매니저
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteTableSO _rouletteTable;

    // 룰렛이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 오늘 남은 횟수 (_clock.Today로 판정)
    public int Remaining => _roulette.GetRemaining(_clock.Today);

    // 오늘 돌릴 수 있는지 (_clock.Today로 판정)
    public bool CanSpin => _roulette.CanSpin(_clock.Today);

    // 보상표를 검사해 만든 룰렛
    private Roulette _roulette;

    // 오늘 날짜를 알려 주는 시계
    private IClock _clock;

    // 룰렛 상태를 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IRouletteRepository _repository;

    // 당첨 칸을 고를 난수 (0 이상 1 미만)
    private readonly System.Random _random = new System.Random();

    // 보상표가 연결됐는지 확인하고 Roulette를 만든다
    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 보상표가 연결되지 않았으면 만들 수 없다
        if (_rouletteTable == null)
        {
            throw new InvalidOperationException("RouletteTableSO가 연결되지 않았습니다.");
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
        _repository = new PlayerPrefsRouletteRepository(email);

        // 저장된 날짜와 쓴 횟수를 불러온다
        DateTime? lastSpinDate = _repository.LoadLastSpinDate();
        int usedCount = _repository.LoadUsedCount();

        // 날짜가 없으면 기록이 없는 상태로 보고 0회부터, 있으면 음수만 0으로 맞춘다
        usedCount = lastSpinDate == null ? 0 : Mathf.Max(0, usedCount);

        // 보상표와 저장된 상태로 룰렛을 만든다 (잘못된 보상표는 Roulette가 예외로 알린다)
        _roulette = new Roulette(_rouletteTable.Slots, _rouletteTable.DailySpinCount, usedCount, lastSpinDate);

        // 당첨될 칸이 하나도 없으면 돌리기가 막힌다는 것을 개발 중에 알린다
        if (!_roulette.HasWinnableSlot)
        {
            Debug.LogWarning("룰렛 보상표에 당첨될 수 있는 칸이 없어 돌리기를 막습니다. 개수와 가중치를 확인하세요.");
        }

        // 오늘 날짜는 기기 현지 시계로 받는다 (구현체를 고르는 한 줄)
        _clock = new LocalClock();
    }

    // 룰렛을 읽기 전용으로 돌려준다
    public IReadOnlyRoulette Get()
    {
        // 들고 있는 룰렛을 읽기 전용으로 넘긴다
        return _roulette;
    }

    // 돌릴 수 있으면 횟수를 쓰고 당첨 칸과 보상을 돌려준 뒤 OnRouletteChanged로 알린다. 재화는 지급하지 않는다(유스케이스가 한다)
    public bool TrySpin(out int slotIndex, out Currency reward)
    {
        // 오늘 날짜와 난수로 돌려 보고, 돌릴 수 없으면 알리지 않고 실패한다
        if (!_roulette.TrySpin(_clock.Today, _random.NextDouble(), out slotIndex, out reward))
        {
            return false;
        }

        // 쓴 횟수와 날짜를 저장한다
        _repository.Save(_roulette);

        // 돌렸으니 바뀌었음을 알린다
        OnRouletteChanged?.Invoke(_roulette);
        return true;
    }
}
