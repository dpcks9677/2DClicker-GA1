using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 줄여 적는 double 확장 메서드 모음
public static class NumberExtension
{
    // 1,000마다 붙는 단위 (첫 칸은 단위 없음)
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1. 반올림해도 1,000 미만이면 소수 없이 그대로 적는다
        if (Math.Abs(Math.Round(value, MidpointRounding.AwayFromZero)) < 1000d)
        {
            return Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        }

        // 2. 1,000씩 나누며 단위를 올린다
        int unitIndex = 0;
        double scaled = value;
        while (Math.Abs(scaled) >= 1000d && unitIndex < Units.Length - 1)
        {
            scaled /= 1000d;
            unitIndex++;
        }

        // 3. 자릿수에 맞게 반올림하고, 1000이 되면 다음 단위로 올린다
        double rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);
        if (Math.Abs(rounded) >= 1000d && unitIndex < Units.Length - 1)
        {
            scaled /= 1000d;
            unitIndex++;
            rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);
        }

        // 4. 반올림으로 자릿수가 바뀐 경우를 반영해 소수 자릿수를 정한다
        int decimals = GetDecimals(rounded);

        // 5. 마침표 소수점으로 적고 단위를 붙인다
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    // 100 이상 0자리, 10 이상 1자리, 그 아래 2자리
    private static int GetDecimals(double scaled)
    {
        double abs = Math.Abs(scaled);
        if (abs >= 100d)
        {
            return 0;
        }

        return abs >= 10d ? 1 : 2;
    }
}
