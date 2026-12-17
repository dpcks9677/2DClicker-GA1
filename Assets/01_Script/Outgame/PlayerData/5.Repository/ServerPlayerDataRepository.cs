using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화와 업그레이드를 서버의 /player에 저장하고 불러오는 저장소
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private readonly string _accessToken;

    private PlayerData _data = new PlayerData();

    public ServerPlayerDataRepository(string accessToken)
    {
        // 요청마다 함께 보낼 토큰을 들고 있는다.
        _accessToken = accessToken;
    }

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

        // 불러오기에 실패하면 게임을 시작하지 않는다. (빈 데이터로 시작하면 다음 저장 때 서버 데이터를 덮어쓴다)
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    private async UniTask SendAsync()
    {
        // 진행 데이터 전체를 JSON으로 바꿔 서버에 보낸다.
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 잔액을 담고 응답을 기다리지 않고 서버에 보낸다.
        _data.currencies[currency.Type] = currency.Amount;
        SendAsync().Forget();
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void Save(Upgrade upgrade)
    {
        // 레벨을 담고 응답을 기다리지 않고 서버에 보낸다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
        SendAsync().Forget();
    }
}
