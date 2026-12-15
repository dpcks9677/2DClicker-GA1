using System;

// 기획 값(UpgradeSpec) 하나와 지금 레벨을 들고 있는 업그레이드 엔티티. 종류(Type)로 서로를 구별한다.
public class Upgrade : IReadOnlyUpgrade
{
    // 기획 데이터
    public UpgradeSpec Spec { get; }

    // 런타임 데이터
    public int Level { get; private set; }

    public UpgradeType Type => Spec.Type;

    // 지금 레벨에서 한 단계 올리는 데 드는 비용 (기본 비용 × 비용 증가율^레벨)
    public Currency Cost => new Currency(Spec.CostCurrencyType, Spec.BaseCost * Math.Pow(Spec.CostGrowthRate, Level));

    // 지금 레벨의 효과 (레벨당 효과 × 레벨)
    public double Effect => Spec.EffectPerLevel * Level;

    public bool IsMaxLevel => Level >= Spec.MaxLevel;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 없으면 만들 수 없다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 기획 값이 없습니다.");
        }

        // 기본 비용은 0보다 커야 한다 (NaN도 막는다)
        if (!(spec.BaseCost > 0) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"[{spec.Type}] 기본 비용은 0보다 큰 유한한 숫자여야 합니다: {spec.BaseCost}", nameof(spec));
        }

        // 비용 증가율은 1보다 커야 한다
        if (!(spec.CostGrowthRate > 1) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentException($"[{spec.Type}] 비용 증가율은 1보다 큰 유한한 숫자여야 합니다: {spec.CostGrowthRate}", nameof(spec));
        }

        // 레벨당 효과는 0보다 커야 한다
        if (!(spec.EffectPerLevel > 0) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentException($"[{spec.Type}] 레벨당 효과는 0보다 큰 유한한 숫자여야 합니다: {spec.EffectPerLevel}", nameof(spec));
        }

        // 최대 레벨은 0보다 커야 한다
        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"[{spec.Type}] 최대 레벨은 0보다 커야 합니다: {spec.MaxLevel}", nameof(spec));
        }

        // 레벨은 0부터 최대 레벨까지다
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"[{spec.Type}] 레벨은 0 이상 {spec.MaxLevel} 이하여야 합니다.");
        }

        Spec = spec;
        Level = level;
    }

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올린다
        Level++;
        return true;
    }
}
