using System;
using System.Globalization;
using UnityEngine;

// 출석 기록(받은 칸 수, 마지막 수령 날짜)을 PlayerPrefs에 저장하고 불러오는 IAttendanceRepository 구현. 키 앞에 이메일을 붙여 계정마다 따로 저장한다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이 저장소가 다룰 계정의 이메일을 기억한다.
        _email = email;
    }

    public void Save(Attendance attendance)
    {
        // 받은 칸 수를 넣는다.
        PlayerPrefs.SetInt(GetKey("ClaimedCount"), attendance.ClaimedCount);

        // 마지막 수령 날짜는 2026-12-08 같은 문자열로 넣고, 없으면 지운다.
        if (attendance.LastClaimDate != null)
        {
            PlayerPrefs.SetString(GetKey("LastClaimDate"), attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
        else
        {
            PlayerPrefs.DeleteKey(GetKey("LastClaimDate"));
        }

        // 앱이 갑자기 꺼져도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Attendance Load()
    {
        // 저장된 칸 수가 없으면 0, 음수로 깨져 있으면 0으로 시작한다.
        int claimedCount = Mathf.Max(0, PlayerPrefs.GetInt(GetKey("ClaimedCount"), 0));

        // 저장된 날짜가 없거나 형식이 깨져 있으면 받은 적 없는 것으로 본다.
        string saved = PlayerPrefs.GetString(GetKey("LastClaimDate"), string.Empty);
        if (!DateTime.TryParseExact(saved, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate))
        {
            return new Attendance(claimedCount, null);
        }

        return new Attendance(claimedCount, lastClaimDate);
    }

    private string GetKey(string field)
    {
        // capy@clicker.dev_Attendance_ClaimedCount처럼 이메일과 항목을 붙인 키를 만든다.
        return _email + "_" + KeyPrefix + field;
    }
}
