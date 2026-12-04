using System;
using UnityEngine;

// 업그레이드 표의 한 줄. 이름·설명·비용·레벨당 효과·최대 레벨 같은 기획 값을 담는다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _description;
    [SerializeField] private CurrencyType _costCurrency;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costGrowth;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;
    public string Name => _name;

    // 설명의 {0} 자리에 효과 수치를 넣어 쓴다. 예: "클릭 데미지 {0}%"
    public string Description => _description;
    public CurrencyType CostCurrency => _costCurrency;
    public double BaseCost => _baseCost;
    public double CostGrowth => _costGrowth;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;
}
