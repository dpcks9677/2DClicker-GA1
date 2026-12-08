using System;

// 모은 클릭 수와 충전 규칙을 가진 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public int ChargedCount { get; private set; }

    public float GaugeRatio => (float)ChargedCount / _spec.RequiredClicks;

    public string PercentText => $"{ChargedCount * 100 / _spec.RequiredClicks}%";

    public Fever(FeverSpec spec)
    {
        // 기획 값이 비어 있으면 만들 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 비어 있습니다.");
        }

        // 기획 값이 말이 되는지 확인한다.
        Validate(spec);

        _spec = spec;
    }

    public bool TryCharge()
    {
        // 모은 클릭 수를 하나 올린다.
        ChargedCount++;
        return true;
    }

    private static void Validate(FeverSpec spec)
    {
        // 필요 클릭 수는 0보다 커야 한다.
        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.RequiredClicks, "필요 클릭(RequiredClicks)은 0보다 커야 합니다.");
        }

        // 시간은 0보다 큰 유한한 수여야 한다.
        if (double.IsNaN(spec.DurationSeconds) || double.IsInfinity(spec.DurationSeconds) || spec.DurationSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DurationSeconds, "시간(DurationSeconds)은 0보다 큰 유한한 수여야 합니다.");
        }

        // 대미지 배수는 1보다 큰 유한한 수여야 한다.
        if (double.IsNaN(spec.DamageMultiplier) || double.IsInfinity(spec.DamageMultiplier) || spec.DamageMultiplier <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DamageMultiplier, "배수(DamageMultiplier)는 1보다 큰 유한한 수여야 합니다.");
        }
    }
}
