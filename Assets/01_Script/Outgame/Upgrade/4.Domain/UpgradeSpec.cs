using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [Tooltip("{0} 자리에 효과 값이 들어간다. 예: 클릭 파워 +{0}")]
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType = CurrencyType.Gold;
    [SerializeField] private double _baseCost;
    [Tooltip("레벨이 하나 오를 때마다 비용에 곱하는 값. 예: 1.15")]
    [SerializeField] private double _costGrowthRate = 1;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    // Inspector 직렬화용 기본 생성자
    public UpgradeSpec()
    {
    }

    // 서버가 준 값으로 기획 값을 만든다
    public UpgradeSpec(UpgradeType type, string name, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    public UpgradeType Type => _type;
    public string Name => _name;
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;
}
