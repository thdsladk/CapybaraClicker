using TMPro;
using UnityEngine;

// 상단 골드·젬 칸에 현재 값을 표시하고, 재화가 바뀔 때만 갱신하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // CurrencyManager가 Awake에서 등록을 마친 뒤 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += HandleCurrencyChanged;

        // 구독 전의 값을 한 번 표시한다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 종료 중에 CurrencyManager가 먼저 사라졌으면 해제할 곳이 없다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 사라지는 UI가 이벤트를 계속 받지 않게 구독을 해제한다.
        CurrencyManager.Instance.OnCurrencyChanged -= HandleCurrencyChanged;
    }

    public void Refresh()
    {
        // 골드는 단위를 붙여 줄여 적고, 젬은 천 단위 쉼표 형식으로 표시한다.
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToString("N0");
    }

    private void HandleCurrencyChanged(CurrencyType type, double amount)
    {
        // 바뀐 재화의 칸만 새 값으로 바꾼다.
        switch (type)
        {
            case CurrencyType.Gold:
                _goldText.text = amount.ToFormattedString();
                break;
            case CurrencyType.Gem:
                _gemText.text = amount.ToString("N0");
                break;
        }
    }
}