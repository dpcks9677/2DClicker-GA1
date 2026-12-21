using System;
using System.Collections.Generic;

// 서버가 주는 업그레이드 기획 한 줄 (Newtonsoft가 JSON 키를 대소문자 구분 없이 맞춘다)
public class UpgradeSpecDTO
{
    public string Type { get; set; }
    public string Name { get; set; }
    public string DescriptionFormat { get; set; }
    public string CostCurrency { get; set; }
    public double BaseCost { get; set; }
    public double CostGrowthRate { get; set; }
    public double EffectPerLevel { get; set; }
    public int MaxLevel { get; set; }

    // 기획 값(UpgradeSpec)으로 바꾼다. 알 수 없는 종류나 재화 이름이면 예외로 알린다
    public UpgradeSpec ToSpec()
    {
        // 업그레이드 종류 이름이 정의된 종류인지 확인한다
        if (!Enum.TryParse(Type, out UpgradeType upgradeType) || !Enum.IsDefined(typeof(UpgradeType), upgradeType))
        {
            throw new ArgumentException($"알 수 없는 업그레이드 종류입니다: {Type}");
        }

        // 비용 재화 이름이 쓸 수 있는 재화 종류인지 확인한다 (Count는 재화가 아니다)
        if (!Enum.TryParse(CostCurrency, out CurrencyType costCurrencyType) || costCurrencyType < 0 || costCurrencyType >= CurrencyType.Count)
        {
            throw new ArgumentException($"[{Type}] 알 수 없는 비용 재화입니다: {CostCurrency}");
        }

        return new UpgradeSpec(upgradeType, Name, DescriptionFormat, costCurrencyType, BaseCost, CostGrowthRate, EffectPerLevel, MaxLevel);
    }
}

// 서버가 주는 업그레이드 기획표 JSON ({"specs":[...]}) 전체
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> Specs { get; set; }
}
