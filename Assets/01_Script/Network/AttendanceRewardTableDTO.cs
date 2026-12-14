using System;
using System.Collections.Generic;

// 서버가 보낸 출석 보상 하나. JsonUtility가 채우도록 필드 이름을 JSON 키(day, type, amount)와 같게 짓는다.
[Serializable]
public class AttendanceRewardDTO : IAttendanceRewardData
{
    public int day;
    public string type;
    public int amount;

    public Currency ToCurrency()
    {
        // "Gold", "Gem"처럼 이름이 정확히 같은 재화 종류만 받는다. 숫자나 대소문자가 다른 이름, Count는 모르는 종류다.
        if (!Enum.TryParse(type, out CurrencyType currencyType) || currencyType.ToString() != type || currencyType == CurrencyType.Count)
        {
            throw new ArgumentException($"모르는 재화 종류입니다: {type}", nameof(type));
        }

        // 음수 수량은 Currency 생성자가 막는다.
        return new Currency(currencyType, amount);
    }
}

// 서버가 보낸 출석 보상 테이블 전체. 서버가 rewards라는 이름으로 보낸 목록이 담긴다.
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
