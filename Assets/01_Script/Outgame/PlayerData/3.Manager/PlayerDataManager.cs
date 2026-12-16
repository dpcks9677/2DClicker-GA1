using Cysharp.Threading.Tasks;
using UnityEngine;

// 씬이 바뀌어도 남아 진행 데이터 저장소를 보관하고, 두 매니저에 같은 저장소를 넘겨 주는 매니저
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 데이터를 모두 읽은 뒤 두 매니저에 같은 저장소를 넘긴다.
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository();
        await repository.LoadAsync();
        _repository = repository;
    }
}
