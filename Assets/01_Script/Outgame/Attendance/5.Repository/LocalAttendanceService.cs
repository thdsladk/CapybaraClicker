using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 기기 시각으로 출석을 판정하고 저장소에 기록하는 IAttendanceService 구현. 바로 끝나지만 서버 구현과 모양을 맞추려고 UniTask로 돌려준다.
public class LocalAttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _repository;
    private readonly IReadOnlyList<Currency> _rewards;
    private readonly Func<DateTime> _now;
    private readonly Attendance _attendance;

    public LocalAttendanceService(IAttendanceRepository repository, IReadOnlyList<Currency> rewards, Func<DateTime> now)
    {
        // 저장소가 없으면 만들 수 없다.
        if (repository == null)
        {
            throw new ArgumentNullException(nameof(repository), "저장소가 없습니다.");
        }

        // 시계가 없으면 만들 수 없다.
        if (now == null)
        {
            throw new ArgumentNullException(nameof(now), "시계가 없습니다.");
        }

        // 보상이 없으면 만들 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "보상이 없습니다.");
        }

        // 보상은 한 바퀴의 칸 수만큼 있어야 한다.
        if (rewards.Count != Attendance.DaysPerCycle)
        {
            throw new ArgumentException($"보상은 {Attendance.DaysPerCycle}개여야 합니다.", nameof(rewards));
        }

        // 저장소·보상·시계를 기억하고 저장된 출석 기록을 불러온다.
        _repository = repository;
        _now = now;
        _rewards = rewards;
        _attendance = _repository.Load();
    }

    public UniTask<AttendanceSnapshot> LoadAsync()
    {
        // 지금 시각으로 판정한 상태를 바로 끝난 UniTask로 돌려준다.
        return UniTask.FromResult(CreateSnapshot(_now()));
    }

    public UniTask<AttendanceClaimResult> ClaimAsync()
    {
        // 받기 전에 이번에 받을 칸을 기억해 둔다.
        DateTime now = _now();
        int slotIndex = _attendance.NextSlotIndex;

        // 오늘 이미 받았으면 기록하지 않고 실패로 돌려준다.
        if (!_attendance.TryClaim(now))
        {
            return UniTask.FromResult(AttendanceClaimResult.Fail(AttendanceClaimFailReason.AlreadyClaimed, CreateSnapshot(now)));
        }

        // 바뀐 기록을 저장하고 받은 보상과 받은 뒤의 상태를 돌려준다.
        _repository.Save(_attendance);
        return UniTask.FromResult(AttendanceClaimResult.Success(_rewards[slotIndex], CreateSnapshot(now)));
    }

    private AttendanceSnapshot CreateSnapshot(DateTime now)
    {
        // 칸마다 지금 시각의 상태를 판정해 스냅샷으로 묶는다.
        var slotStates = new AttendanceSlotState[Attendance.DaysPerCycle];
        for (int i = 0; i < slotStates.Length; i++)
        {
            slotStates[i] = _attendance.GetSlotState(i, now);
        }

        return new AttendanceSnapshot(slotStates, _rewards, _attendance.CanClaim(now), _attendance.NextSlotIndex);
    }
}
