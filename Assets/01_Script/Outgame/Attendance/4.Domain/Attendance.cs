using System;

// 받은 칸 수와 마지막 수령 날짜를 들고 있는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public const int DayCount = 7;

    // 받은 칸 수(0~7).
    public int ClaimedCount { get; private set; }

    // 마지막 수령 날짜(날짜만).
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 받은 칸 수는 0부터 한 바퀴의 칸 수까지여야 한다.
        if (claimedCount < 0 || claimedCount > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {DayCount}까지여야 합니다.");
        }

        // 시각은 버리고 날짜만 기억한다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 마지막 수령이 오늘이 아니면(없거나 과거·미래) 받을 수 있다.
        return LastClaimDate != today.Date;
    }

    // 오늘 받을 칸(1~7). 오늘 받았으면 null이다.
    public int? GetClaimableDay(DateTime today)
    {
        // 오늘 받았으면 받을 칸이 없다.
        if (!CanClaim(today))
        {
            return null;
        }

        // 7칸을 다 받았으면 1일차로 돌아간다.
        return ClaimedCount % DayCount + 1;
    }

    // 오늘 칸을 받는다. 받았으면 true다.
    public bool TryClaim(DateTime today)
    {
        // 오늘 이미 받았으면 아무것도 바꾸지 않는다.
        int? day = GetClaimableDay(today);
        if (day == null)
        {
            return false;
        }

        // 받은 칸과 수령 날짜(날짜만)를 기록한다.
        ClaimedCount = day.Value;
        LastClaimDate = today.Date;
        return true;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 7칸을 다 받고 새 날이 되면 새 바퀴라 체크가 없다.
        if (ClaimedCount == DayCount && CanClaim(today))
        {
            return 0;
        }

        // 그 밖에는 받은 칸 수만큼 체크한다.
        return ClaimedCount;
    }
}
