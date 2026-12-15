using System;
using System.Collections.Generic;

// 출석 보상표와 수령 상태를 들고 출석 규칙을 지키는 엔티티
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // 이번 바퀴에서 받은 칸 수. TryClaim으로만 바뀐다
    public int ClaimedCount { get; private set; }

    // 마지막으로 보상을 받은 날짜(시각 없음). 한 번도 받지 않았으면 null
    public DateTime? LastClaimDate { get; private set; }

    // 1일차부터 차례로 담은 보상
    private readonly Currency[] _rewards;

    // 보상표를 검사하고 일차별 보상(Currency)으로 바꿔 들고 있는다
    public Attendance(IReadOnlyList<IAttendanceRewardData> rewardSpecs)
    {
        // 보상표가 없으면 만들 수 없다
        if (rewardSpecs == null)
        {
            throw new ArgumentNullException(nameof(rewardSpecs), "출석 보상표가 없습니다.");
        }

        // 보상표는 한 바퀴의 칸 수만큼 있어야 한다
        if (rewardSpecs.Count != DayCount)
        {
            throw new ArgumentException($"출석 보상표는 {DayCount}줄이어야 합니다: {rewardSpecs.Count}줄", nameof(rewardSpecs));
        }

        // 줄마다 재화 종류와 금액으로 보상을 만든다
        _rewards = new Currency[rewardSpecs.Count];
        for (int i = 0; i < rewardSpecs.Count; i++)
        {
            // 칸 자리(0부터)를 일차(1부터)로 바꾼다
            int day = i + 1;

            // 빈 줄은 쓸 수 없다
            IAttendanceRewardData spec = rewardSpecs[i];
            if (spec == null)
            {
                throw new ArgumentException($"[{day}일차] 보상 줄이 비어 있습니다.", nameof(rewardSpecs));
            }

            // 금액은 0보다 큰 유한한 숫자여야 한다 (NaN과 무한대도 막는다)
            if (!(spec.Amount > 0) || double.IsInfinity(spec.Amount))
            {
                throw new ArgumentException($"[{day}일차] 보상 금액은 0보다 큰 유한한 숫자여야 합니다: {spec.Amount}", nameof(rewardSpecs));
            }

            // 출석 보상은 골드나 젬만 줄 수 있다
            if (spec.CurrencyType != CurrencyType.Gold && spec.CurrencyType != CurrencyType.Gem)
            {
                throw new ArgumentException($"[{day}일차] 출석 보상은 골드나 젬이어야 합니다: {spec.CurrencyType}", nameof(rewardSpecs));
            }

            // 검사를 통과한 줄을 보상으로 바꿔 담는다
            _rewards[i] = new Currency(spec.CurrencyType, spec.Amount);
        }
    }

    // 보상표를 검사하고, 저장된 받은 칸 수와 마지막으로 받은 날짜로 상태를 되살린다 (lastClaimDate의 시각은 버린다)
    public Attendance(IReadOnlyList<IAttendanceRewardData> rewardSpecs, int claimedCount, DateTime? lastClaimDate)
        : this(rewardSpecs)
    {
        // 받은 칸 수는 0~7 안이어야 한다 (보정은 호출하는 쪽이 한다)
        if (claimedCount < 0 || claimedCount > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0 이상 {DayCount} 이하여야 합니다.");
        }

        // 받은 적이 있다는데 날짜가 없는 상태는 만들 수 없다
        if (claimedCount >= 1 && lastClaimDate == null)
        {
            throw new ArgumentException($"받은 칸 수가 {claimedCount}인데 마지막으로 받은 날짜가 없습니다.", nameof(lastClaimDate));
        }

        // 받은 칸 수를 되살리고, 날짜는 시각을 버려 담는다
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    // day일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        // 1~7일차 밖이면 읽을 수 없다
        ValidateDay(day);

        // 일차는 1부터 세므로 하나 빼서 읽는다
        return _rewards[day - 1];
    }

    // today(날짜만 본다)에 보상을 받을 수 있는지
    public bool CanClaim(DateTime today)
    {
        // 한 번도 받지 않았으면 받을 수 있다
        if (LastClaimDate == null)
        {
            return true;
        }

        // 시각은 버리고 날짜만 견줘서, 마지막으로 받은 날보다 뒤여야 받을 수 있다
        return today.Date > LastClaimDate.Value;
    }

    // today 기준 day일차(1~7) 칸의 상태: 받은 칸 / 오늘 받을 칸 / 아직 먼 칸
    public SlotState GetSlotState(int day, DateTime today)
    {
        // 1~7일차 밖이면 상태를 물을 수 없다
        ValidateDay(day);

        // 7일차를 받고 하루 넘겼으면 새 바퀴이므로 1일차만 오늘 받을 칸이고 나머지는 먼 칸이다
        if (IsNewRound(today))
        {
            return day == 1 ? SlotState.Ready : SlotState.Locked;
        }

        // 이미 받은 일차는 받은 칸이다
        if (day <= ClaimedCount)
        {
            return SlotState.Claimed;
        }

        // 받을 수 있는 날이면 다음 칸이 오늘 받을 칸이다
        if (day == ClaimedCount + 1 && CanClaim(today))
        {
            return SlotState.Ready;
        }

        // 나머지는 아직 먼 칸이다
        return SlotState.Locked;
    }

    // 받을 수 있으면 다음 칸을 받아 ClaimedCount와 LastClaimDate를 바꾸고 그 칸의 보상을 reward로 돌려준다
    public bool TryClaim(DateTime today, out Currency reward)
    {
        // 오늘 받을 수 없으면 실패하고 보상은 비워 둔다
        if (!CanClaim(today))
        {
            reward = default;
            return false;
        }

        // 새 바퀴이면 받은 칸 수를 0으로 되돌려 1일차부터 받게 한다 (_rewards[7]을 읽지 않는다)
        if (IsNewRound(today))
        {
            ClaimedCount = 0;
        }

        // 다음 칸의 보상을 돌려줄 값으로 정한다
        reward = _rewards[ClaimedCount];

        // 받은 칸 수를 올리고 받은 날짜를 날짜만 담아 기록한다
        ClaimedCount++;
        LastClaimDate = today.Date;
        return true;
    }

    // 7칸을 다 받았고 마지막으로 받은 날보다 today가 뒤이면 새 바퀴다 (저장하지 않고 계산한다)
    private bool IsNewRound(DateTime today)
    {
        // 마지막 칸까지 받았고 오늘 다시 받을 수 있으면 새 바퀴다
        return ClaimedCount == DayCount && CanClaim(today);
    }

    // 일차가 1~7 안인지 확인하고, 밖이면 예외로 알린다
    private static void ValidateDay(int day)
    {
        // 1~7일차 밖이면 예외를 던진다
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1 이상 {DayCount} 이하여야 합니다.");
        }
    }
}
