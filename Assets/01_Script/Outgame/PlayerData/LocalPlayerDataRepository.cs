using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 플레이어 데이터를 기기의 PlayerPrefs에 저장하는 저장소. 키 앞에 이메일을 붙여 계정마다 따로 저장한다.
public class LocalPlayerDataRepository : PlayerDataRepository
{
    private const string KeySuffix = "_PlayerData";

    private readonly string _key;

    public LocalPlayerDataRepository(string email)
    {
        // capy@clicker.dev_PlayerData처럼 이메일을 붙인 키를 만든다.
        _key = email + KeySuffix;
    }

    public override UniTask LoadAsync()
    {
        // 저장된 값이 없으면 처음 하는 플레이어이므로 빈 데이터로 시작한다.
        if (!PlayerPrefs.HasKey(_key))
        {
            _data = new PlayerData();
            return UniTask.CompletedTask;
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(PlayerPrefs.GetString(_key)) ??
                throw new Exception("기기에 저장된 플레이어 데이터가 비어 있습니다.");
        return UniTask.CompletedTask;
    }

    public override UniTask<bool> SaveAsync()
    {
        // JSON으로 저장하고, 앱이 갑자기 꺼져도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.SetString(_key, JsonConvert.SerializeObject(_data));
        PlayerPrefs.Save();

        return UniTask.FromResult(true);
    }
}
