using System;
using System.Globalization;
using UnityEngine;

// 룰렛 상태를 PlayerPrefs에 저장하고 불러오는 저장소. 키 앞에 이메일을 붙여 계정마다 따로 저장한다
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string UsedCountKeySuffix = "_Roulette_UsedCount";
    private const string LastSpinDateKeySuffix = "_Roulette_LastSpinDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 키 앞에 붙일 로그인한 계정의 이메일
    private readonly string _email;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 것인지 알 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        // 쓴 횟수를 저장한다
        PlayerPrefs.SetInt(_email + UsedCountKeySuffix, roulette.UsedCount);

        // 마지막으로 돌린 날짜는 yyyy-MM-dd로 저장한다 (없으면 빈 문자열)
        string date = roulette.LastSpinDate.HasValue
            ? roulette.LastSpinDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;
        PlayerPrefs.SetString(_email + LastSpinDateKeySuffix, date);

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public int LoadUsedCount()
    {
        // 저장된 쓴 횟수를 읽는다 (없으면 0). 범위 보정은 호출하는 쪽이 한다
        return PlayerPrefs.GetInt(_email + UsedCountKeySuffix, 0);
    }

    public DateTime? LoadLastSpinDate()
    {
        // 저장된 날짜 문자열을 읽는다
        string text = PlayerPrefs.GetString(_email + LastSpinDateKeySuffix, string.Empty);

        // 같은 형식으로만 해석하고, 해석할 수 없으면 기록 없음(null)으로 돌려준다
        if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }
}
