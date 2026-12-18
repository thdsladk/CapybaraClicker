using System;
using System.Linq;
using System.Text.Json;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Supabase.Postgrest.Responses;
using UnityEngine;

// 플레이어 데이터를 게임 서버를 거치지 않고 Supabase의 player_data 테이블과 바로 주고받는 저장소. 로그인한 세션은 SupabaseManager의 Client가 요청에 싣는다.
public class SupabasePlayerDataRepository : PlayerDataRepository
{
    // 데이터 주인의 Supabase 사용자 id. 만들 때 정해 두어 나중에 다른 계정으로 로그인해도 그 계정에 저장하지 않는다.
    private readonly string _userId;

    public SupabasePlayerDataRepository()
    {
        _userId = SupabaseManager.Instance.Client.Auth.CurrentUser?.Id;
    }

    public override async UniTask LoadAsync()
    {
        // 로그인하지 않았으면 누구의 데이터인지 알 수 없다.
        if (string.IsNullOrEmpty(_userId))
        {
            throw new Exception("Supabase에 로그인하지 않아 데이터를 불러올 수 없습니다.");
        }

        // 내 행을 찾는다. 요청이 실패하면 SDK가 예외를 던지므로, 실패를 새 플레이어로 착각해 빈 데이터로 덮어쓰지 않는다.
        ModeledResponse<PlayerDataRow> response = await SupabaseManager.Instance.Client
            .From<PlayerDataRow>()
            .Where(row => row.UserId == _userId)
            .Get();

        // 요청은 성공했는데 행이 없으면 처음 하는 플레이어이므로 빈 데이터로 시작한다.
        PlayerDataRow myRow = response.Models.FirstOrDefault();
        if (myRow == null)
        {
            _data = new PlayerData();
            return;
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(myRow.Data.GetRawText()) ??
                throw new Exception("Supabase에 저장된 플레이어 데이터가 비어 있습니다.");
    }

    public override async UniTask<bool> SaveAsync()
    {
        // 게임 서버가 저장하는 것과 같은 모양의 JSON으로 바꾼다. 보내는 동안 값이 바뀌어도 이 순간의 값이 저장된다.
        using JsonDocument document = JsonDocument.Parse(JsonConvert.SerializeObject(_data));
        PlayerDataRow row = new PlayerDataRow { UserId = _userId, Data = document.RootElement };

        // 내 행이 있으면 덮어쓰고 없으면 만든다. 실패하면 SDK가 예외를 던지고, PlayerDataAutoSaver가 저장 실패로 보고 다시 시도한다.
        await SupabaseManager.Instance.Client.From<PlayerDataRow>().Upsert(row);
        Debug.Log("Supabase 저장 완료");

        return true;
    }
}
