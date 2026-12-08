using System;

// 출석을 읽기만 하는 약속.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }

    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);

    int? GetClaimableDay(DateTime today);

    int GetCheckedCount(DateTime today);
}
