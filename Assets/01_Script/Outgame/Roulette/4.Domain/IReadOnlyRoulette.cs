using System;

// 룰렛을 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyRoulette
{
    // 하루 무료 횟수
    int DailySpinCount { get; }

    // 마지막으로 돌린 날에 쓴 횟수
    int UsedCount { get; }

    // 마지막으로 돌린 날짜. 한 번도 돌리지 않았으면 null
    DateTime? LastSpinDate { get; }

    // 당첨될 수 있는 칸이 하나라도 있는지
    bool HasWinnableSlot { get; }

    // 칸(0~5)의 보상
    Currency GetReward(int slotIndex);

    // today 기준 남은 횟수
    int GetRemaining(DateTime today);

    // today에 돌릴 수 있는지
    bool CanSpin(DateTime today);
}
