using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    private static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1,000 미만은 소수 없이 그대로 적는다.
        if (value < 1000)
        {
            return Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        }

        // 1,000으로 나눠 가며 알맞은 단위를 고른다.
        double scaled = value;
        int unitIndex = -1;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림하고, 반올림으로 자릿수가 넘어가면 넘어간 자릿수로 다시 반올림한다.
        int decimals = GetDecimals(scaled);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        int roundedDecimals = GetDecimals(rounded);
        if (roundedDecimals != decimals)
        {
            decimals = roundedDecimals;
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 반올림해서 1000이 되면 다음 단위로 올린다.
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            rounded /= 1000;
            unitIndex++;
            decimals = GetDecimals(rounded);
        }

        // 기기 언어와 관계없이 마침표 소수점으로 적고 단위를 붙인다.
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    private static int GetDecimals(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리로 적는다.
        if (scaled >= 100)
        {
            return 0;
        }

        if (scaled >= 10)
        {
            return 1;
        }

        return 2;
    }
}
