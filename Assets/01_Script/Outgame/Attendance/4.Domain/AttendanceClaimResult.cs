// 출석 보상 수령의 결과. 성공하면 받은 보상과 받은 뒤의 출석 상태를 함께 담는다.
public class AttendanceClaimResult
{
    public bool IsSuccess { get; }
    public AttendanceClaimFailReason? FailReason { get; }

    // 받은 보상. 실패했으면 의미가 없다.
    public Currency Reward { get; }

    // 수령을 시도한 뒤의 출석 상태. 불러오지 못했으면 null이다.
    public AttendanceSnapshot Snapshot { get; }

    private AttendanceClaimResult(bool isSuccess, AttendanceClaimFailReason? failReason, Currency reward, AttendanceSnapshot snapshot)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Reward = reward;
        Snapshot = snapshot;
    }

    public static AttendanceClaimResult Success(Currency reward, AttendanceSnapshot snapshot)
    {
        return new AttendanceClaimResult(true, null, reward, snapshot);
    }

    public static AttendanceClaimResult Fail(AttendanceClaimFailReason reason, AttendanceSnapshot snapshot)
    {
        return new AttendanceClaimResult(false, reason, default, snapshot);
    }
}
