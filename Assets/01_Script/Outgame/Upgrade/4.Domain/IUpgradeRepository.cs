// 업그레이드 레벨을 저장하고 불러오는 약속.
public interface IUpgradeRepository
{
    void SaveLevel(UpgradeType type, int level);
    int LoadLevel(UpgradeType type);
}
