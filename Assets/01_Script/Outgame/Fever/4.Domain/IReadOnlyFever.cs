// 피버를 읽기만 하는 약속.
public interface IReadOnlyFever
{
    int ChargedCount { get; }

    // 모은 클릭 / 필요한 클릭.
    float GaugeRatio { get; }

    // 정수 계산으로 내림한 "3%" 꼴의 글자.
    string PercentText { get; }
}
