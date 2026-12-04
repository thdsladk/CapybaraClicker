using System;
using UnityEngine;

// 골드·젬 잔액을 보관하고 더하기·빼기를 맡는 싱글톤. 잔액이 바뀌면 OnCurrencyChanged로 알린다.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD : 찾기,읽기,,,삭제)
    // B : Browse
    // R : Read
    // E : Edit
    // A : Add
    // D : Delete

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    public double Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    // 재화가 바뀌면 바뀐 재화의 종류와 바뀐 뒤의 값을 알린다.
    public event Action<CurrencyType, double> OnCurrencyChanged;


    public void Add(CurrencyType type, double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 재화를 더한다.
        _balances[(int)type] += amount;

        // 재화가 바뀌었다고 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type, _balances[(int)type]);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_balances[(int)type] < amount)
        {
            return false;
        }

        // 재화를 뺀다.
        _balances[(int)type] -= amount;

        // 재화가 바뀌었음을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type, _balances[(int)type]);


        return true;
    }
}