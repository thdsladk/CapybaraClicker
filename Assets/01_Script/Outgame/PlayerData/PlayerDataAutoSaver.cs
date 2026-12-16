using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 플레이어 데이터를 언제 저장할지 정하는 클래스. 마지막 변경에서 3초가 지나면 모아서 저장하고, 변경이 계속 이어져도 1분이 지나면 저장한다. 급한 변경은 바로 저장한다. 실패하면 간격을 늘려 다시 시도하고, 끝내 실패하면 OnSaveFailed로 알린다.
public class PlayerDataAutoSaver
{
    // 마지막 변경이 생긴 뒤 저장하기까지 기다리는 시간(초).
    private const float SaveDelay = 3f;

    // 변경이 멈추지 않을 때 저장을 미룰 수 있는 최대 시간(초). 저장하지 않은 첫 변경부터 잰다.
    private const float MaxSaveDelay = 60f;

    // 저장에 실패한 뒤 다시 시도하는 횟수와 간격(초). N번째 재시도는 N × 간격만큼 기다린다.
    private const int MaxRetryCount = 3;
    private const float RetryInterval = 3f;

    // 실제로 저장하는 함수. 성공하면 true를 돌려준다.
    private readonly Func<UniTask<bool>> _save;

    // 아직 보내지 않은 변경이 있는지, 그 변경이 바로 저장할 급한 것인지.
    private bool _isChanged;
    private bool _isUrgent;

    // 전송 중이면 true. 늦게 도착한 예전 값이 새 값을 덮지 않도록 요청을 겹쳐 보내지 않는다.
    private bool _isSaving;

    // 멈췄거나 끝내 실패했으면 true. 더는 저장하지 않는다.
    private bool _isStopped;

    // 다음 저장까지 남은 시간(초), 저장하지 않은 첫 변경부터 흐른 시간(초), 이어서 실패한 횟수.
    private float _remainingTime;
    private float _unsavedTime;
    private int _failCount;

    // 마지막 재시도까지 실패했음을 한 번 알린다.
    public event Action OnSaveFailed;

    public bool HasUnsavedChanges => !_isStopped && (_isChanged || _isSaving);

    public PlayerDataAutoSaver(Func<UniTask<bool>> save)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
    }

    public void MarkChanged(bool isUrgent)
    {
        if (_isStopped) return;

        // 재시도를 기다리는 중이 아니면 바뀔 때마다 3초를 새로 잰다. 재시도는 정해진 간격을 지킨다.
        bool isWaitingRetry = _failCount > 0 && !_isSaving;
        if (!isWaitingRetry) _remainingTime = SaveDelay;

        // 저장하지 않은 첫 변경이면 최대 시간도 처음부터 잰다.
        if (!_isChanged) _unsavedTime = 0f;

        _isChanged = true;
        _isUrgent |= isUrgent;
    }

    public void Tick(float deltaTime)
    {
        // 멈췄거나 저장할 것이 없으면 시간을 재지 않는다.
        if (_isStopped || !_isChanged) return;

        // 전송 중이면 시간만 재고, 끝난 뒤에 보낸다.
        _remainingTime -= deltaTime;
        _unsavedTime += deltaTime;
        if (_isSaving) return;

        // 급한 변경이거나 최대 시간이 지났으면 더 기다리지 않는다. 재시도를 기다리는 중이면 간격을 지킨다.
        bool canSkipDelay = _failCount == 0 && (_isUrgent || _unsavedTime >= MaxSaveDelay);
        if (_remainingTime > 0f && !canSkipDelay) return;

        SaveAsync(true).Forget();
    }

    // 게임을 나갈 때처럼 남은 변경을 기다리지 않고 저장한다.
    public async UniTask FlushAsync()
    {
        // 전송 중인 요청이 있으면 먼저 끝나기를 기다린다.
        if (_isSaving) await UniTask.WaitWhile(() => _isSaving);

        if (_isStopped || !_isChanged) return;

        await SaveAsync(false);
    }

    // 남은 변경을 버리고 더는 저장하지 않는다.
    public void Stop()
    {
        _isStopped = true;
    }

    private async UniTask SaveAsync(bool isRetryCounted)
    {
        // 지금까지의 변경을 보낸다. 전송 중에 생기는 변경은 다음 저장으로 넘어간다.
        _isSaving = true;
        _isChanged = false;
        _isUrgent = false;

        bool isSuccess;
        try
        {
            isSuccess = await _save();
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"플레이어 데이터를 저장하는 중 오류가 났습니다: {exception.Message}");
            isSuccess = false;
        }

        _isSaving = false;

        // 기다리는 동안 멈췄으면 결과를 쓰지 않는다.
        if (_isStopped) return;

        if (isSuccess)
        {
            _failCount = 0;
            return;
        }

        // 나가며 한 저장은 재시도 횟수에 넣지 않는다. 다만 첫 실패면 재시도를 시작하도록 1로 센다.
        if (isRetryCounted || _failCount == 0) _failCount++;

        // 재시도를 모두 썼으면 멈추고 알린다.
        if (_failCount > MaxRetryCount)
        {
            _isStopped = true;
            OnSaveFailed?.Invoke();
            return;
        }

        // 보내지 못한 변경을 되살리고, 실패한 횟수만큼 늘린 간격 뒤에 다시 시도한다.
        _isChanged = true;
        _remainingTime = _failCount * RetryInterval;
        Debug.LogWarning($"플레이어 데이터를 저장하지 못해 {_remainingTime}초 뒤에 다시 시도합니다 ({_failCount}/{MaxRetryCount}).");
    }
}
