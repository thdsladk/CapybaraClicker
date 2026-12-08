// 시나리오
// "오늘 출석 보상을 받는다"처럼 출석과 재화가 협력하는 책임

public class ClaimAttendanceUseCase
{
    // 실행 가능 여부
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaim;
    }

    // 실행
    public bool Execute()
    {
        // 날짜를 다시 확인한다. 창을 연 뒤 날이 바뀌었어도 지금 날짜로 판단한다.
        if (!CanExecute()) return false;

        // 받기 전에 이번에 받을 칸의 보상을 읽어 둔다.
        var reward = AttendanceManager.Instance.GetReward(AttendanceManager.Instance.NextSlotIndex).ToCurrency();

        // 중복 지급을 막도록 출석 기록을 먼저 저장한다.
        if (!AttendanceManager.Instance.TryClaim()) return false;

        // 보상을 준다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
