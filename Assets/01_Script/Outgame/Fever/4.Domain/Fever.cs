using System;

// 클릭을 모아 피버를 시작하고, 시간이 다 되면 끝내고 비우는 규칙을 가진 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public int ChargedCount { get; private set; }

    public float GaugeRatio => IsActive
        ? (float)(RemainingSeconds / _spec.DurationSeconds)
        : (float)ChargedCount / _spec.RequiredClicks;

    public string PercentText => IsActive ? "MAX!" : $"{ChargedCount * 100 / _spec.RequiredClicks}%";

    public bool IsActive { get; private set; }

    public double RemainingSeconds { get; private set; }

    public double DamageMultiplier => IsActive ? _spec.DamageMultiplier : 1;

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
        // 피버 중에는 채우지 않는다.
        if (IsActive)
        {
            return false;
        }

        // 모은 클릭 수를 하나 올린다.
        ChargedCount++;

        // 필요 클릭에 닿으면 바로 피버를 시작한다.
        if (ChargedCount >= _spec.RequiredClicks)
        {
            IsActive = true;
            RemainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(double deltaSeconds)
    {
        // 피버가 아니거나 흐른 시간이 0 이하 또는 NaN이면 바꾸지 않는다.
        if (!IsActive || double.IsNaN(deltaSeconds) || deltaSeconds <= 0)
        {
            return false;
        }

        // 남은 시간을 줄인다.
        RemainingSeconds -= deltaSeconds;

        // 시간이 다 되면 피버를 끝내고 게이지를 비운다.
        if (RemainingSeconds <= 0)
        {
            IsActive = false;
            RemainingSeconds = 0;
            ChargedCount = 0;
        }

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
