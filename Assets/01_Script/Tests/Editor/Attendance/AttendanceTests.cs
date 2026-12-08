using System;
using NUnit.Framework;

public class AttendanceTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 8, 15, 30, 0);

    [Test]
    public void 한_번도_받지_않았으면_받을_수_있다()
    {
        // 준비: 기록이 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행 · 확인: 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void 같은_날에는_두_번_받을_수_없다()
    {
        // 준비: 오늘 한 번 받는다.
        Attendance attendance = new Attendance(0, null);
        attendance.TryClaim(Today);

        // 실행: 같은 날 늦은 시각에 다시 받아 본다.
        bool result = attendance.TryClaim(Today.Date.AddHours(23).AddMinutes(59));

        // 확인: 실패하고 받은 칸 수는 1이어야 한다.
        Assert.That(result, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 자정이_지나면_다시_받을_수_있다()
    {
        // 준비: 어제 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today.AddDays(-1));

        // 실행 · 확인: 오늘 0시에 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today.Date), Is.True);
    }

    [Test]
    public void 시간을_되돌려_과거가_되면_받을_수_없다()
    {
        // 준비: 오늘 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행 · 확인: 사흘 전으로 되돌려도 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today.AddDays(-3)), Is.False);
    }

    [Test]
    public void 여러_날_빠져도_다음_칸을_받는다()
    {
        // 준비: 3일차까지 받고 열흘 동안 들어오지 않았다.
        Attendance attendance = new Attendance(3, Today.AddDays(-10));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today);

        // 확인: 4일차를 받아 받은 칸 수가 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 오늘_받을_칸만_Ready다()
    {
        // 준비: 2일차까지 받고 어제 마지막으로 받았다.
        Attendance attendance = new Attendance(2, Today.AddDays(-1));

        // 실행 · 확인: 0·1번은 받음, 2번은 받을 칸, 3번부터는 잠김이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(attendance.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Ready));
        Assert.That(attendance.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 오늘_받은_뒤에는_다음_칸이_잠긴다()
    {
        // 준비: 오늘 3일차를 받았다.
        Attendance attendance = new Attendance(3, Today);

        // 실행 · 확인: 2번은 받음, 3번은 잠김이어야 한다.
        Assert.That(attendance.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(attendance.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 칠일차를_받은_날에는_일곱_칸이_모두_체크된다()
    {
        // 준비: 오늘 7일차를 받았다.
        Attendance attendance = new Attendance(7, Today);

        // 실행 · 확인: 0~6번이 모두 받은 칸이어야 한다.
        for (int i = 0; i < Attendance.DaysPerCycle; i++)
        {
            Assert.That(attendance.GetSlotState(i, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        }
    }

    [Test]
    public void 칠일차를_받은_다음_날에는_일일차부터_다시_받는다()
    {
        // 준비: 어제 7일차를 받았다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행 · 확인: 다음에 받을 칸은 0번이고 0번만 받을 칸, 나머지는 잠김이어야 한다.
        Assert.That(attendance.NextSlotIndex, Is.EqualTo(0));
        Assert.That(attendance.GetSlotState(0, Today), Is.EqualTo(AttendanceSlotState.Ready));
        Assert.That(attendance.GetSlotState(6, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 받은_칸_수가_음수면_만들_수_없다()
    {
        // 준비 · 실행 · 확인: -1로 만들면 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, null));
    }

    [Test]
    public void 기록이_없을_때_받으면_true를_돌려주고_받은_칸_수가_1_마지막_수령_날짜가_오늘이_된다()
    {
        // 준비: 기록이 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(Today);

        // 확인: 성공하고 받은 칸 수 1, 마지막 수령 날짜가 오늘이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today.Date));
    }

    [Test]
    public void 칸_번호가_0이면_예외_없이_상태를_돌려준다()
    {
        // 준비: 기록이 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행 · 확인: 첫 칸(0번)의 상태를 물어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => attendance.GetSlotState(0, Today));
    }

    [Test]
    public void 칸_번호가_6이면_예외_없이_상태를_돌려준다()
    {
        // 준비: 기록이 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행 · 확인: 마지막 칸(6번)의 상태를 물어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => attendance.GetSlotState(6, Today));
    }

    [Test]
    public void 칸_번호가_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 3일차까지 받은 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행 · 확인: 칸 번호를 -1로 물으면 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(-1, Today));
    }

    [Test]
    public void 칸_번호가_7이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기록이 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행 · 확인: 칸 번호를 7로 물으면 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(7, Today));
    }
}
