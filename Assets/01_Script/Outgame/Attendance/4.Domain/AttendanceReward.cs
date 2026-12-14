using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. 재화 종류와 수량을 가진다.
[Serializable]
public class AttendanceReward : IAttendanceRewardData
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public Currency ToCurrency()
    {
        // 잘못된 종류나 음수 수량은 Currency 생성자가 막는다.
        return new Currency(_type, _amount);
    }
}
