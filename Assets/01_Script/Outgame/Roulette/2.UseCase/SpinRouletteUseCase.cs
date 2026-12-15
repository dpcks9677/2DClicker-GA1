// 룰렛 기록과 재화 지급을 정해진 순서(기록 먼저, 지급 나중)로 묶은 유스케이스
public class SpinRouletteUseCase
{
    // 오늘 돌릴 수 있는지 (UI의 SpinButton 상태)
    public bool CanExecute()
    {
        // 매니저가 오늘 돌릴 수 있다고 하면 실행할 수 있다
        return RouletteManager.Instance.CanSpin;
    }

    // 다시 확인한 뒤 RouletteManager.TrySpin → CurrencyManager.Add 순서로 실행하고, 당첨 칸과 보상을 돌려준다
    public bool Execute(out int slotIndex, out Currency reward)
    {
        // 결과를 비워 둔다
        slotIndex = -1;
        reward = default;

        // 다시 확인해서 돌릴 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 룰렛 기록을 먼저 남긴다 (끊겨도 중복 지급은 없다)
        if (!RouletteManager.Instance.TrySpin(out slotIndex, out reward))
        {
            return false;
        }

        // 기록이 끝난 뒤 당첨 칸의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
