using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

public class AttendanceRewardTests
{
    [Test]
    public void 종류가_Gem이고_수량이_10이면_젬_10을_돌려준다()
    {
        // 준비: 젬 10의 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 10);

        // 실행: 재화로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 10이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 수량이_0이면_0인_재화를_돌려준다()
    {
        // 준비: 골드 0의 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 0);

        // 실행: 재화로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 0인 재화여야 한다.
        Assert.That(currency.IsZero, Is.True);
    }

    [Test]
    public void 수량이_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비 · 실행 · 확인: 젬 -1의 보상을 재화로 바꾸면 범위를 벗어났다는 예외가 나야 한다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, -1);
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_정의되지_않은_Count면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비 · 실행 · 확인: 종류가 Count인 보상을 재화로 바꾸면 범위를 벗어났다는 예외가 나야 한다.
        AttendanceReward reward = CreateReward(CurrencyType.Count, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        // AttendanceReward의 값은 직렬화 필드뿐이라, 필드 이름에 맞춘 JSON으로 값을 채워 만든다.
        string json = string.Format(
            CultureInfo.InvariantCulture,
            "{{\"_type\":{0},\"_amount\":{1}}}",
            (int)type, amount);
        return JsonUtility.FromJson<AttendanceReward>(json);
    }
}
