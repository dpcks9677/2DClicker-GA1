// 출석 기록과 재화 지급을 정해진 순서(기록 먼저, 지급 나중)로 묶은 유스케이스
public class ClaimAttendanceUseCase
{
    // 오늘 받을 수 있는지 (UI의 ClaimButton 상태)
    public bool CanExecute()
    {
        // 매니저가 오늘 받을 수 있다고 하면 실행할 수 있다
        return AttendanceManager.Instance.CanClaim;
    }

    // 다시 확인한 뒤 AttendanceManager.TryClaim → CurrencyManager.Add 순서로 실행하고 성공 여부를 돌려준다
    public bool Execute()
    {
        // 다시 확인해서 받을 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 출석 기록을 먼저 남긴다 (끊겨도 중복 지급은 없다)
        if (!AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 기록이 끝난 뒤 받은 칸의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
