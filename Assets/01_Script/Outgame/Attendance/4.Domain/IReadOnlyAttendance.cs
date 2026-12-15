using System;

// 출석을 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyAttendance
{
    // day일차(1~7)의 보상
    Currency GetReward(int day);

    // 이번 바퀴에서 받은 칸 수 (0~7)
    int ClaimedCount { get; }

    // 마지막으로 보상을 받은 날짜. 한 번도 받지 않았으면 null
    DateTime? LastClaimDate { get; }

    // today에 보상을 받을 수 있는지
    bool CanClaim(DateTime today);

    // today 기준으로 day일차(1~7) 칸의 상태
    SlotState GetSlotState(int day, DateTime today);
}
