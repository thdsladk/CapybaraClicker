using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창(UI_AttendancePopup 프리팹)을 그리는 UI 클래스. AttendanceManager의 스냅샷으로 칸마다 보상과 상태(받음·받을 칸·잠김)를 보이고, 수령 버튼으로 오늘 보상을 받는다.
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

    // 수령 요청을 기다리는 중이면 true. 그동안 버튼을 다시 누르지 못하게 한다.
    private bool _isClaiming;

    private void Awake()
    {
        // 처음 켜질 때 한 번 버튼에 처리 함수를 건다.
        _claimAttendanceUseCase = new ClaimAttendanceUseCase();
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 창이 열릴 때마다 출석 변경을 구독하고, 들고 있던 상태로 먼저 그린 뒤 지금 시점의 상태를 다시 받는다.
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh(AttendanceManager.Instance.Snapshot);
        LoadSnapshot();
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

    private async void LoadSnapshot()
    {
        // 받은 상태는 OnAttendanceChanged로 들어와 다시 그린다.
        await AttendanceManager.Instance.RefreshAsync();
    }

    private async void OnClaimButtonClicked()
    {
        // 이미 요청 중이면 넘긴다.
        if (_isClaiming) return;

        // 요청하는 동안 버튼을 잠근다.
        _isClaiming = true;
        _claimButton.interactable = false;

        AttendanceClaimResult result = await _claimAttendanceUseCase.ExecuteAsync();
        _isClaiming = false;

        // 기다리는 동안 창이 사라졌으면 그릴 곳이 없다.
        if (this == null) return;

        // 잠금을 푼 상태로 다시 그린다.
        Refresh(AttendanceManager.Instance.Snapshot);

        // 받지 못했으면 연출 없이 끝낸다.
        if (!result.IsSuccess) return;

        // 방금 받은 칸의 체크를 튕긴다. 받은 칸은 받은 뒤 다음 칸의 바로 앞 칸이다.
        int slotIndex = (result.Snapshot.NextSlotIndex + Attendance.DaysPerCycle - 1) % Attendance.DaysPerCycle;
        Transform check = _slots[slotIndex].Find("Check");
        check.DOKill();
        check.localScale = Vector3.one;
        check.DOPunchScale(Vector3.one * _punchScale, _punchDuration);
    }

    private void Refresh(AttendanceSnapshot snapshot)
    {
        // 아직 불러오지 않았으면 버튼만 잠그고 기다린다.
        if (snapshot == null)
        {
            _claimButton.interactable = false;
            return;
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            Transform slot = _slots[i];
            AttendanceSlotState state = snapshot.SlotStates[i];
            Currency reward = snapshot.Rewards[i];
            bool isGold = reward.Type == CurrencyType.Gold;

            // 오늘 받을 칸은 강조를, 받은 칸은 체크를 켠다.
            slot.Find("Highlight").gameObject.SetActive(state == AttendanceSlotState.Ready);
            slot.Find("Check").gameObject.SetActive(state == AttendanceSlotState.Claimed);

            // 프리팹의 표기대로 "1일차\n+10 젬"과 수량을 적고, 재화 종류에 맞는 그림을 넣는다.
            slot.Find("Day").GetComponent<TextMeshProUGUI>().text = $"{i + 1}일차\n+{reward} {(isGold ? "골드" : "젬")}";
            slot.Find("Amount").GetComponent<TextMeshProUGUI>().text = reward.ToString();
            slot.Find("Coin").GetComponent<Image>().sprite = isGold ? _goldSprite : _gemSprite;
        }

        // 오늘 받을 수 있고 요청 중이 아닐 때만 수령 버튼을 누를 수 있게 하고 안내 문구를 바꾼다.
        bool canClaim = _claimAttendanceUseCase.CanExecute();
        _claimButton.interactable = canClaim && !_isClaiming;
        _claimLabel.text = canClaim ? "보상 수령" : "수령 완료";
        _messageText.text = canClaim ? "오늘 출석 보상을 받으세요." : "내일 다시 받을 수 있어요.";
    }
}
