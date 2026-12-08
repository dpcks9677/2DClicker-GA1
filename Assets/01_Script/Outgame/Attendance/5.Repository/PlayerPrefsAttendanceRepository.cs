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
        // 이 계정의 두 키를 만든다.
        string countKey = GetKey(ClaimedCountName);
        string dateKey = GetKey(LastClaimDateName);

        // 두 키가 모두 없으면 첫 실행이라 처음 상태다.
        if (!PlayerPrefs.HasKey(countKey) && !PlayerPrefs.HasKey(dateKey))
        {
            return new Attendance();
        }

        // 저장된 두 값을 읽는다. 없으면 빈 문자열이다.
        string savedCount = PlayerPrefs.GetString(countKey, string.Empty);
        string savedDate = PlayerPrefs.GetString(dateKey, string.Empty);

        // 정상이면 저장된 출석을 그대로 돌려준다.
        if (TryParse(savedCount, savedDate, out Attendance attendance))
        {
            return attendance;
        }

        // 깨졌으면 한 번 알리고 처음 상태를 돌려준다. 저장값은 다음 수령 때 덮어쓴다.
        Debug.LogWarning("출석 저장값이 깨져 처음 상태로 되돌립니다.");
        return new Attendance();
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

    // 저장된 두 문자열이 정상이면 true와 출석을 준다. 깨짐 기준을 정하는 유일한 곳이다.
    private static bool TryParse(string savedCount, string savedDate, out Attendance attendance)
    {
        attendance = null;

        // 칸 수는 0부터 한 바퀴의 칸 수까지의 정수여야 한다.
        if (!int.TryParse(savedCount, NumberStyles.Integer, CultureInfo.InvariantCulture, out int claimedCount)
            || claimedCount < 0
            || claimedCount > Attendance.DayCount)
        {
            return false;
        }

        // 날짜가 비어 있지 않으면 정해진 형식으로 읽혀야 한다.
        DateTime? lastClaimDate = null;
        if (savedDate.Length > 0)
        {
            if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                return false;
            }

            lastClaimDate = parsedDate;
        }

        // 0칸이면 날짜가 없고, 1칸 이상이면 날짜가 있어야 한다.
        if ((claimedCount == 0) == lastClaimDate.HasValue)
        {
            return false;
        }

        // 모든 규칙을 지킨 값으로 출석을 만든다.
        attendance = new Attendance(claimedCount, lastClaimDate);
        return true;
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Attendance_{이름})를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        return _email + "_" + KeyPrefix + name;
    }
}
