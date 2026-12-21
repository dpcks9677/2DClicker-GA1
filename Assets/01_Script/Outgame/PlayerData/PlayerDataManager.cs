using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 서버에서 받은 업그레이드 기획표 (못 받았으면 null이고, UpgradeManager가 SO로 대신한다)
    public IReadOnlyList<UpgradeSpec> UpgradeSpecs { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 기획표를 먼저 받는다 (실패해도 로그인은 막지 않는다)
        await LoadUpgradeSpecsAsync();

        string token = AccountManager.Instance.AccessToken;
        _repository = new PlayerDataRepository(token);
        await _repository.LoadAsync();
    }

    // 서버에서 업그레이드 기획표를 받아 UpgradeSpecs에 담는다. 실패하면 경고만 남기고 null로 둔다
    private async UniTask LoadUpgradeSpecsAsync()
    {
        // 다시 받는 경우를 위해 이전 값을 비운다
        UpgradeSpecs = null;

        // 서버에 기획표를 요청한다
        ServerResponse response = await ServerApi.GetAsync("/tables/upgrade_spec");
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"업그레이드 기획표 요청에 실패해 SO를 씁니다: {response.StatusCode}");
            return;
        }

        try
        {
            // 응답 JSON을 DTO로 읽고 기획 값으로 바꾼다
            UpgradeSpecTableDTO table = JsonConvert.DeserializeObject<UpgradeSpecTableDTO>(response.Body);
            if (table == null || table.Specs == null || table.Specs.Count == 0)
            {
                Debug.LogWarning("업그레이드 기획표 응답에 specs가 없어 SO를 씁니다.");
                return;
            }

            UpgradeSpecs = table.Specs.Select(dto => dto.ToSpec()).ToList();
        }
        catch (Exception exception) when (exception is JsonException || exception is ArgumentException)
        {
            // 형식이 틀린 응답은 SO로 대신한다
            Debug.LogWarning($"업그레이드 기획표 응답을 읽지 못해 SO를 씁니다: {exception.Message}");
        }
    }
}
