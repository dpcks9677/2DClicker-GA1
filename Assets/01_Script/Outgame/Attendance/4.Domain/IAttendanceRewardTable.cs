using System.Collections.Generic;

// 일차별 출석 보상을 읽고 검사하는 약속. 에셋(SO)과 서버 응답(DTO)이 같이 구현한다.
public interface IAttendanceRewardTable
{
    Currency GetReward(int day);

    // 틀린 점 목록을 돌려준다. 비어 있으면 통과다.
    IReadOnlyList<string> Validate();
}
