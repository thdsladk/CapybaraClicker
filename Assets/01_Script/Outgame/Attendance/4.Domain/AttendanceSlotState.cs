// 출석 창 한 칸의 상태.
public enum AttendanceSlotState
{
    // 이번 바퀴에서 이미 받은 칸
    Claimed,

    // 오늘 받을 수 있는 칸
    Ready,

    // 아직 받을 수 없는 칸
    Locked,
}
