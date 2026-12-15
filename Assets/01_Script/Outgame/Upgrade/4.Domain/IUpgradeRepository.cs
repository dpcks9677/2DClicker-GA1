public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);
    int LoadLevel(UpgradeType type);
}
