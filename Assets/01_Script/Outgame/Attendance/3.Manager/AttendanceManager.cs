using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석의 창구가 되는 싱글톤. 로그인한 계정의 저장소에서 출석 기록을 불러오고, 오늘 보상을 받으면 저장한 뒤 OnAttendanceChanged로 알린다. 날짜는 기기 현지 시각으로 판단한다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;

    // 로그인한 계정의 저장소. 로그인하지 않았으면 null이다.
    private IAttendanceRepository _repository;

    // 출석 기록이 바뀌면 알린다.
    public event Action OnAttendanceChanged;

    public bool CanClaim => _attendance.CanClaim(DateTime.Now);

    public int NextSlotIndex => _attendance.NextSlotIndex;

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

        // 로그인한 이메일이 있으면 그 계정의 저장소를 만들고, 없으면 경고하고 LoginScene을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (email != null)
        {
            _repository = new PlayerPrefsAttendanceRepository(email);
        }
        else
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");
        }

        // 저장된 기록으로 시작한다. 저장소가 없으면 받은 적 없는 상태로 시작한다.
        _attendance = _repository != null ? _repository.Load() : new Attendance(0, null);
    }

    public AttendanceReward GetReward(int slotIndex)
    {
        return _rewardTable.Rewards[slotIndex];
    }

    public AttendanceSlotState GetSlotState(int slotIndex)
    {
        return _attendance.GetSlotState(slotIndex, DateTime.Now);
    }

    public bool TryClaim()
    {
        // 오늘 이미 받았으면 실패로 돌려준다.
        if (!_attendance.TryClaim(DateTime.Now))
        {
            return false;
        }

        // 바뀐 기록을 저장하고 구독자에게 알린다. 저장소가 없으면 저장하지 않는다.
        _repository?.Save(_attendance);
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
