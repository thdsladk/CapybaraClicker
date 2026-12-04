using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨·이름·설명·비용을 표시하고, 그 업그레이드의 레벨이 바뀌면 다시 그리는 UI 클래스.
public class UI_Upgrade : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _upgradeButton;

    private void Start()
    {
        // UpgradeManager가 Awake에서 업그레이드를 만든 뒤 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += HandleUpgradeChanged;

        // 처음 값을 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void OnDestroy()
    {
        // 종료 중에 UpgradeManager가 먼저 사라졌으면 해제할 곳이 없다.
        if (UpgradeManager.Instance == null)
        {
            return;
        }

        // 사라지는 UI가 이벤트를 계속 받지 않게 구독을 해제한다.
        UpgradeManager.Instance.OnUpgradeChanged -= HandleUpgradeChanged;
    }

    private void HandleUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 업그레이드가 아니면 넘긴다.
        if (upgrade.Type != _upgradeType)
        {
            return;
        }

        // 바뀐 값으로 다시 그린다.
        Refresh(upgrade);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨과 이름을 적는다.
        _levelText.text = "Lv." + upgrade.Level;
        _nameText.text = upgrade.Spec.DisplayName;

        // 설명 형식의 {0} 자리에 지금 효과를 넣는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect);

        // 최대 레벨이면 비용 대신 MAX를 적는다.
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();
    }
}
