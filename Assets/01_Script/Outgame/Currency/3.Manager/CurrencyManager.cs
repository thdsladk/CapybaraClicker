using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 골드·젬 잔액을 보관하고 더하기·빼기를 맡는 싱글톤. PlayerDataManager의 저장소에서 잔액을 불러와 바뀔 때마다 저장하고, 잔액이 바뀌면 OnCurrencyChanged로 알린다.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD : 찾기,읽기,,,삭제)
    // B : Browse
    // R : Read
    // E : Edit
    // A : Add
    // D : Delete

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // PlayerDataManager가 관리하는 통합 저장소. 로그인하지 않았으면 null이다.
    private ICurrencyRepository _repository;

    // 재화가 바뀌면 바뀐 뒤의 잔액(종류 포함)을 알린다.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 이메일이 있으면 PlayerDataManager의 통합 저장소를 쓰고, 없으면 경고하고 LoginScene을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (email != null)
        {
            _repository = PlayerDataManager.Instance.CurrencyRepository;
        }
        else
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");
        }

        // 칸마다 저장된 잔액으로 시작한다. 씬이 바뀌기 전 한 프레임 동안 읽혀도 되도록 저장소가 없으면 자기 종류의 0으로 채운다.
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository != null ? _repository.Load((CurrencyType)i) : new Currency((CurrencyType)i, 0);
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

        // 바뀐 잔액을 저장한다. 저장소가 없으면 저장하지 않는다.
        _repository?.Save(_balances[index]);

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

        // 바뀐 잔액을 저장한다. 저장소가 없으면 저장하지 않는다.
        _repository?.Save(_balances[index]);

        // 재화가 바뀌었음을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
