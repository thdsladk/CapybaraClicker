using System;
using Cysharp.Threading.Tasks;
using NUnit.Framework;

public class PlayerDataAutoSaverTests
{
    // 저장 함수가 불린 횟수와, 다음 저장의 결과.
    private int _saveCount;
    private bool _saveResult;

    // 값이 있으면 저장이 바로 끝나지 않고 이 결과를 기다린다. 전송 중인 상황을 만든다.
    private UniTaskCompletionSource<bool> _pendingSave;

    private int _failedCount;
    private PlayerDataAutoSaver _autoSaver;

    [SetUp]
    public void SetUp()
    {
        _saveCount = 0;
        _saveResult = true;
        _pendingSave = null;
        _failedCount = 0;
        _autoSaver = new PlayerDataAutoSaver(() =>
        {
            _saveCount++;
            return _pendingSave != null ? _pendingSave.Task : UniTask.FromResult(_saveResult);
        });
        _autoSaver.OnSaveFailed += () => _failedCount++;
    }

    [Test]
    public void 바뀐_것이_없으면_시간이_지나도_저장하지_않는다()
    {
        // 실행: 변경 없이 10초를 보낸다.
        _autoSaver.Tick(10f);

        // 확인: 저장하지 않는다.
        Assert.That(_saveCount, Is.EqualTo(0));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.False);
    }

    [Test]
    public void 일반_변경은_3초가_되기_전에는_저장하지_않는다()
    {
        // 준비: 일반 변경을 알린다.
        _autoSaver.MarkChanged(false);

        // 실행: 2.9초를 보낸다.
        _autoSaver.Tick(2.9f);

        // 확인: 아직 저장하지 않고 변경이 남아 있다.
        Assert.That(_saveCount, Is.EqualTo(0));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void 일반_변경은_3초_뒤에_한_번_저장한다()
    {
        // 준비: 일반 변경을 알린다.
        _autoSaver.MarkChanged(false);

        // 실행: 3초를 보내고 더 기다린다.
        _autoSaver.Tick(3f);
        _autoSaver.Tick(10f);

        // 확인: 한 번만 저장하고 남은 변경이 없다.
        Assert.That(_saveCount, Is.EqualTo(1));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.False);
    }

    [Test]
    public void 변경이_이어지면_마지막_변경_3초_뒤에_저장한다()
    {
        // 준비: 2초 간격으로 두 번 바꾼다.
        _autoSaver.MarkChanged(false);
        _autoSaver.Tick(2f);
        _autoSaver.MarkChanged(false);

        // 실행 · 확인: 첫 변경에서 4초가 지나도 마지막 변경에서 2초뿐이면 저장하지 않는다.
        _autoSaver.Tick(2f);
        Assert.That(_saveCount, Is.EqualTo(0));

        // 실행 · 확인: 마지막 변경에서 3초가 되면 저장한다.
        _autoSaver.Tick(1f);
        Assert.That(_saveCount, Is.EqualTo(1));
    }

    [Test]
    public void 변경이_멈추지_않으면_1분마다_한_번씩_저장한다()
    {
        // 준비 · 실행 · 확인: 연타처럼 1초마다 바꾸면 59초까지는 저장하지 않는다.
        ChangeEverySecond(59);
        Assert.That(_saveCount, Is.EqualTo(0));

        // 실행 · 확인: 1분이 되면 저장한다.
        ChangeEverySecond(1);
        Assert.That(_saveCount, Is.EqualTo(1));

        // 실행 · 확인: 저장한 뒤에는 1분을 처음부터 다시 잰다.
        ChangeEverySecond(59);
        Assert.That(_saveCount, Is.EqualTo(1));
        ChangeEverySecond(1);
        Assert.That(_saveCount, Is.EqualTo(2));
    }

    [Test]
    public void 재시도를_기다리는_동안_일반_변경이_이어져도_간격을_지킨다()
    {
        // 준비: 첫 저장을 실패시킨다.
        FailFirstSave();

        // 실행: 1초마다 바꾸며 3초를 보낸다.
        ChangeEverySecond(3);

        // 확인: 재시도가 미뤄지지 않는다.
        Assert.That(_saveCount, Is.EqualTo(2));
    }

    [Test]
    public void 급한_변경은_다음_프레임에_바로_저장한다()
    {
        // 준비: 젬처럼 급한 변경을 알린다.
        _autoSaver.MarkChanged(true);

        // 실행: 한 프레임만 보낸다.
        _autoSaver.Tick(0.016f);

        // 확인: 3초를 기다리지 않는다.
        Assert.That(_saveCount, Is.EqualTo(1));
    }

    [Test]
    public void 일반_변경을_기다리다_급한_변경이_오면_한_번에_저장한다()
    {
        // 준비: 일반 변경 1초 뒤에 급한 변경을 알린다.
        _autoSaver.MarkChanged(false);
        _autoSaver.Tick(1f);
        _autoSaver.MarkChanged(true);

        // 실행: 한 프레임을 보내고 더 기다린다.
        _autoSaver.Tick(0.016f);
        _autoSaver.Tick(10f);

        // 확인: 두 변경을 합쳐 한 번만 저장한다.
        Assert.That(_saveCount, Is.EqualTo(1));
    }

    [Test]
    public void 전송_중에는_저장을_겹쳐_보내지_않는다()
    {
        // 준비: 첫 저장을 전송 중인 상태로 둔다.
        _pendingSave = new UniTaskCompletionSource<bool>();
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(0.016f);

        // 실행: 전송 중에 급한 변경을 알리고 오래 기다린다.
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(10f);

        // 확인: 첫 저장만 나갔다.
        Assert.That(_saveCount, Is.EqualTo(1));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void 전송_중에_생긴_급한_변경은_끝난_뒤_바로_저장한다()
    {
        // 준비: 전송 중에 급한 변경을 알린다.
        _pendingSave = new UniTaskCompletionSource<bool>();
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(0.016f);
        _autoSaver.MarkChanged(true);

        // 실행: 첫 저장을 끝내고 한 프레임을 보낸다.
        UniTaskCompletionSource<bool> first = _pendingSave;
        _pendingSave = null;
        first.TrySetResult(true);
        _autoSaver.Tick(0.016f);

        // 확인: 전송 중의 변경을 잃지 않고 다시 저장한다.
        Assert.That(_saveCount, Is.EqualTo(2));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.False);
    }

    [Test]
    public void 저장에_실패하면_3초_6초_9초_간격으로_다시_시도한다()
    {
        // 준비: 첫 저장을 실패시킨다.
        FailFirstSave();

        // 실행 · 확인: 간격이 차기 전에는 보내지 않고, 차면 한 번 보낸다.
        _autoSaver.Tick(2.9f);
        Assert.That(_saveCount, Is.EqualTo(1));
        _autoSaver.Tick(0.2f);
        Assert.That(_saveCount, Is.EqualTo(2));

        _autoSaver.Tick(5.9f);
        Assert.That(_saveCount, Is.EqualTo(2));
        _autoSaver.Tick(0.2f);
        Assert.That(_saveCount, Is.EqualTo(3));

        _autoSaver.Tick(8.9f);
        Assert.That(_saveCount, Is.EqualTo(3));
        Assert.That(_failedCount, Is.EqualTo(0));
        _autoSaver.Tick(0.2f);
        Assert.That(_saveCount, Is.EqualTo(4));
    }

    [Test]
    public void 세_번째_재시도까지_실패하면_한_번_알리고_더_저장하지_않는다()
    {
        // 준비: 첫 저장과 재시도 세 번을 모두 실패시킨다.
        FailFirstSave();
        _autoSaver.Tick(3f);
        _autoSaver.Tick(6f);
        _autoSaver.Tick(9f);

        // 실행: 그 뒤에 변경이 더 생기고 시간이 지난다.
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(100f);

        // 확인: 실패를 한 번만 알리고 요청은 4번에서 멈춘다.
        Assert.That(_failedCount, Is.EqualTo(1));
        Assert.That(_saveCount, Is.EqualTo(4));
    }

    [Test]
    public void 재시도를_기다리는_동안_급한_변경이_와도_간격을_지킨다()
    {
        // 준비: 첫 저장을 실패시킨다.
        FailFirstSave();

        // 실행: 기다리는 동안 급한 변경을 알린다.
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(1f);

        // 확인: 바로 보내지 않고 3초가 차면 보낸다.
        Assert.That(_saveCount, Is.EqualTo(1));
        _autoSaver.Tick(2f);
        Assert.That(_saveCount, Is.EqualTo(2));
    }

    [Test]
    public void 재시도에_성공하면_실패_횟수를_처음으로_되돌린다()
    {
        // 준비: 두 번 실패한 뒤 성공시킨다.
        FailFirstSave();
        _autoSaver.Tick(3f);
        _saveResult = true;
        _autoSaver.Tick(6f);

        // 실행: 새 변경의 저장을 다시 실패시키고 3초를 보낸다.
        _saveResult = false;
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(0.016f);
        _autoSaver.Tick(3f);

        // 확인: 간격이 3초부터 다시 시작해 재시도가 나간다.
        Assert.That(_saveCount, Is.EqualTo(5));
        Assert.That(_failedCount, Is.EqualTo(0));
    }

    [Test]
    public void 저장_함수가_예외를_던져도_실패로_보고_다시_시도한다()
    {
        // 준비: 예외를 던지는 저장 함수를 넣는다.
        int count = 0;
        PlayerDataAutoSaver autoSaver = new PlayerDataAutoSaver(() =>
        {
            count++;
            throw new InvalidOperationException("저장 실패");
        });
        autoSaver.MarkChanged(true);

        // 실행: 첫 저장과 재시도 하나를 보낸다.
        autoSaver.Tick(0.016f);
        autoSaver.Tick(3f);

        // 확인: 멈추지 않고 다시 시도한다.
        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public void 바로_저장하라고_하면_3초를_기다리지_않는다()
    {
        // 준비: 일반 변경을 알린다.
        _autoSaver.MarkChanged(false);

        // 실행: 나갈 때처럼 바로 저장한다.
        _autoSaver.FlushAsync().GetAwaiter().GetResult();

        // 확인: 저장되고 남은 변경이 없다.
        Assert.That(_saveCount, Is.EqualTo(1));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.False);
    }

    [Test]
    public void 바뀐_것이_없으면_바로_저장하라고_해도_보내지_않는다()
    {
        // 실행: 변경 없이 바로 저장한다.
        _autoSaver.FlushAsync().GetAwaiter().GetResult();

        // 확인: 요청하지 않는다.
        Assert.That(_saveCount, Is.EqualTo(0));
    }

    [Test]
    public void 재시도_중에_나가며_한_저장은_실패해도_재시도_횟수에_넣지_않는다()
    {
        // 준비: 첫 저장을 실패시킨다.
        FailFirstSave();

        // 실행: 홈으로 여러 번 나가며 저장을 실패시킨다.
        for (int i = 0; i < 5; i++)
        {
            _autoSaver.FlushAsync().GetAwaiter().GetResult();
        }

        // 확인: 정해진 재시도를 다 쓰기 전에는 실패를 알리지 않고, 변경은 남아 있다.
        Assert.That(_failedCount, Is.EqualTo(0));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void 멈춘_뒤에는_변경이_있어도_저장하지_않는다()
    {
        // 준비: 변경이 남은 채로 멈춘다.
        _autoSaver.MarkChanged(false);
        _autoSaver.Stop();

        // 실행: 변경을 더 알리고 시간을 보낸다.
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(10f);
        _autoSaver.FlushAsync().GetAwaiter().GetResult();

        // 확인: 저장하지 않는다.
        Assert.That(_saveCount, Is.EqualTo(0));
        Assert.That(_autoSaver.HasUnsavedChanges, Is.False);
    }

    private void ChangeEverySecond(int seconds)
    {
        // 1초마다 일반 변경을 알리며 시간을 보낸다.
        for (int i = 0; i < seconds; i++)
        {
            _autoSaver.MarkChanged(false);
            _autoSaver.Tick(1f);
        }
    }

    private void FailFirstSave()
    {
        // 급한 변경을 알리고 첫 저장을 실패시킨다.
        _saveResult = false;
        _autoSaver.MarkChanged(true);
        _autoSaver.Tick(0.016f);
    }
}
