using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 출석 상태를 PlayerPrefs에 읽고 쓰는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const string DateFormat = "yyyy-MM-dd";
    private const string ClaimedCountName = "ClaimedCount";
    private const string LastClaimDateName = "LastClaimDate";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public Attendance Load()
    {
        // 저장된 두 값을 읽는다. 없으면 빈 문자열이다.
        string savedCount = PlayerPrefs.GetString(GetKey(ClaimedCountName), string.Empty);
        string savedDate = PlayerPrefs.GetString(GetKey(LastClaimDateName), string.Empty);

        // 둘 중 하나라도 읽히지 않으면(저장한 적 없음 포함) 처음 상태다.
        if (!int.TryParse(savedCount, NumberStyles.Integer, CultureInfo.InvariantCulture, out int claimedCount)
            || !DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate))
        {
            return new Attendance();
        }

        // shortcut: 칸 수가 0~7 밖이면 생성자가 예외를 던진다, 이슈 5에서 기본값 복원으로 바꾼다.
        return new Attendance(claimedCount, lastClaimDate);
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 저장할 출석이 없으면 알린다.
        if (attendance == null)
        {
            throw new ArgumentNullException(nameof(attendance), "저장할 출석이 없습니다.");
        }

        // 두 값을 문화권과 상관없는 문자열로 바꾼다. 날짜가 없으면 빈 문자열이다.
        string count = attendance.ClaimedCount.ToString(CultureInfo.InvariantCulture);
        string date = attendance.LastClaimDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;

        // 두 값을 함께 쓰고 바로 저장한다.
        PlayerPrefs.SetString(GetKey(ClaimedCountName), count);
        PlayerPrefs.SetString(GetKey(LastClaimDateName), date);
        PlayerPrefs.Save();
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Attendance_{이름})를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        return _email + "_" + KeyPrefix + name;
    }
}
