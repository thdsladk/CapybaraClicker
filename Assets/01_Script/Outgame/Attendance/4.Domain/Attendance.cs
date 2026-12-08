using System;

// 받은 칸 수와 마지막 수령 날짜로 출석 규칙을 계산하는 엔티티. 빠진 날이 있어도 다음 칸을 받는 누적 출석이며 7칸이 한 바퀴다.
public class Attendance
{
    public const int DaysPerCycle = 7;

    // 처음부터 지금까지 받은 칸 수. 바퀴가 돌아도 줄지 않는다.
    public int ClaimedCount { get; private set; }

    // 마지막으로 받은 날짜. 한 번도 받지 않았으면 null이다.
    public DateTime? LastClaimDate { get; private set; }

    // 다음에 받을 칸의 번호(0부터).
    public int NextSlotIndex => ClaimedCount % DaysPerCycle;

    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수는 음수일 수 없다.
        if (claimedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, "받은 칸 수는 0 이상이어야 합니다.");
        }

        // 날짜만 남기고 시각은 버린다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime now)
    {
        // 한 번도 받지 않았으면 받을 수 있다.
        if (LastClaimDate == null)
        {
            return true;
        }

        // 오늘이 마지막 수령 날짜보다 뒤일 때만 받는다. 시간을 되돌려 과거가 되어도 받지 못한다.
        return now.Date > LastClaimDate.Value;
    }

    public AttendanceSlotState GetSlotState(int slotIndex, DateTime now)
    {
        // 칸 번호는 0부터 한 바퀴 안이어야 한다.
        if (slotIndex < 0 || slotIndex >= DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex), slotIndex, $"칸 번호는 0부터 {DaysPerCycle - 1}까지입니다.");
        }

        // 이번 바퀴에서 받은 칸 수를 센다.
        int claimedInCycle = ClaimedCount % DaysPerCycle;

        // 7일차를 받은 날에는 날이 바뀔 때까지 7칸을 모두 받은 칸으로 보인다.
        bool canClaim = CanClaim(now);
        if (claimedInCycle == 0 && ClaimedCount > 0 && !canClaim)
        {
            claimedInCycle = DaysPerCycle;
        }

        // 받은 칸 수보다 앞이면 받은 칸이다.
        if (slotIndex < claimedInCycle)
        {
            return AttendanceSlotState.Claimed;
        }

        // 다음 칸이고 오늘 받을 수 있으면 받을 칸이다.
        if (slotIndex == claimedInCycle && canClaim)
        {
            return AttendanceSlotState.Ready;
        }

        return AttendanceSlotState.Locked;
    }

    public bool TryClaim(DateTime now)
    {
        // 오늘 이미 받았으면 받지 않고 실패로 돌려준다.
        if (!CanClaim(now))
        {
            return false;
        }

        // 받은 칸 수를 하나 늘리고 오늘 날짜를 적는다.
        ClaimedCount++;
        LastClaimDate = now.Date;
        return true;
    }
}
