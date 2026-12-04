using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 IUpgradeRepository 구현.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void SaveLevel(UpgradeType type, int level)
    {
        // 종류별 키에 레벨을 넣는다.
        PlayerPrefs.SetInt(KeyPrefix + type, level);

        // 앱이 갑자기 꺼져도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public int LoadLevel(UpgradeType type)
    {
        // 저장된 값이 없으면 0레벨로 시작한다.
        return PlayerPrefs.GetInt(KeyPrefix + type, 0);
    }
}
