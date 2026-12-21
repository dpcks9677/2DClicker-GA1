using System;
using Newtonsoft.Json;
using NUnit.Framework;

// 서버가 주는 업그레이드 기획표 JSON이 UpgradeSpec으로 바뀌는지 확인한다
public class UpgradeSpecDTOTests
{
    private const string ServerJson =
        "{\"specs\":[{\"type\":\"AllPercent\",\"name\":\"황금 카피바라\",\"descriptionFormat\":\"모든 데미지 {0}%\"," +
        "\"costCurrency\":\"Gem\",\"baseCost\":10,\"costGrowthRate\":1.5,\"effectPerLevel\":10,\"maxLevel\":10}]}";

    [Test]
    public void 서버_JSON의_키가_camelCase여도_값이_읽힌다()
    {
        UpgradeSpecTableDTO table = JsonConvert.DeserializeObject<UpgradeSpecTableDTO>(ServerJson);

        UpgradeSpec spec = table.Specs[0].ToSpec();

        Assert.AreEqual(UpgradeType.AllPercent, spec.Type);
        Assert.AreEqual("황금 카피바라", spec.Name);
        Assert.AreEqual("모든 데미지 {0}%", spec.DescriptionFormat);
        Assert.AreEqual(CurrencyType.Gem, spec.CostCurrencyType);
        Assert.AreEqual(10, spec.BaseCost);
        Assert.AreEqual(1.5, spec.CostGrowthRate);
        Assert.AreEqual(10, spec.EffectPerLevel);
        Assert.AreEqual(10, spec.MaxLevel);
    }

    [Test]
    public void 알_수_없는_업그레이드_종류는_예외로_알린다()
    {
        UpgradeSpecDTO dto = new UpgradeSpecDTO { Type = "Nothing", CostCurrency = "Gold" };

        Assert.Throws<ArgumentException>(() => dto.ToSpec());
    }

    [TestCase("Silver")]
    [TestCase("Count")]
    [TestCase("7")]
    public void 쓸_수_없는_비용_재화는_예외로_알린다(string costCurrency)
    {
        UpgradeSpecDTO dto = new UpgradeSpecDTO { Type = "ClickFlat", CostCurrency = costCurrency };

        Assert.Throws<ArgumentException>(() => dto.ToSpec());
    }

    [Test]
    public void 서버가_준_기획_값으로_Upgrade를_만들_수_있다()
    {
        UpgradeSpecTableDTO table = JsonConvert.DeserializeObject<UpgradeSpecTableDTO>(ServerJson);

        Upgrade upgrade = new Upgrade(table.Specs[0].ToSpec());

        Assert.AreEqual(new Currency(CurrencyType.Gem, 10), upgrade.Cost);
    }
}
