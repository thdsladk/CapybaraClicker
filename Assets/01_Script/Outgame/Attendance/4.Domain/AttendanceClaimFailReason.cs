// 출석 보상을 받지 못한 이유.
public enum AttendanceClaimFailReason
{
    // 오늘 이미 받았다.
    AlreadyClaimed,

    // 출석 기록을 아직 불러오지 못했다. 로그인하지 않은 경우도 여기에 든다.
    NotLoaded,
}
