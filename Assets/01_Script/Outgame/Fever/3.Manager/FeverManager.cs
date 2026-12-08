using System;
using UnityEngine;

// 피버 상태를 들고 있는 싱글톤 클래스.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specAsset;

    private Fever _fever;

    // 게이지가 채워지거나 피버 시간이 흐를 때마다 호출되는 이벤트.
    public event Action<IReadOnlyFever> OnFeverChanged;

    public IReadOnlyFever Fever => _fever;

    protected override void OnAwake()
    {
        // 기획 값 에셋이 없으면 만들 수 없다.
        if (_specAsset == null)
        {
            throw new InvalidOperationException("FeverSpecSO가 연결되지 않았습니다.");
        }

        // 기획 값으로 새 피버를 만든다.
        _fever = new Fever(_specAsset.Spec);
    }

    private void Update()
    {
        // 시작에 실패해 피버가 없거나 시간이 흐르지 않았으면 알리지 않는다.
        if (_fever == null || !_fever.Tick(Time.deltaTime))
        {
            return;
        }

        // 바뀐 피버를 구독자에게 알린다.
        OnFeverChanged?.Invoke(_fever);
    }

    public bool TryCharge()
    {
        // 채워지지 않았으면 알리지 않고 끝낸다.
        if (!_fever.TryCharge())
        {
            return false;
        }

        // 바뀐 피버를 구독자에게 알린다.
        OnFeverChanged?.Invoke(_fever);
        return true;
    }
}
