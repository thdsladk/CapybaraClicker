using Lean.Pool;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄(UI_UpgradeItem 프리팹)을 그리는 UI 클래스. 레벨이 바뀌면 다시 그린다.
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();
        // 레벨 변경을 구독하고 구매 버튼에 처리 함수를 건다.
        UpgradeManager.Instance.OnUpgradeChanged += HandleUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += HandleCurrencyChanged;
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 처음 값을 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnDestroy()
    {
        // 버튼에 건 처리 함수를 뗀다.
        if (_buyButton != null) _buyButton.onClick.RemoveListener(OnBuyButtonClicked);

        // 재화가 바뀌어도 다시 그리던 구독을 해제한다.
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.OnCurrencyChanged -= HandleCurrencyChanged;

        // 종료 중에 UpgradeManager가 먼저 사라졌으면 해제할 곳이 없다.
        if (UpgradeManager.Instance == null) return;

        // 사라지는 UI가 이벤트를 계속 받지 않게 구독을 해제한다.
        UpgradeManager.Instance.OnUpgradeChanged -= HandleUpgradeChanged;
    }

    private void HandleUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 업그레이드가 아니면 넘긴다.
        if (upgrade.Type != _type) return;

        // 바뀐 값으로 다시 그린다.
        Refresh(upgrade);
    }

    private void HandleCurrencyChanged(Currency currency)
    {
        // 이 업그레이드의 비용 재화가 아니면 넘긴다.
        var upgrade = UpgradeManager.Instance.Get(_type);
        if (currency.Type != upgrade.Spec.CostCurrencyType) return;

        // 잔액이 바뀌었으니 살 수 있는지 다시 그린다.
        Refresh(upgrade);
    }

    private void OnBuyButtonClicked()
    {
        // 구매는 다음에 연결한다.
        Debug.Log("구매버튼 클릭!");

        _purchaseUpgradeUseCase.Execute(_type);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨은 "Lv.3", 이름은 기획 값의 이름으로 적는다.
        _levelText.text = "Lv." + upgrade.Level;
        _nameText.text = upgrade.Spec.DisplayName;

        // 설명 형식의 {0} 자리에 지금 효과를 넣는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect);

        // 최대 레벨이면 비용 대신 MAX를 적는다.
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();

        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_type);
    }
}