using System;
using UnityEngine;

// 골드·젬과 클릭 파워, 자동 파워 같은 게임 데이터를 관리하는 싱글톤 클래스.
// UI는 모르고, 재화가 바뀌면 OnCurrencyChanged로 알리기만 한다.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    private double _gold = 0.0;
    private double _gem = 0.0;

    // 재화가 바뀌면 바뀐 재화의 종류와 바뀐 뒤의 값을 알린다.
    public event Action<CurrencyType, double> OnCurrencyChanged;

    public double Gold => _gold;
    public double Gem => _gem;
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public void AddGold(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다.
        _gold += amount;

        // 골드가 바뀌었다고 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(CurrencyType.Gold, _gold);
    }

    public void AddGem(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 젬을 더한다.
        _gem += amount;

        // 젬이 바뀌었다고 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(CurrencyType.Gem, _gem);
    }
}
