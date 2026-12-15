using System;
using System.Globalization;
using UnityEngine;

// 출석 상태를 PlayerPrefs에 저장하고 불러오는 저장소. 키 앞에 이메일을 붙여 계정마다 따로 저장한다
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKeySuffix = "_Attendance_ClaimedCount";
    private const string LastClaimDateKeySuffix = "_Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 키 앞에 붙일 로그인한 계정의 이메일
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 것인지 알 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 받은 칸 수를 저장한다
        PlayerPrefs.SetInt(_email + ClaimedCountKeySuffix, attendance.ClaimedCount);

        // 마지막으로 받은 날짜는 yyyy-MM-dd로 저장한다 (없으면 빈 문자열)
        string date = attendance.LastClaimDate.HasValue
            ? attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;
        PlayerPrefs.SetString(_email + LastClaimDateKeySuffix, date);

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public int LoadClaimedCount()
    {
        // 저장된 받은 칸 수를 읽는다 (없으면 0). 범위 보정은 호출하는 쪽이 한다
        return PlayerPrefs.GetInt(_email + ClaimedCountKeySuffix, 0);
    }

    public DateTime? LoadLastClaimDate()
    {
        // 저장된 날짜 문자열을 읽는다
        string text = PlayerPrefs.GetString(_email + LastClaimDateKeySuffix, string.Empty);

        // 같은 형식으로만 해석하고, 해석할 수 없으면 기록 없음(null)으로 돌려준다
        if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }
}
