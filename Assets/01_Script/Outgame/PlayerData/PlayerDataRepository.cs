using System;
using Cysharp.Threading.Tasks;

// 재화와 업그레이드 레벨을 한 데이터로 들고 있는 저장소의 공통 부모. 어디에서 불러오고 어디에 저장하는지만 자식이 정한다. 값이 바뀌면 OnChanged로 알리고, 언제 저장할지는 PlayerDataAutoSaver가 정한다.
public abstract class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    protected PlayerData _data = new PlayerData();

    // 값이 바뀌었음을 알린다. 바로 저장해야 하는 변경이면 true를 넘긴다.
    public event Action<bool> OnChanged;

    // 저장된 데이터를 _data로 불러온다. 실패하면 예외를 던진다.
    public abstract UniTask LoadAsync();

    // 지금 _data를 저장하고 성공했는지 돌려준다.
    public abstract UniTask<bool> SaveAsync();

    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/불러오기

    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;

        // 젬 같은 하드 커런시는 바로 저장하도록 알린다.
        OnChanged?.Invoke(balance.Type.IsHardCurrency());
    }

    public Currency Load(CurrencyType type)
    {
        if (_data.currencies.ContainsKey(type))
        {
            return new Currency(type, _data.currencies[type]);
        }

        // 저장된 값이 없으면 요청한 종류의 0으로 돌려준다.
        return new Currency(type, 0);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        _data.upgrades[type] = level;

        OnChanged?.Invoke(false);
    }

    public int LoadLevel(UpgradeType type)
    {
        if (_data.upgrades.ContainsKey(type))
        {
            return _data.upgrades[type];
        }

        // 저장된 값이 없으면 0레벨로 돌려준다.
        return 0;
    }
}