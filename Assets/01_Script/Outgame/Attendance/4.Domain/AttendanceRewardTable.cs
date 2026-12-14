using System;
using System.Collections.Generic;

// 출석 보상 목록(IAttendanceRewardData)을 한 바퀴의 재화 목록으로 바꾼다. SO의 값과 서버가 보낸 값 모두 여기를 거친다.
public static class AttendanceRewardTable
{
    public static IReadOnlyList<Currency> ToCurrencies(IReadOnlyList<IAttendanceRewardData> rewards)
    {
        // 목록이 없으면 바꿀 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "보상 목록이 없습니다.");
        }

        // 보상은 한 바퀴의 칸 수만큼 있어야 한다.
        if (rewards.Count != Attendance.DaysPerCycle)
        {
            throw new ArgumentException($"보상은 {Attendance.DaysPerCycle}개여야 합니다. 지금 개수: {rewards.Count}", nameof(rewards));
        }

        // 칸마다 재화로 바꾼다. 잘못된 종류나 수량은 각 보상의 ToCurrency가 예외로 알린다.
        var currencies = new List<Currency>(rewards.Count);
        foreach (IAttendanceRewardData reward in rewards)
        {
            if (reward == null)
            {
                throw new ArgumentException("비어 있는 보상이 있습니다.", nameof(rewards));
            }

            currencies.Add(reward.ToCurrency());
        }

        return currencies;
    }
}
