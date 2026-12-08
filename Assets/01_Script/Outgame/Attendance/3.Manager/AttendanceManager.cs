using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석의 창구가 되는 싱글톤. 판정과 기록은 출석 서비스에 맡기고, 서비스가 돌려준 스냅샷을 들고 있다가 바뀌면 OnAttendanceChanged로 알린다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 로그인한 계정의 출석 서비스. 로그인하지 않았으면 null이다.
    private IAttendanceService _service;

    // 마지막으로 받은 출석 상태. 아직 불러오지 않았으면 null이다.
    public AttendanceSnapshot Snapshot { get; private set; }

    // 출석 상태가 바뀌면 바뀐 뒤의 스냅샷을 알린다.
    public event Action<AttendanceSnapshot> OnAttendanceChanged;

    protected override void OnAwake()
    {
        // 테이블이 연결되지 않았으면 만들 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 보상이 한 바퀴의 칸 수만큼 있어야 한다.
        if (_rewardTable.Rewards.Count != Attendance.DaysPerCycle)
        {
            throw new InvalidOperationException(
                $"AttendanceRewardTable에 보상이 {Attendance.DaysPerCycle}개 있어야 합니다. 지금 개수: {_rewardTable.Rewards.Count}");
        }

        // 로그인한 이메일이 없으면 경고하고 LoginScene을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (email == null)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");
            return;
        }

        // 테이블의 보상을 재화로 바꾼다.
        List<Currency> rewards = new List<Currency>();
        foreach (AttendanceReward reward in _rewardTable.Rewards)
        {
            rewards.Add(reward.ToCurrency());
        }

        // 그 계정의 저장소와 기기 시각으로 판정하는 서비스를 만든다. 서버가 판정하게 되면 여기만 바꾼다.
        _service = new LocalAttendanceService(new PlayerPrefsAttendanceRepository(email), rewards, () => DateTime.Now);
    }

    public async Awaitable RefreshAsync()
    {
        // 서비스가 없으면 불러올 곳이 없다.
        if (_service == null) return;

        // 지금 시점의 상태를 받아 들고 구독자에게 알린다.
        Snapshot = await _service.LoadAsync();
        OnAttendanceChanged?.Invoke(Snapshot);
    }

    public async Awaitable<AttendanceClaimResult> ClaimAsync()
    {
        // 서비스가 없으면 받을 수 없다.
        if (_service == null) return AttendanceClaimResult.Fail(AttendanceClaimFailReason.NotLoaded, null);

        // 서비스에 수령을 맡긴다. 실패해도 서비스가 다시 판정한 상태로 바꿔 든다.
        AttendanceClaimResult result = await _service.ClaimAsync();
        if (result.Snapshot != null)
        {
            Snapshot = result.Snapshot;
            OnAttendanceChanged?.Invoke(Snapshot);
        }

        return result;
    }
}
