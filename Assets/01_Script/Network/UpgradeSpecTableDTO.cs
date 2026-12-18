using System;
using System.Collections.Generic;
using System.Linq;

// API로 받은 업그레이드 기획 값 하나. JsonUtility가 채우도록 필드 이름을 JSON 키(upgrade_specs 테이블의 열 이름)와 같게 짓는다.
[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string display_name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;

    // 게임이 쓰는 기획 값(UpgradeSpec)으로 바꾼다. 종류나 재화 이름이 틀리면 ArgumentException을 던진다.
    public UpgradeSpec ToSpec()
    {
        return new UpgradeSpec(ParseName<UpgradeType>(type), display_name, description_format,
            ParseName<CurrencyType>(cost_currency_type), base_cost, cost_growth_rate, effect_per_level, max_level);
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

// 게임 서버가 보낸 업그레이드 기획 값 전체. 서버가 upgrade_specs라는 이름으로 보낸 목록이 담긴다.
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> upgrade_specs;
}
