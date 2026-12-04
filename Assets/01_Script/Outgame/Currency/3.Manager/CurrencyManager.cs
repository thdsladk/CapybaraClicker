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

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 재화가 바뀌면 바뀐 뒤의 잔액(종류 포함)을 알린다.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 칸마다 자기 종류의 0으로 시작한다. 기본값은 모두 골드 0이라 종류를 맞춰 둔다.
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = new Currency((CurrencyType)i, 0);
        }
    }

    public Currency Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않는다.
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더한다.
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 재화가 바뀌었다고 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency cost)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 재화를 뺀다.
        _balances[index] -= cost;

        // 재화가 바뀌었음을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
