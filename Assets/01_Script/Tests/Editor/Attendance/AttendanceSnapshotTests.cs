using System;
using NUnit.Framework;

public class AttendanceSnapshotTests
{
    [Test]
    public void 칸_상태나_보상이_일곱_개가_아니면_만들_수_없다()
    {
        // 준비: 7개짜리와 6개짜리 칸 상태·보상을 만든다.
        AttendanceSlotState[] sevenStates = new AttendanceSlotState[7];
        AttendanceSlotState[] sixStates = new AttendanceSlotState[6];
        Currency[] sevenRewards = CreateRewards(7);
        Currency[] sixRewards = CreateRewards(6);

        // 실행 · 확인: 칸 상태가 6개여도, 보상이 6개여도 잘못된 인자라는 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new AttendanceSnapshot(sixStates, sevenRewards, true, 0));
        Assert.Throws<ArgumentException>(() => new AttendanceSnapshot(sevenStates, sixRewards, true, 0));
    }

    [Test]
    public void 칸_상태_7개_보상_7개_받을_수_있음_다음_칸_0을_넘기면_넘긴_값을_그대로_내준다()
    {
        // 준비: 칸 상태 7개와 보상 7개를 만든다.
        AttendanceSlotState[] states = new AttendanceSlotState[7];
        states[0] = AttendanceSlotState.Ready;
        Currency[] rewards = CreateRewards(7);

        // 실행: 받을 수 있음, 다음 칸 0으로 스냅샷을 만든다.
        AttendanceSnapshot snapshot = new AttendanceSnapshot(states, rewards, true, 0);

        // 확인: 넘긴 값이 그대로 나와야 한다.
        Assert.That(snapshot.SlotStates, Is.EqualTo(states));
        Assert.That(snapshot.Rewards, Is.EqualTo(rewards));
        Assert.That(snapshot.CanClaim, Is.True);
        Assert.That(snapshot.NextSlotIndex, Is.EqualTo(0));
    }

    [Test]
    public void 다음_칸이_마지막_칸인_6이면_만들어진다()
    {
        // 준비 · 실행: 다음 칸 6으로 스냅샷을 만든다.
        AttendanceSnapshot snapshot = new AttendanceSnapshot(new AttendanceSlotState[7], CreateRewards(7), false, 6);

        // 확인: 다음 칸이 6이어야 한다.
        Assert.That(snapshot.NextSlotIndex, Is.EqualTo(6));
    }

    [Test]
    public void 칸_상태가_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 칸 상태 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceSnapshot(null, CreateRewards(7), true, 0));
    }

    [Test]
    public void 보상이_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 보상 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceSnapshot(new AttendanceSlotState[7], null, true, 0));
    }

    [Test]
    public void 다음_칸이_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비 · 실행 · 확인: 다음 칸 -1로 만들면 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceSnapshot(new AttendanceSlotState[7], CreateRewards(7), true, -1));
    }

    [Test]
    public void 다음_칸이_7이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비 · 실행 · 확인: 다음 칸 7로 만들면 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceSnapshot(new AttendanceSlotState[7], CreateRewards(7), true, 7));
    }

    private static Currency[] CreateRewards(int count)
    {
        // 젬 10을 count개 채운다.
        Currency[] rewards = new Currency[count];
        for (int i = 0; i < count; i++)
        {
            rewards[i] = new Currency(CurrencyType.Gem, 10);
        }

        return rewards;
    }
}
