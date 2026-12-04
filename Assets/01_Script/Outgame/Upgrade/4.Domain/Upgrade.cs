using System;

// 업그레이드 하나의 기획 값(UpgradeSpec)과 지금 레벨을 함께 들고 있는 엔티티. 종류(Type)로 서로를 구별한다.
public class Upgrade : IReadOnlyUpgrade, IEquatable<Upgrade>
{
    private readonly UpgradeSpec _spec;

    public UpgradeSpec Spec => _spec;
    public UpgradeType Type => _spec.Type;
    public int Level { get; private set; }

    // 지금 레벨에서 다음 레벨로 올리는 비용. 기본 비용 × 비용 증가율^레벨
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, Level));

    // 지금 효과. 레벨당 효과 × 레벨
    public double Effect => _spec.EffectPerLevel * Level;

    public bool IsMaxLevel => Level >= _spec.MaxLevel;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 없으면 만들 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "UpgradeSpec이 없습니다.");
        }

        // 기본 비용은 0보다 큰 유한한 숫자여야 한다.
        if (!(spec.BaseCost > 0) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"{spec.Type}의 기본 비용은 0보다 커야 합니다. 지금 값: {spec.BaseCost}", nameof(spec));
        }

        // 비용 증가율은 1보다 큰 유한한 숫자여야 한다.
        if (!(spec.CostGrowthRate > 1) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentException($"{spec.Type}의 비용 증가율은 1보다 커야 합니다. 지금 값: {spec.CostGrowthRate}", nameof(spec));
        }

        // 레벨당 효과는 0보다 큰 유한한 숫자여야 한다.
        if (!(spec.EffectPerLevel > 0) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentException($"{spec.Type}의 레벨당 효과는 0보다 커야 합니다. 지금 값: {spec.EffectPerLevel}", nameof(spec));
        }

        // 최대 레벨은 0보다 커야 한다.
        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"{spec.Type}의 최대 레벨은 0보다 커야 합니다. 지금 값: {spec.MaxLevel}", nameof(spec));
        }

        // 레벨은 0부터 최대 레벨까지다.
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{spec.Type}의 레벨은 0부터 {spec.MaxLevel}까지입니다.");
        }

        _spec = spec;
        Level = level;
    }

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다.
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올린다.
        Level++;
        return true;
    }

    public bool Equals(Upgrade other)
    {
        // 종류가 같으면 같은 업그레이드다.
        return other != null && Type == other.Type;
    }

    public override bool Equals(object obj)
    {
        return obj is Upgrade other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }
}
