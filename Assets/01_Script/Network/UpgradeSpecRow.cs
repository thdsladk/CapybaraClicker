using System;
using System.Linq;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 upgrade_specs 테이블 한 행. 업그레이드 한 종류의 기획 값이다.
[Table("upgrade_specs")]
public class UpgradeSpecRow : BaseModel
{
    [PrimaryKey("type", true)]
    public string Type { get; set; }

    [Column("display_name")]
    public string DisplayName { get; set; }

    [Column("description_format")]
    public string DescriptionFormat { get; set; }

    [Column("cost_currency_type")]
    public string CostCurrencyType { get; set; }

    [Column("base_cost")]
    public double BaseCost { get; set; }

    [Column("cost_growth_rate")]
    public double CostGrowthRate { get; set; }

    [Column("effect_per_level")]
    public double EffectPerLevel { get; set; }

    [Column("max_level")]
    public int MaxLevel { get; set; }

    // 게임이 쓰는 기획 값(UpgradeSpec)으로 바꾼다. 종류나 재화 이름이 틀리면 ArgumentException을 던진다.
    public UpgradeSpec ToSpec()
    {
        return new UpgradeSpec(ParseName<UpgradeType>(Type), DisplayName, DescriptionFormat,
            ParseName<CurrencyType>(CostCurrencyType), BaseCost, CostGrowthRate, EffectPerLevel, MaxLevel);
    }

    // 이름이 정확히 같은 값만 받는다. 숫자, 대소문자가 다른 이름, 개수를 뜻하는 Count는 받지 않는다.
    private static T ParseName<T>(string name) where T : struct, Enum
    {
        if (name == null || name == "Count" || !Enum.GetNames(typeof(T)).Contains(name))
        {
            throw new ArgumentException($"모르는 {typeof(T).Name} 이름입니다: {name}");
        }

        return Enum.Parse<T>(name);
    }
}
