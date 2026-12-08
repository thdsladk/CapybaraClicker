using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창(UI_AttendancePopup 프리팹)을 그리는 UI 클래스. 칸마다 보상과 상태(받음·받을 칸·잠김)를 보이고, 수령 버튼으로 오늘 보상을 받는다.
public class UI_AttendancePopup : MonoBehaviour
{
    // Slot1~Slot7. 자식 이름(Highlight, Check, Day, Amount, Coin)으로 칸을 그린다.
    [SerializeField] private Transform[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    [Header("수령 연출 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.3f;
    [SerializeField] private float _punchDuration = 0.4f;

    private ClaimAttendanceUseCase _claimAttendanceUseCase;

    private void Awake()
    {
        // 처음 켜질 때 한 번 버튼에 처리 함수를 건다.
        _claimAttendanceUseCase = new ClaimAttendanceUseCase();
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 창이 열릴 때마다 출석 변경을 구독하고 지금 날짜로 다시 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        // 종료 중에 AttendanceManager가 먼저 사라졌으면 해제할 곳이 없다.
        if (AttendanceManager.Instance == null) return;

        // 닫힌 창이 이벤트를 계속 받지 않게 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
    }

    private void OnDestroy()
    {
        // 버튼에 건 처리 함수를 뗀다.
        if (_claimButton != null) _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        if (_closeButton != null) _closeButton.onClick.RemoveListener(Close);
    }

    // HUD의 AttendanceButton이 부른다.
    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 받기 전에 이번에 받을 칸을 기억해 둔다.
        int slotIndex = AttendanceManager.Instance.NextSlotIndex;

        // 받지 못했으면 연출 없이 끝낸다.
        if (!_claimAttendanceUseCase.Execute()) return;

        // 방금 받은 칸의 체크를 튕긴다. 이전 Tween을 끊고 크기를 되돌린 뒤 재생한다.
        Transform check = _slots[slotIndex].Find("Check");
        check.DOKill();
        check.localScale = Vector3.one;
        check.DOPunchScale(Vector3.one * _punchScale, _punchDuration);
    }

    private void Refresh()
    {
        AttendanceManager manager = AttendanceManager.Instance;
        for (int i = 0; i < _slots.Length; i++)
        {
            Transform slot = _slots[i];
            AttendanceSlotState state = manager.GetSlotState(i);
            Currency reward = manager.GetReward(i).ToCurrency();
            bool isGold = reward.Type == CurrencyType.Gold;

            // 오늘 받을 칸은 강조를, 받은 칸은 체크를 켠다.
            slot.Find("Highlight").gameObject.SetActive(state == AttendanceSlotState.Ready);
            slot.Find("Check").gameObject.SetActive(state == AttendanceSlotState.Claimed);

            // 프리팹의 표기대로 "1일차\n+10 젬"과 수량을 적고, 재화 종류에 맞는 그림을 넣는다.
            slot.Find("Day").GetComponent<TextMeshProUGUI>().text = $"{i + 1}일차\n+{reward} {(isGold ? "골드" : "젬")}";
            slot.Find("Amount").GetComponent<TextMeshProUGUI>().text = reward.ToString();
            slot.Find("Coin").GetComponent<Image>().sprite = isGold ? _goldSprite : _gemSprite;
        }

        // 오늘 받을 수 있을 때만 수령 버튼을 누를 수 있게 하고 안내 문구를 바꾼다.
        bool canClaim = _claimAttendanceUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _claimLabel.text = canClaim ? "보상 수령" : "수령 완료";
        _messageText.text = canClaim ? "오늘 출석 보상을 받으세요." : "내일 다시 받을 수 있어요.";
    }
}
