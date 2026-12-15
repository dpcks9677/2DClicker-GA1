using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    // 테스트용 기획 값: 기본 비용 100, 비용 증가율 1.5, 레벨당 효과 2, 최대 레벨 5
    private const double BaseCost = 100;
    private const double CostGrowthRate = 1.5;
    private const double EffectPerLevel = 2;
    private const int MaxLevel = 5;

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        Currency cost = upgrade.Cost;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost, Is.EqualTo(new Currency(CurrencyType.Gold, BaseCost)));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨이 하나 차이 나는 업그레이드 둘을 만든다.
        Upgrade lower = new Upgrade(CreateSpec(), 2);
        Upgrade higher = new Upgrade(CreateSpec(), 3);

        // 실행: 두 비용을 읽는다.
        double lowerCost = lower.Cost.Amount;
        double higherCost = higher.Cost.Amount;

        // 확인: 높은 레벨의 비용은 낮은 레벨의 비용에 비용 증가율을 곱한 값이어야 한다.
        Assert.That(higherCost, Is.EqualTo(lowerCost * CostGrowthRate).Within(1e-9));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배이다()
    {
        // 준비: 레벨 3인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 레벨이어야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 실행·확인: 음수 레벨로 만들면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 실행·확인: 최대 레벨보다 큰 레벨로 만들면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), MaxLevel + 1));
    }

    private static UpgradeSpec CreateSpec()
    {
        // UpgradeSpec은 읽기 전용이라, JsonUtility로 직렬화 필드에 값을 채워 만든다.
        string json = "{\"_type\":0,\"_costCurrencyType\":0,\"_baseCost\":100,\"_costGrowthRate\":1.5,\"_effectPerLevel\":2,\"_maxLevel\":5}";
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }
}
