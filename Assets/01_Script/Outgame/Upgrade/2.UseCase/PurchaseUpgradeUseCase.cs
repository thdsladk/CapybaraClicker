// 시나리오 
// "돈으로 업그레이드를 산다" 처럼 여러 도메인들이 협력해서 뭔가 작업을 하는 책임

public class PurchaseUpgradeUseCase
{
    // 실행 가능 여부
    public bool CanExecute(UpgradeType type)
    {
        var upgrade = UpgradeManager.Instance.Get(type);
        if (upgrade.IsMaxLevel) return false;
        var cost = upgrade.Cost;
        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    // 실행
    public bool Execute(UpgradeType type)
    {
        if (!CanExecute(type)) return false;

        var cost = UpgradeManager.Instance.Get(type).Cost;
        if (!CurrencyManager.Instance.TrySpend(cost)) return false;

        return UpgradeManager.Instance.TryLevelUp(type);
    }
}