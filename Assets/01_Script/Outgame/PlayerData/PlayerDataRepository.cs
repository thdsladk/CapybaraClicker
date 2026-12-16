using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 서버 로드 / 세이브
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            // JsonUtility는 Dictionary를 읽지 못하므로 Newtonsoft로 읽는다. 본문이 비어 있으면 null이 나오므로, 예외를 던져 불러오기 실패로 알린다.
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? throw new Exception("서버가 보낸 플레이어 데이터가 비어 있습니다.");
        }
        else
        {
            // 실패 한다면 
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        // Dictionary까지 JSON으로 바꾼다. 예: {"currencies":{"Gold":123.0},"upgrades":{"ClickFlat":2}}
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료");
        }
        else
        {
            Debug.Log("서버 저장 실패");
        }
    }

    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/불러오기

    public void Save(Currency balance)
    {
        Debug.Log("저장");

        _data.currencies[balance.Type] = balance.Amount;

        SaveAsync().Forget();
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

        SaveAsync().Forget();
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