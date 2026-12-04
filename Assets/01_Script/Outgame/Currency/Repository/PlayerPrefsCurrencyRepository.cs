using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 ICurrencyRepository 구현.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않는 문자열로 바꿔 종류별 키에 넣는다.
        PlayerPrefs.SetString(KeyPrefix + balance.Type, balance.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다.
        string saved = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);
        if (string.IsNullOrEmpty(saved))
        {
            return new Currency(type, 0);
        }

        // 문자열이 깨져 있으면 0으로 돌려준다.
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
        {
            return new Currency(type, 0);
        }

        // 음수·NaN·무한대처럼 재화로 만들 수 없는 값이면 0으로 돌려준다.
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            return new Currency(type, 0);
        }

        return new Currency(type, amount);
    }
}
