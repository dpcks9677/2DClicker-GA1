// 피버를 읽기만 하는 약속.
public interface IReadOnlyFever
{
    int ChargedCount { get; }

    // 피버 중이면 남은 시간 / 피버 시간, 아니면 모은 클릭 / 필요한 클릭.
    float GaugeRatio { get; }

    // 정수 계산으로 내림한 "3%" 꼴의 글자. 피버 중이면 "MAX!".
    string PercentText { get; }

    // 피버 중인지.
    bool IsActive { get; }

    // 피버 남은 시간. 피버가 아니면 0.
    double RemainingSeconds { get; }

    // 피버 중이면 기획 값의 배수, 아니면 1.
    double DamageMultiplier { get; }
}
