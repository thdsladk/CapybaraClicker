using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화와 업그레이드 레벨을 한 데이터로 들고 서버와 주고받는 저장소. 값이 바뀌면 OnChanged로 알리고, 언제 보낼지는 PlayerDataAutoSaver가 정한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();
    private string _token;

    // 값이 바뀌었음을 알린다. 바로 저장해야 하는 변경이면 true를 넘긴다.
    public event Action<bool> OnChanged;

    public PlayerDataRepository(string token = null)
    {
        if (string.IsNullOrEmpty(token))
        {
            _token = "";
        }

        _token = token;
    }

    // 서버 로드 / 세이브
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _token);

        if (response.IsSuccess)
        {
            // JsonUtility는 Dictionary를 읽지 못하므로 Newtonsoft로 읽는다. 본문이 비어 있으면 null이 나오므로, 예외를 던져 불러오기 실패로 알린다.
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ??
                    throw new Exception("서버가 보낸 플레이어 데이터가 비어 있습니다.");
        }
        else
        {
            // 실패 한다면 
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    // 지금 데이터를 서버로 보내고 성공했는지 돌려준다.
    public async UniTask<bool> SaveAsync()
    {
        // Dictionary까지 JSON으로 바꾼다. 예: {"currencies":{"Gold":123.0},"upgrades":{"ClickFlat":2}}
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _token);
        Debug.Log(response.IsSuccess ? "서버 저장 완료" : "서버 저장 실패");

        return response.IsSuccess;
    }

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