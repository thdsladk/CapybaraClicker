using Cysharp.Threading.Tasks;

// 시나리오
// "오늘 출석 보상을 받는다"처럼 출석과 재화가 협력하는 책임

public class ClaimAttendanceUseCase
{
    // 실행 가능 여부. 마지막으로 받은 스냅샷 기준이며, 실제 판정은 실행할 때 서비스가 다시 한다.
    public bool CanExecute()
    {
        var snapshot = AttendanceManager.Instance.Snapshot;
        return snapshot != null && snapshot.CanClaim;
    }

    // 실행
    public async UniTask<AttendanceClaimResult> ExecuteAsync()
    {
        // 불러온 상태가 없으면 받을 수 없다.
        if (AttendanceManager.Instance.Snapshot == null) return AttendanceClaimResult.Fail(AttendanceClaimFailReason.NotLoaded, null);

        // 서비스가 지금 시각으로 다시 판정하고, 중복 지급을 막도록 출석 기록을 먼저 저장한다.
        var result = await AttendanceManager.Instance.ClaimAsync();
        if (!result.IsSuccess) return result;

        // 받은 보상을 준다.
        CurrencyManager.Instance.Add(result.Reward);
        return result;
    }
}
