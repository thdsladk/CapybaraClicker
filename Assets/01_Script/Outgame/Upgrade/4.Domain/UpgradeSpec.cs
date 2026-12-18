using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. 플레이 중에는 바뀌지 않으며, 레벨 같은 플레이 상태는 담지 않는다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _displayName;
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costGrowthRate;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;
    public string DisplayName => _displayName;

    // {0} 자리에 지금 효과가 들어가는 설명 형식. 예: "클릭 데미지 {0}%"
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;

    // Unity가 SO 에셋을 읽을 때 쓰는 빈 생성자.
    public UpgradeSpec()
    {
    }

    // 서버 테이블처럼 코드에서 기획 값을 만들 때 쓴다.
    public UpgradeSpec(UpgradeType type, string displayName, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        _type = type;
        _displayName = displayName;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }
}
