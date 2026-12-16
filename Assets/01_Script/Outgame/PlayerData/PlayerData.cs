// 서버와 주고 받을 플레이어(유저) 데이터 클래스 

using System.Collections.Generic;

[System.Serializable]
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
}