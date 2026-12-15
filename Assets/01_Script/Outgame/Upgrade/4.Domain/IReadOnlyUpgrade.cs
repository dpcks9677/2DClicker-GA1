// 업그레이드를 읽기만 하는 약속. UI와 UseCase는 레벨을 직접 바꾸지 못하고 UpgradeManager.TryLevelUp으로만 올린다.
public interface IReadOnlyUpgrade
{
    UpgradeType Type { get; }
    UpgradeSpec Spec { get; }
    int Level { get; }
    bool IsMaxLevel { get; }
    Currency Cost { get; }
    double Effect { get; }
}
