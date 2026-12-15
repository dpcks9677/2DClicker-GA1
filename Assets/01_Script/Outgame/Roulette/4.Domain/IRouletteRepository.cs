using System;

// 룰렛 상태(쓴 횟수, 마지막으로 돌린 날짜)를 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface IRouletteRepository
{
    // 룰렛의 UsedCount와 LastSpinDate를 저장한다
    void Save(IReadOnlyRoulette roulette);

    // 저장된 쓴 횟수를 읽는다 (없으면 0). 범위 보정은 호출하는 쪽이 한다
    int LoadUsedCount();

    // 저장된 마지막으로 돌린 날짜를 읽는다. 기록이 없거나 해석할 수 없으면 null
    DateTime? LoadLastSpinDate();
}
