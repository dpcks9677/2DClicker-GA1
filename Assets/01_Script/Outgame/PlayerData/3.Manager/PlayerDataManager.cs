using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 씬이 바뀌어도 남아 진행 데이터 저장소를 보관하고, 두 매니저에 같은 저장소를 넘겨 주는 매니저
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private const int MaxRetries = 3;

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
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(AccountManager.Instance.AccessToken);
        for (int retry = 0; ; retry++)
        {
            try
            {
                await repository.LoadAsync();
                break;
            }
            // 재시도를 다 쓰면 잡지 않고 부른 쪽으로 예외를 올린다.
            catch (Exception e) when (retry < MaxRetries)
            {
                Debug.LogWarning($"진행 데이터 재시도 {retry + 1}/{MaxRetries}: {e.Message}");
                await UniTask.Delay(TimeSpan.FromSeconds(1), ignoreTimeScale: true);
            }
        }

        _repository = repository;
    }
}
