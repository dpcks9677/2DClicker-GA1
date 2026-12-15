using System;
using System.Collections.Generic;

// 룰렛 보상표와 하루 횟수 상태를 들고 룰렛 규칙(남은 횟수, 가중치 뽑기)을 지키는 엔티티
public class Roulette : IReadOnlyRoulette
{
    // 휠의 칸 수 (휠 그림에 맞춰 고정)
    public const int SlotCount = 6;

    // 하루 무료 횟수
    public int DailySpinCount { get; }

    // 마지막으로 돌린 날에 쓴 횟수. TrySpin으로만 바뀐다
    public int UsedCount { get; private set; }

    // 마지막으로 돌린 날짜(시각 없음). 한 번도 돌리지 않았으면 null
    public DateTime? LastSpinDate { get; private set; }

    // 당첨될 수 있는 칸이 하나라도 있는지
    public bool HasWinnableSlot => _totalWeight > 0;

    // 칸 0부터 차례로 담은 보상 (개수가 0 이하인 칸은 0개로 담는다)
    private readonly Currency[] _rewards;

    // 칸마다 뽑기에 쓰는 가중치 (당첨되지 않는 칸은 0)
    private readonly int[] _weights;

    // 당첨될 수 있는 칸의 가중치 합
    private readonly int _totalWeight;

