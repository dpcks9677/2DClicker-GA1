using System;

// 출석 상태(받은 칸 수, 마지막으로 받은 날짜)를 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface IAttendanceRepository
{
    // 출석의 ClaimedCount와 LastClaimDate를 저장한다
    void Save(IReadOnlyAttendance attendance);

    // 저장된 받은 칸 수를 읽는다 (없으면 0). 0~7 범위 보정은 호출하는 쪽이 한다
    int LoadClaimedCount();

    // 저장된 마지막으로 받은 날짜를 읽는다. 기록이 없거나 해석할 수 없으면 null
    DateTime? LoadLastClaimDate();
}
