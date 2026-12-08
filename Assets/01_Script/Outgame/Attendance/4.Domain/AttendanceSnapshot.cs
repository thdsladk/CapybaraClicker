using System;
using System.Collections.Generic;

// 출석 서비스가 판정을 마친 뒤 돌려주는 읽기 전용 출석 상태. 화면은 이 값만 보고 그린다.
public class AttendanceSnapshot
{
    // 칸마다의 상태. 0번이 1일차다.
    public IReadOnlyList<AttendanceSlotState> SlotStates { get; }

    // 칸마다 받을 보상. 0번이 1일차다.
    public IReadOnlyList<Currency> Rewards { get; }

    // 오늘 받을 수 있는지.
    public bool CanClaim { get; }

    // 다음에 받을 칸의 번호(0부터).
    public int NextSlotIndex { get; }

    public AttendanceSnapshot(IReadOnlyList<AttendanceSlotState> slotStates, IReadOnlyList<Currency> rewards, bool canClaim, int nextSlotIndex)
    {
        // 칸 상태가 없으면 만들 수 없다.
        if (slotStates == null)
        {
            throw new ArgumentNullException(nameof(slotStates), "칸 상태가 없습니다.");
        }

        // 칸 상태와 보상은 한 바퀴의 칸 수만큼 있어야 한다.
        if (slotStates.Count != Attendance.DaysPerCycle)
        {
            throw new ArgumentException($"칸 상태는 {Attendance.DaysPerCycle}개여야 합니다.", nameof(slotStates));
        }

        // 보상이 없으면 만들 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "보상이 없습니다.");
        }

        if (rewards.Count != Attendance.DaysPerCycle)
        {
            throw new ArgumentException($"보상은 {Attendance.DaysPerCycle}개여야 합니다.", nameof(rewards));
        }

        // 다음 칸 번호는 0부터 한 바퀴 안이다.
        if (nextSlotIndex < 0 || nextSlotIndex >= Attendance.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(nextSlotIndex), nextSlotIndex, $"다음 칸 번호는 0부터 {Attendance.DaysPerCycle - 1}까지입니다.");
        }

        SlotStates = slotStates;
        Rewards = rewards;
        CanClaim = canClaim;
        NextSlotIndex = nextSlotIndex;
    }
}
