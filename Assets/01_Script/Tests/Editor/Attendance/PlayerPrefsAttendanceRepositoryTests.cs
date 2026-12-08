using System;
using NUnit.Framework;
using UnityEngine;

// 실제 PlayerPrefs에 쓰므로, 테스트용 이메일 키만 쓰고 끝나면 지운다.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "attendance-test-a@test.local";
    private const string EmailB = "attendance-test-b@test.local";

    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    [SetUp]
    public void SetUp()
    {
        // 앞 테스트가 남긴 값이 없도록 지우고 시작한다.
        DeleteKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 쓴 값을 지운다.
        DeleteKeys();
    }

    [Test]
    public void 저장한_기록을_같은_이메일로_불러오면_같은_값이다()
    {
        // 준비: 받은 칸 수 3과 오늘 날짜를 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, Today));

        // 실행: 같은 이메일의 새 저장소로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 저장한 값과 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 깨진_값이면_기록_없음으로_시작한다()
    {
        // 준비: 받은 칸 수를 음수로, 날짜를 형식에 맞지 않는 글자로 넣는다.
        PlayerPrefs.SetInt(GetKey(EmailA, "ClaimedCount"), -5);
        PlayerPrefs.SetString(GetKey(EmailA, "LastClaimDate"), "2026/12/08");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수 0, 마지막 수령 날짜 없음으로 시작해야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 다른_이메일의_기록은_불러오지_않는다()
    {
        // 준비: 이메일 A로 기록을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, Today));

        // 실행: 이메일 B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: B에는 기록이 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    private static string GetKey(string email, string field)
    {
        // 저장소와 같은 형식(이메일_Attendance_항목)으로 키를 만든다.
        return email + "_Attendance_" + field;
    }

    private static void DeleteKeys()
    {
        // 두 테스트 이메일의 두 항목을 모두 지우고 디스크에 쓴다.
        foreach (string email in new[] { EmailA, EmailB })
        {
            PlayerPrefs.DeleteKey(GetKey(email, "ClaimedCount"));
            PlayerPrefs.DeleteKey(GetKey(email, "LastClaimDate"));
        }

        PlayerPrefs.Save();
    }
}
