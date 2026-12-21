using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 다섯 종류를 만들고 종류별로 돌려주며, 레벨 올리기를 맡는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 레벨을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 오르면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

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

        // 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.UpgradeRepository;

        // 서버에서 받은 기획표를 쓰고, 못 받았으면 SO를 쓴다
        IReadOnlyList<UpgradeSpec> specs = PlayerDataManager.Instance.UpgradeSpecs ?? (_specTable != null ? _specTable.Specs : null);
        if (specs == null)
        {
            throw new InvalidOperationException("서버에서 업그레이드 기획표를 받지 못했고 UpgradeSpecTableSO도 연결되지 않았습니다.");
        }

        // 테이블의 줄마다 저장된 레벨로 Upgrade를 만들고, 겹친 종류를 모은다
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in specs)
        {
            // 저장된 레벨이 기획 범위를 벗어나면 0~최대 레벨로 맞춘다
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, spec.MaxLevel);
            Upgrade upgrade = new Upgrade(spec, level);
            if (!_upgrades.TryAdd(upgrade.Type, upgrade))
            {
                duplicated.Add(upgrade.Type);
            }
        }

        // 빠진 종류를 모은다
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 빠졌거나 겹쳤는지 적어 알린다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"UpgradeSpecTable에는 업그레이드 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }

    // 클릭 파워 = (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 저장하지 않고 읽을 때마다 계산한다
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워 = (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 저장하지 않고 읽을 때마다 계산한다
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류로 Upgrade를 돌려준다
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않는다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 바뀐 레벨을 저장한다
        _repository.Save(upgrade);

        // 레벨이 올랐음을 알린다
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
