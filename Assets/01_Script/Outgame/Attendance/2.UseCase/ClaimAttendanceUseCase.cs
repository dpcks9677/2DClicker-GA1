// 오늘의 출석 보상을 받는 일을 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 보상 표를 받았고 오늘 아직 받지 않았으면 받을 수 있다.
        return AttendanceManager.Instance.IsRewardLoaded && AttendanceManager.Instance.CanClaim;
    }

    // 오늘 보상을 받아 지급한다. 받았으면 true다.
    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다.
        if (!CanExecute())
        {
            return false;
        }

        // 수령하면 받을 칸이 없어지므로 보상을 먼저 읽는다.
        AttendanceManager attendance = AttendanceManager.Instance;
        Currency reward = attendance.GetReward(attendance.ClaimableDay.Value);

        // 수령 기록이 성공해야 지급한다.
        if (!attendance.TryClaim())
        {
            return false;
        }

        // 보상을 지급한다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
