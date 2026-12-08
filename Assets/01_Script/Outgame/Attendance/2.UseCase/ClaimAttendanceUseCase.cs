// 오늘의 출석 보상을 받는 일을 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 아직 받지 않았으면 받을 수 있다.
        return AttendanceManager.Instance.CanClaim;
    }
}
