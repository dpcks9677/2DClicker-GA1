// 출석 보상 한 줄에서 Attendance가 읽는 값 (SO의 Spec과 서버 DTO가 함께 구현한다)
public interface IAttendanceRewardData
{
    // 보상 재화 종류
    CurrencyType CurrencyType { get; }

    // 보상 금액
    double Amount { get; }
}
