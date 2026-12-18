using System;
using NUnit.Framework;
using UnityEngine;

public class UpgradeSpecDTOTests
{
    // 황금 카피바라 한 줄. 테스트마다 바꿀 칸만 고친다.
    private static UpgradeSpecDTO CreateDTO()
    {
        return new UpgradeSpecDTO
        {
            type = "AllPercent",
            display_name = "황금 카피바라",
            description_format = "모든 데미지 {0}%",
            cost_currency_type = "Gem",
            base_cost = 10,
            cost_growth_rate = 1.5,
            effect_per_level = 10,
            max_level = 10,
        };
    }

    [Test]
    public void DTO의_값이_그대로_기획_값이_된다()
    {
        // 실행
        UpgradeSpec spec = CreateDTO().ToSpec();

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

    [Test]
    public void 게임_서버의_JSON을_DTO_목록으로_읽는다()
    {
        // 준비: FastAPI /tables/upgrade_specs가 보내는 모양의 JSON.
        string json = "{\"upgrade_specs\":[{\"type\":\"ClickFlat\",\"display_name\":\"귤 간식\",\"description_format\":\"클릭 데미지 {0}\","
            + "\"cost_currency_type\":\"Gold\",\"base_cost\":10,\"cost_growth_rate\":1.15,\"effect_per_level\":1,\"max_level\":100}]}";

        // 실행
        UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(json);

        // 확인
        Assert.That(table.upgrade_specs.Count, Is.EqualTo(1));
        Assert.That(table.upgrade_specs[0].display_name, Is.EqualTo("귤 간식"));
        Assert.That(table.upgrade_specs[0].cost_growth_rate, Is.EqualTo(1.15));
        Assert.That(table.upgrade_specs[0].max_level, Is.EqualTo(100));
    }

    [Test]
    public void Supabase_행을_같은_값의_DTO로_바꾼다()
    {
        // 준비
        UpgradeSpecRow row = new UpgradeSpecRow
        {
            Type = "AutoFlat",
            DisplayName = "오리 친구",
            DescriptionFormat = "오리 친구 데미지 {0}",
            CostCurrencyType = "Gold",
            BaseCost = 50,
            CostGrowthRate = 1.18,
            EffectPerLevel = 1,
            MaxLevel = 100,
        };

        // 실행
        UpgradeSpecDTO dto = row.ToDTO();

        // 확인
        Assert.That(dto.type, Is.EqualTo("AutoFlat"));
        Assert.That(dto.display_name, Is.EqualTo("오리 친구"));
        Assert.That(dto.description_format, Is.EqualTo("오리 친구 데미지 {0}"));
        Assert.That(dto.cost_currency_type, Is.EqualTo("Gold"));
        Assert.That(dto.base_cost, Is.EqualTo(50));
        Assert.That(dto.cost_growth_rate, Is.EqualTo(1.18));
        Assert.That(dto.effect_per_level, Is.EqualTo(1));
        Assert.That(dto.max_level, Is.EqualTo(100));
    }

    [TestCase("allPercent")]
    [TestCase("4")]
    [TestCase("Fever")]
    [TestCase(null)]
    public void 업그레이드_종류_이름이_틀리면_ArgumentException을_던진다(string type)
    {
        // 준비
        UpgradeSpecDTO dto = CreateDTO();
        dto.type = type;

        // 실행 · 확인
        Assert.Throws<ArgumentException>(() => dto.ToSpec());
    }

    [TestCase("Diamond")]
    [TestCase("Count")]
    [TestCase("1")]
    public void 비용_재화_이름이_틀리면_ArgumentException을_던진다(string currency)
    {
        // 준비
        UpgradeSpecDTO dto = CreateDTO();
        dto.cost_currency_type = currency;

        // 실행 · 확인
        Assert.Throws<ArgumentException>(() => dto.ToSpec());
    }
}
