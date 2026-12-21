using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        string token = AccountManager.Instance.AccessToken;
        _repository = new PlayerDataRepository(token);
        await _repository.LoadAsync();
    }
}
