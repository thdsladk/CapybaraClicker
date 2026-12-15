using Cysharp.Threading.Tasks;

// 출석 상태를 판정하고 보상 수령을 기록하는 출석 서비스의 약속. 지금은 기기 시각으로 판정하는 LocalAttendanceService를 쓰고, 서버가 판정하게 되면 구현체만 바꾼다.
public interface IAttendanceService
{
    // 지금 시점의 출석 상태를 판정해 돌려준다.
    UniTask<AttendanceSnapshot> LoadAsync();

    // 오늘 보상을 받았다고 기록하고, 받은 보상과 받은 뒤의 상태를 돌려준다. 재화는 주지 않는다.
    UniTask<AttendanceClaimResult> ClaimAsync();
}
