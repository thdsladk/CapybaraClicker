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

    [Test]
    public void 칸_수만_음수로_저장되어_있으면_칸_수_0_날짜는_그대로_불러온다()
    {
        // 준비: 받은 칸 수만 음수로, 날짜는 정상으로 넣는다.
        PlayerPrefs.SetInt(GetKey(EmailA, "ClaimedCount"), -5);
        PlayerPrefs.SetString(GetKey(EmailA, "LastClaimDate"), "2026-12-08");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수는 0, 마지막 수령 날짜는 그대로여야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 날짜만_깨져_있으면_받은_칸_수는_유지하고_마지막_수령_날짜는_없다()
    {
        // 준비: 받은 칸 수는 3으로, 날짜만 형식에 맞지 않는 글자로 넣는다.
        PlayerPrefs.SetInt(GetKey(EmailA, "ClaimedCount"), 3);
        PlayerPrefs.SetString(GetKey(EmailA, "LastClaimDate"), "2026/12/08");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 이미 받은 칸 수 3은 잃지 않고, 마지막 수령 날짜는 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 저장된_날짜가_빈_문자열이면_기록_없음으로_불러온다()
    {
        // 준비: 마지막 수령 날짜를 빈 글자로 넣는다.
        PlayerPrefs.SetString(GetKey(EmailA, "LastClaimDate"), string.Empty);

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수 0, 마지막 수령 날짜 없음이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 시각이_있는_날짜를_저장하면_PlayerPrefs의_날짜는_yyyy_MM_dd_형식이다()
    {
        // 준비: 15시 30분이 붙은 날짜로 출석 기록을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 8, 15, 30, 0));

        // 실행: 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(attendance);

        // 확인: PlayerPrefs의 마지막 수령 날짜는 시각 없이 2026-12-08이어야 한다.
        Assert.That(PlayerPrefs.GetString(GetKey(EmailA, "LastClaimDate")), Is.EqualTo("2026-12-08"));
    }

    [Test]
    public void 이메일이_null이면_ArgumentNullException을_던진다()
    {
        // 준비 · 실행 · 확인: 이메일 없이 만들면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 출석_기록이_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 테스트용 이메일로 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행 · 확인: 출석 기록 없이 저장하면 인자가 null이라는 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => repository.Save(null));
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
