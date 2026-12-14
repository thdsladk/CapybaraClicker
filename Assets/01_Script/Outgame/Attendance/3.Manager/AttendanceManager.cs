using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// 출석의 창구가 되는 싱글톤. 보상 테이블은 서버에서 받고(받지 못하면 SO의 값), 판정과 기록은 출석 서비스에 맡긴다. 서비스가 돌려준 스냅샷을 들고 있다가 바뀌면 OnAttendanceChanged로 알린다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 서버가 답하지 않을 때 기다리는 최대 시간(초).
    private const int RequestTimeoutSeconds = 5;

    [SerializeField] private AttendanceRewardTableSO _rewardTable;
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    // 서버에서 받지 못했을 때 쓰는 SO의 보상.
    private IReadOnlyList<Currency> _fallbackRewards;

    // 로그인한 계정의 출석 서비스. 로그인하지 않았거나 아직 만드는 중이면 null이다.
    private IAttendanceService _service;

    // 서비스를 만드는 일. RefreshAsync·ClaimAsync가 여러 번 기다릴 수 있게 Preserve로 묶어 둔다.
    private UniTask _serviceReady;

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

        // 서버에서 받지 못할 때 쓸 SO의 보상을 재화로 바꿔 둔다.
        _fallbackRewards = AttendanceRewardTable.ToCurrencies(_rewardTable.Rewards);

        // 로그인한 이메일이 없으면 경고하고 LoginScene을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (email == null)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");
            return;
        }

        // 서버의 보상 테이블을 받아 서비스를 만들기 시작한다.
        _serviceReady = CreateServiceAsync(email).Preserve();
    }

    public async Awaitable RefreshAsync()
    {
        // 서비스를 다 만들 때까지 기다린다. 서비스가 없으면 불러올 곳이 없다.
        await _serviceReady;
        if (_service == null) return;

        // 지금 시점의 상태를 받아 들고 구독자에게 알린다.
        Snapshot = await _service.LoadAsync();
        OnAttendanceChanged?.Invoke(Snapshot);
    }

    public async Awaitable<AttendanceClaimResult> ClaimAsync()
    {
        // 서비스를 다 만들 때까지 기다린다. 서비스가 없으면 받을 수 없다.
        await _serviceReady;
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

    private async UniTask CreateServiceAsync(string email)
    {
        // 1. 서버에 출석 보상 테이블을 요청한다. 받지 못하면 SO의 보상을 그대로 쓴다.
        IReadOnlyList<Currency> rewards = _fallbackRewards;
        using UnityWebRequest request = UnityWebRequest.Get(_rewardTableUrl);
        request.timeout = RequestTimeoutSeconds;

        try
        {
            // 2. 응답을 기다린다. UniTask로 기다리면 연결 실패와 400·500 응답이 예외로 온다.
            await request.SendWebRequest();

            // 3. JSON을 DTO로 읽고, 일차 순서로 놓아 재화로 바꾼다. 깨진 JSON, 빈 목록, 개수·종류·수량이 틀린 값은 ArgumentException 계열 예외로 온다.
            AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
            rewards = AttendanceRewardTable.ToCurrencies(table?.rewards?.OrderBy(reward => reward.day).ToList());
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogWarning($"출석 보상 테이블을 받지 못해 SO의 값을 씁니다: {exception.Result}, {exception.Error}");
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"서버의 출석 보상 테이블을 읽지 못해 SO의 값을 씁니다: {exception.Message}");
        }

        // 4. 기다리는 동안 매니저가 사라졌으면 만들지 않는다.
        if (this == null) return;

        // 5. 그 계정의 저장소와 기기 시각으로 판정하는 서비스를 만든다. 서버가 판정하게 되면 여기만 바꾼다.
        _service = new LocalAttendanceService(new PlayerPrefsAttendanceRepository(email), rewards, () => DateTime.Now);
    }
}
