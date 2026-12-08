using System;
using System.Collections.Generic;
using NUnit.Framework;

public class LocalAttendanceServiceTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 8, 15, 30, 0);

    private static readonly IReadOnlyList<Currency> Rewards = new List<Currency>
    {
        new Currency(CurrencyType.Gem, 10),
        new Currency(CurrencyType.Gem, 10),
        new Currency(CurrencyType.Gold, 500),
        new Currency(CurrencyType.Gem, 10),
        new Currency(CurrencyType.Gem, 10),
        new Currency(CurrencyType.Gem, 10),
        new Currency(CurrencyType.Gem, 30),
    };

    private FakeRepository _repository;
    private DateTime _now;
    private LocalAttendanceService _service;

    [SetUp]
    public void SetUp()
    {
        // 기록이 없는 저장소와 오늘 시각으로 서비스를 만든다.
        _repository = new FakeRepository(new Attendance(0, null));
        _now = Today;
        _service = new LocalAttendanceService(_repository, Rewards, () => _now);
    }

    [Test]
    public void 처음_불러오면_일일차가_받을_칸이다()
    {
        // 실행: 상태를 불러온다.
        AttendanceSnapshot snapshot = _service.LoadAsync().GetAwaiter().GetResult();

        // 확인: 받을 수 있고 0번 칸이 받을 칸이어야 한다.
        Assert.That(snapshot.CanClaim, Is.True);
        Assert.That(snapshot.SlotStates[0], Is.EqualTo(AttendanceSlotState.Ready));
        Assert.That(snapshot.SlotStates[1], Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 불러온_스냅샷의_보상은_넘긴_순서와_같다()
    {
        // 실행: 상태를 불러온다.
        AttendanceSnapshot snapshot = _service.LoadAsync().GetAwaiter().GetResult();

        // 확인: 보상이 젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30 순서 그대로여야 한다.
        Assert.That(snapshot.Rewards, Is.EqualTo(Rewards));
    }

    [Test]
    public void 받으면_그_칸의_보상을_돌려주고_저장한다()
    {
        // 실행: 오늘 보상을 받는다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 1일차 보상(젬 10)을 받고, 받은 칸 수 1과 오늘 날짜가 저장되어야 한다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(_repository.Saved.ClaimedCount, Is.EqualTo(1));
        Assert.That(_repository.Saved.LastClaimDate, Is.EqualTo(Today.Date));
    }

    [Test]
    public void 받은_뒤의_상태는_첫_칸이_체크되고_더_받을_수_없다()
    {
        // 실행: 오늘 보상을 받는다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 0번 칸은 받은 칸, 1번 칸은 잠김이고 오늘은 더 받을 수 없어야 한다.
        Assert.That(result.Snapshot.SlotStates[0], Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(result.Snapshot.SlotStates[1], Is.EqualTo(AttendanceSlotState.Locked));
        Assert.That(result.Snapshot.CanClaim, Is.False);
    }

    [Test]
    public void 같은_날_두_번째_수령은_실패하고_저장하지_않는다()
    {
        // 준비: 오늘 한 번 받는다.
        _service.ClaimAsync().GetAwaiter().GetResult();
        int saveCount = _repository.SaveCount;

        // 실행: 같은 날 다시 받아 본다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 이미 받았다는 이유로 실패하고 다시 저장하지 않아야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.FailReason, Is.EqualTo(AttendanceClaimFailReason.AlreadyClaimed));
        Assert.That(_repository.SaveCount, Is.EqualTo(saveCount));
    }

    [Test]
    public void 같은_날_23시_59분에_다시_받으면_AlreadyClaimed로_실패한다()
    {
        // 준비: 오늘 1일차를 받고 같은 날 23시 59분이 된다.
        _service.ClaimAsync().GetAwaiter().GetResult();
        _now = Today.Date.AddHours(23).AddMinutes(59);

        // 실행: 다시 받아 본다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 이미 받았다는 이유로 실패해야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.FailReason, Is.EqualTo(AttendanceClaimFailReason.AlreadyClaimed));
    }

    [Test]
    public void 받은_칸_수_2에_어제_날짜의_기록이_있으면_오늘_받을_때_골드_500을_돌려준다()
    {
        // 준비: 어제 2일차까지 받은 기록으로 서비스를 만든다.
        _repository = new FakeRepository(new Attendance(2, Today.AddDays(-1)));
        _service = new LocalAttendanceService(_repository, Rewards, () => _now);

        // 실행: 오늘 받는다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 값이 다른 3일차 보상(골드 500)을 받아야 칸 번호 계산이 맞다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Reward, Is.EqualTo(new Currency(CurrencyType.Gold, 500)));
    }

    [Test]
    public void 다음_날에는_이일차_보상을_받는다()
    {
        // 준비: 오늘 1일차를 받고 하루가 지난다.
        _service.ClaimAsync().GetAwaiter().GetResult();
        _now = Today.AddDays(1);

        // 실행: 다시 받는다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 2일차 보상을 받고 받은 칸 수가 2여야 한다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Reward, Is.EqualTo(Rewards[1]));
        Assert.That(_repository.Saved.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 저장된_기록으로_시작하면_이어서_받는다()
    {
        // 준비: 어제 6일차까지 받은 기록으로 서비스를 만든다.
        _repository = new FakeRepository(new Attendance(6, Today.AddDays(-1)));
        _service = new LocalAttendanceService(_repository, Rewards, () => _now);

        // 실행: 오늘 받는다.
        AttendanceClaimResult result = _service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 7일차 보상(젬 30)을 받고, 다음 칸은 1일차로 돌아가야 한다.
        Assert.That(result.Reward, Is.EqualTo(Rewards[6]));
        Assert.That(result.Snapshot.NextSlotIndex, Is.EqualTo(0));
    }

    [Test]
    public void 보상이_일곱_개가_아니면_만들_수_없다()
    {
        // 준비 · 실행 · 확인: 보상 하나로 만들면 잘못된 인자라는 예외가 나야 한다.
        List<Currency> rewards = new List<Currency> { new Currency(CurrencyType.Gem, 10) };
        Assert.Throws<ArgumentException>(() => new LocalAttendanceService(_repository, rewards, () => _now));
    }

    [Test]
    public void 기록이_없는_저장소로_만들고_불러오면_스냅샷의_칸_상태가_7개다()
    {
        // 준비: SetUp에서 기록이 없는 저장소로 서비스를 만들었다.

        // 실행: 상태를 불러온다.
        AttendanceSnapshot snapshot = _service.LoadAsync().GetAwaiter().GetResult();

        // 확인: 칸 상태가 7개여야 한다.
        Assert.That(snapshot.SlotStates.Count, Is.EqualTo(7));
    }

    [Test]
    public void 보상이_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 보상 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new LocalAttendanceService(_repository, null, () => _now));
    }

    [Test]
    public void 저장소가_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 저장소 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new LocalAttendanceService(null, Rewards, () => _now));
    }

    [Test]
    public void 시계가_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 시계 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new LocalAttendanceService(_repository, Rewards, null));
    }

    // 저장한 값을 메모리에만 들고 있는 테스트용 저장소.
    private class FakeRepository : IAttendanceRepository
    {
        private readonly Attendance _loaded;

        public Attendance Saved { get; private set; }
        public int SaveCount { get; private set; }

        public FakeRepository(Attendance loaded)
        {
            _loaded = loaded;
        }

        public void Save(Attendance attendance)
        {
            // 저장할 때의 값을 복사해 둔다. 서비스가 같은 객체를 계속 바꾸기 때문이다.
            Saved = new Attendance(attendance.ClaimedCount, attendance.LastClaimDate);
            SaveCount++;
        }

        public Attendance Load()
        {
            return _loaded;
        }
    }
}
