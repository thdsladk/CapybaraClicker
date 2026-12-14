using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// 서버가 보낸 출석 보상(AttendanceRewardDTO)을 재화 목록으로 바꾸고, 그 목록으로 출석 서비스를 만드는지 확인한다.
public class AttendanceRewardTableTests
{
    // 서버(35.2)가 돌려주는 모양의 JSON. 3일차와 7일차만 젬이다.
    private const string ServerJson =
        "{\"rewards\":[" +
        "{\"day\":1,\"type\":\"Gold\",\"amount\":100}," +
        "{\"day\":2,\"type\":\"Gold\",\"amount\":200}," +
        "{\"day\":3,\"type\":\"Gem\",\"amount\":5}," +
        "{\"day\":4,\"type\":\"Gold\",\"amount\":400}," +
        "{\"day\":5,\"type\":\"Gold\",\"amount\":500}," +
        "{\"day\":6,\"type\":\"Gold\",\"amount\":600}," +
        "{\"day\":7,\"type\":\"Gem\",\"amount\":100}]}";

    [Test]
    public void 서버_JSON을_읽으면_보상_일곱_개가_일차_순서대로_담긴다()
    {
        // 실행: 서버 JSON을 DTO로 읽는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);

        // 확인: 일곱 개이고 3일차는 젬 5다.
        Assert.That(table.rewards.Count, Is.EqualTo(7));
        Assert.That(table.rewards[2].day, Is.EqualTo(3));
        Assert.That(table.rewards[2].type, Is.EqualTo("Gem"));
        Assert.That(table.rewards[2].amount, Is.EqualTo(5));
    }

    [Test]
    public void 서버_보상_일곱_개를_바꾸면_같은_순서의_재화_목록이_된다()
    {
        // 준비: 서버 JSON을 DTO로 읽는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);

        // 실행: 재화 목록으로 바꾼다.
        IReadOnlyList<Currency> currencies = AttendanceRewardTable.ToCurrencies(table.rewards);

        // 확인: 1일차 골드 100, 3일차 젬 5, 7일차 젬 100이다.
        Assert.That(currencies.Count, Is.EqualTo(7));
        Assert.That(currencies[0], Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(currencies[2], Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(currencies[6], Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 종류가_Gem이면_젬_재화가_된다()
    {
        // 준비: 젬 30의 DTO를 만든다.
        var reward = new AttendanceRewardDTO { day = 1, type = "Gem", amount = 30 };

        // 실행 · 확인: 젬 30이어야 한다.
        Assert.That(reward.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void 모르는_종류면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: Ruby는 없는 재화 종류다.
        var reward = new AttendanceRewardDTO { day = 1, type = "Ruby", amount = 10 };
        Assert.Throws<ArgumentException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_소문자_gem이면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: 이름이 정확히 같아야 하므로 gem은 모르는 종류다.
        var reward = new AttendanceRewardDTO { day = 1, type = "gem", amount = 10 };
        Assert.Throws<ArgumentException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_숫자_1이면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: 숫자는 재화 종류 이름이 아니다.
        var reward = new AttendanceRewardDTO { day = 1, type = "1", amount = 10 };
        Assert.Throws<ArgumentException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_Count면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: Count는 개수를 세는 값이라 재화가 아니다.
        var reward = new AttendanceRewardDTO { day = 1, type = "Count", amount = 10 };
        Assert.Throws<ArgumentException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_null이면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: JSON에 type 키가 없으면 null로 들어온다.
        var reward = new AttendanceRewardDTO { day = 1, type = null, amount = 10 };
        Assert.Throws<ArgumentException>(() => reward.ToCurrency());
    }

    [Test]
    public void 수량이_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비 · 실행 · 확인: 음수 수량은 Currency 생성자가 막는다.
        var reward = new AttendanceRewardDTO { day = 1, type = "Gold", amount = -1 };
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 보상이_여섯_개면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: 한 바퀴는 일곱 칸이다.
        List<AttendanceRewardDTO> rewards = CreateGoldRewards(6);
        Assert.Throws<ArgumentException>(() => AttendanceRewardTable.ToCurrencies(rewards));
    }

    [Test]
    public void 보상_목록이_비어_있으면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: 서버가 rewards를 빈 목록으로 보낸 경우다.
        Assert.Throws<ArgumentException>(() => AttendanceRewardTable.ToCurrencies(new List<AttendanceRewardDTO>()));
    }

    [Test]
    public void 보상_목록이_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: JSON에 rewards 키가 없는 경우다.
        Assert.Throws<ArgumentNullException>(() => AttendanceRewardTable.ToCurrencies(null));
    }

    [Test]
    public void 비어_있는_보상이_있으면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인: 일곱 칸 가운데 하나가 null이다.
        List<AttendanceRewardDTO> rewards = CreateGoldRewards(7);
        rewards[3] = null;
        Assert.Throws<ArgumentException>(() => AttendanceRewardTable.ToCurrencies(rewards));
    }

    [Test]
    public void 서버_보상으로_만든_출석에서_3일차를_받으면_젬_5를_돌려준다()
    {
        // 준비: 서버 보상으로 출석 서비스를 만든다. 2일차까지 받았고 마지막으로 받은 날은 어제다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);
        var today = new DateTime(2026, 12, 14, 10, 0, 0);
        var repository = new FakeAttendanceRepository(new Attendance(2, today.Date.AddDays(-1)));
        var service = new LocalAttendanceService(repository, AttendanceRewardTable.ToCurrencies(table.rewards), () => today);

        // 실행: 오늘 출석 보상을 받는다.
        AttendanceClaimResult result = service.ClaimAsync().GetAwaiter().GetResult();

        // 확인: 3일차 보상인 젬 5를 받는다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    private static List<AttendanceRewardDTO> CreateGoldRewards(int count)
    {
        // 일차마다 골드 100인 보상을 count개 만든다.
        var rewards = new List<AttendanceRewardDTO>();
        for (int i = 0; i < count; i++)
        {
            rewards.Add(new AttendanceRewardDTO { day = i + 1, type = "Gold", amount = 100 });
        }

        return rewards;
    }

    // 메모리에 출석 기록을 들고 있는 가짜 저장소.
    private class FakeAttendanceRepository : IAttendanceRepository
    {
        private Attendance _attendance;

        public FakeAttendanceRepository(Attendance attendance)
        {
            _attendance = attendance;
        }

        public void Save(Attendance attendance)
        {
            _attendance = attendance;
        }

        public Attendance Load()
        {
            return _attendance;
        }
    }
}
