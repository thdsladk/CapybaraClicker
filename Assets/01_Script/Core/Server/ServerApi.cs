using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 API 서버에 요청을 보내고 응답(ServerResponse)을 돌려주는 정적 클래스. 서버 주소·시간 제한·실패 처리를 한곳에 모은다.
public static class ServerApi
{
    // 서버의 주소.
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 서버가 답하지 않을 때 기다리는 최대 시간(초).
    private const int TimeoutSeconds = 5;

    public static async UniTask<ServerResponse> GetAsync(string path)
    {
        // 1. 주소와 경로를 합쳐 GET 요청을 만든다. 예: /tables/attendance_reward
        using UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path);
        request.timeout = TimeoutSeconds;

        try
        {
            // 2. 요청을 보내고 응답을 기다린다. UniTask로 기다리면 연결 실패와 400·500 응답이 예외로 온다.
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            // 3. 실패했으면 이유를 남기고, 상태 코드와 서버가 보낸 본문을 실패 응답으로 돌려준다.
            Debug.LogError($"서버 요청에 실패했습니다: {path}, {exception.Result}, {exception.Error}");
            return new ServerResponse(exception.ResponseCode, exception.Text);
        }

        // 4. 성공했으면 상태 코드와 본문을 돌려준다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }
}