    // 보상표와 하루 횟수를 검사하고 칸별 보상과 가중치로 바꿔 들고 있는다
    public Roulette(IReadOnlyList<RouletteSlotSpec> slotSpecs, int dailySpinCount)
    {
        // 보상표가 없으면 만들 수 없다
        if (slotSpecs == null)
        {
            throw new ArgumentNullException(nameof(slotSpecs), "룰렛 보상표가 없습니다.");
        }

        // 보상표는 휠의 칸 수만큼 있어야 한다
        if (slotSpecs.Count != SlotCount)
        {
            throw new ArgumentException($"룰렛 보상표는 {SlotCount}칸이어야 합니다: {slotSpecs.Count}칸", nameof(slotSpecs));
        }

        // 하루 횟수는 1 이상이어야 한다
        if (dailySpinCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySpinCount), dailySpinCount, "하루 무료 횟수는 1 이상이어야 합니다.");
        }

        // 칸마다 검사하고 보상과 가중치로 바꿔 담는다
        _rewards = new Currency[SlotCount];
        _weights = new int[SlotCount];
        for (int i = 0; i < SlotCount; i++)
        {
            // 빈 칸은 쓸 수 없다
            RouletteSlotSpec spec = slotSpecs[i];
            if (spec == null)
            {
                throw new ArgumentException($"[칸 {i}] 보상 칸이 비어 있습니다.", nameof(slotSpecs));
            }

            // 룰렛 보상은 골드나 젬만 줄 수 있다
            if (spec.CurrencyType != CurrencyType.Gold && spec.CurrencyType != CurrencyType.Gem)
            {
                throw new ArgumentException($"[칸 {i}] 룰렛 보상은 골드나 젬이어야 합니다: {spec.CurrencyType}", nameof(slotSpecs));
            }

            // NaN과 무한대는 개수로 쓸 수 없다
            if (double.IsNaN(spec.Amount) || double.IsInfinity(spec.Amount))
            {
                throw new ArgumentException($"[칸 {i}] 보상 개수는 유한한 숫자여야 합니다: {spec.Amount}", nameof(slotSpecs));
            }

            // 개수가 0 이하인 칸은 0개로 담고, 가중치 0으로 뽑기에서 뺀다 (스펙이 허용한 값)
            bool winnable = spec.Amount > 0 && spec.Weight > 0;
            _rewards[i] = new Currency(spec.CurrencyType, Math.Max(0, spec.Amount));
            _weights[i] = winnable ? spec.Weight : 0;
            _totalWeight += _weights[i];
        }

        // 하루 횟수를 담는다
        DailySpinCount = dailySpinCount;
    }

    // 보상표를 검사하고, 저장된 쓴 횟수와 마지막으로 돌린 날짜로 상태를 되살린다 (lastSpinDate의 시각은 버린다)
    public Roulette(IReadOnlyList<RouletteSlotSpec> slotSpecs, int dailySpinCount, int usedCount, DateTime? lastSpinDate)
        : this(slotSpecs, dailySpinCount)
    {
        // 쓴 횟수는 음수일 수 없다 (보정은 호출하는 쪽이 한다. 하루 횟수보다 큰 값은 남은 횟수 0으로 계산된다)
        if (usedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "쓴 횟수는 0 이상이어야 합니다.");
        }

        // 돌린 적이 있다는데 날짜가 없는 상태는 만들 수 없다
        if (usedCount >= 1 && lastSpinDate == null)
        {
            throw new ArgumentException($"쓴 횟수가 {usedCount}인데 마지막으로 돌린 날짜가 없습니다.", nameof(lastSpinDate));
        }

        // 쓴 횟수를 되살리고, 날짜는 시각을 버려 담는다
        UsedCount = usedCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    // 칸(0~5)의 보상
    public Currency GetReward(int slotIndex)
    {
        // 칸 범위 밖이면 읽을 수 없다
        if (slotIndex < 0 || slotIndex >= SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex), slotIndex, $"칸은 0 이상 {SlotCount - 1} 이하여야 합니다.");
        }

        // 담아 둔 보상을 돌려준다
        return _rewards[slotIndex];
    }

    // today 기준 남은 횟수 (마지막으로 돌린 날보다 뒤이면 다시 가득 찬다)
    public int GetRemaining(DateTime today)
    {
        // 오늘 쓴 횟수를 하루 횟수에서 빼고, 0 밑으로는 내려가지 않는다
        return Math.Max(0, DailySpinCount - GetUsedCount(today));
    }

    // today에 돌릴 수 있는지 (남은 횟수가 있고 당첨될 칸이 있어야 한다)
    public bool CanSpin(DateTime today)
    {
        // 두 조건을 모두 만족해야 돌릴 수 있다
        return HasWinnableSlot && GetRemaining(today) > 0;
    }

    // 돌릴 수 있으면 횟수를 1 쓰고, roll(0 이상 1 미만)로 당첨 칸을 골라 그 칸 번호와 보상을 돌려준다
    public bool TrySpin(DateTime today, double roll, out int slotIndex, out Currency reward)
    {
        // roll은 0 이상 1 미만이어야 한다
        if (!(roll >= 0 && roll < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, "roll은 0 이상 1 미만이어야 합니다.");
        }

        // 돌릴 수 없으면 실패하고 결과는 비워 둔다
        if (!CanSpin(today))
        {
            slotIndex = -1;
            reward = default;
            return false;
        }

        // 가중치 비율로 당첨 칸을 고른다
        slotIndex = PickSlot(roll);
        reward = _rewards[slotIndex];

        // 오늘 쓴 횟수를 하나 올리고, 날짜는 앞으로만 옮긴다 (시계를 되돌려도 과거로 덮어쓰지 않는다)
        UsedCount = GetUsedCount(today) + 1;
        if (LastSpinDate == null || today.Date > LastSpinDate.Value)
        {
            LastSpinDate = today.Date;
        }

        return true;
    }

    // today 기준 쓴 횟수 (마지막으로 돌린 날보다 뒤이면 0으로 본다)
    private int GetUsedCount(DateTime today)
    {
        // 한 번도 돌리지 않았거나 날이 바뀌었으면 쓴 횟수는 0이다
        if (LastSpinDate == null || today.Date > LastSpinDate.Value)
        {
            return 0;
        }

        // 같은 날이거나 시계가 과거로 갔으면 저장된 횟수를 그대로 쓴다
        return UsedCount;
    }

    // roll을 누적 가중치 비율과 견줘 당첨 칸을 고른다
    private int PickSlot(double roll)
    {
        // 칸을 차례로 보며 누적 비율이 roll보다 커지는 첫 칸을 고른다
        int cumulative = 0;
        int lastWinnable = -1;
        for (int i = 0; i < SlotCount; i++)
        {
            // 당첨되지 않는 칸은 건너뛴다
            if (_weights[i] <= 0)
            {
                continue;
            }

            // 누적 가중치를 비율로 바꿔 roll과 견준다
            cumulative += _weights[i];
            lastWinnable = i;
            if (roll < (double)cumulative / _totalWeight)
            {
                return i;
            }
        }

        // 소수 오차로 끝까지 못 골랐으면 마지막 당첨 가능 칸을 고른다
        return lastWinnable;
    }
}
