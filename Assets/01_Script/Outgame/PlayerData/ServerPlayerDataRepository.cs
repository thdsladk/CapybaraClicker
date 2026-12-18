using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 플레이어 데이터를 게임 서버(FastAPI)의 /player와 주고받는 저장소.
public class ServerPlayerDataRepository : PlayerDataRepository
{
    private const string PlayerPath = "/player";

    // 로그인할 때 서버가 준 토큰. 누구의 데이터인지 서버에 알린다.
    private readonly string _token;

    public ServerPlayerDataRepository(string token = null)
    {
        _token = token;
    }

    public override async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, _token);
        if (!response.IsSuccess)
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }

        // JsonUtility는 Dictionary를 읽지 못하므로 Newtonsoft로 읽는다. 본문이 비어 있으면 null이 나오므로, 예외를 던져 불러오기 실패로 알린다.
        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ??
                throw new Exception("서버가 보낸 플레이어 데이터가 비어 있습니다.");
    }

    public override async UniTask<bool> SaveAsync()
    {
        // Dictionary까지 JSON으로 바꾼다. 예: {"currencies":{"Gold":123.0},"upgrades":{"ClickFlat":2}}
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync(PlayerPath, json, _token);
        Debug.Log(response.IsSuccess ? "서버 저장 완료" : "서버 저장 실패");

        return response.IsSuccess;
    }
}
