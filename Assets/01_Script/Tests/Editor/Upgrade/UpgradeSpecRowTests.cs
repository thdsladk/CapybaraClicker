using System;
using NUnit.Framework;

public class UpgradeSpecRowTests
{
    // 황금 카피바라 한 행. 테스트마다 바꿀 칸만 고친다.
    private static UpgradeSpecRow CreateRow()
    {
        return new UpgradeSpecRow
        {
            Type = "AllPercent",
            DisplayName = "황금 카피바라",
            DescriptionFormat = "모든 데미지 {0}%",
            CostCurrencyType = "Gem",
            BaseCost = 10,
            CostGrowthRate = 1.5,
            EffectPerLevel = 10,
            MaxLevel = 10,
        };
    }

    [Test]
    public void 행의_값이_그대로_기획_값이_된다()
    {
        // 실행
        UpgradeSpec spec = CreateRow().ToSpec();

        // 확인
        Assert.That(spec.Type, Is.EqualTo(UpgradeType.AllPercent));
        Assert.That(spec.DisplayName, Is.EqualTo("황금 카피바라"));
        Assert.That(spec.DescriptionFormat, Is.EqualTo("모든 데미지 {0}%"));
        Assert.That(spec.CostCurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(spec.BaseCost, Is.EqualTo(10));
        Assert.That(spec.CostGrowthRate, Is.EqualTo(1.5));
        Assert.That(spec.EffectPerLevel, Is.EqualTo(10));
        Assert.That(spec.MaxLevel, Is.EqualTo(10));
    }

    [TestCase("allPercent")]
    [TestCase("4")]
    [TestCase("Fever")]
    [TestCase(null)]
    public void 업그레이드_종류_이름이_틀리면_ArgumentException을_던진다(string type)
    {
        // 준비
        UpgradeSpecRow row = CreateRow();
        row.Type = type;

        // 실행 · 확인
        Assert.Throws<ArgumentException>(() => row.ToSpec());
    }

    [TestCase("Diamond")]
    [TestCase("Count")]
    [TestCase("1")]
    public void 비용_재화_이름이_틀리면_ArgumentException을_던진다(string currency)
    {
        // 준비
        UpgradeSpecRow row = CreateRow();
        row.CostCurrencyType = currency;

        // 실행 · 확인
        Assert.Throws<ArgumentException>(() => row.ToSpec());
    }
}
