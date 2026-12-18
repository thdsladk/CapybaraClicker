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

    // 게임 서버가 보낸 값과 같은 DTO로 바꿔, 같은 검사(UpgradeSpecDTO.ToSpec)를 거치게 한다.
    public UpgradeSpecDTO ToDTO()
    {
        return new UpgradeSpecDTO
        {
            type = Type,
            display_name = DisplayName,
            description_format = DescriptionFormat,
            cost_currency_type = CostCurrencyType,
            base_cost = BaseCost,
            cost_growth_rate = CostGrowthRate,
            effect_per_level = EffectPerLevel,
            max_level = MaxLevel,
        };
    }
}
