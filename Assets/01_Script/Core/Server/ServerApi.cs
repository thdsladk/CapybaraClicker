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

    // UniTask란 기존  C# Task를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 X
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음 
    public static async UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐 GET 요청을 만든다. 예: /tables/attendance_reward
        using UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path);
        request.timeout = TimeoutSeconds;

        try
        {
            // 2. 요청을 보내고 응답을 기다린다. UniTask로 기다리면 연결 실패와 400·500 응답이 예외로 온다.
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + token);
            }

            await request.SendWebRequest().ToUniTask();
        }
        catch (UnityWebRequestException exception)
        {
            // 3. 실패했으면 서버에 닿지 못했는지, 서버가 거절했는지 나눠 남기고, 상태 코드와 서버가 보낸 본문을 실패 응답으로 돌려준다.
            ServerResponse failed = new ServerResponse(exception.ResponseCode, exception.Text);
            Debug.LogError(failed.IsUnreachable
                ? $"서버에 연결할 수 없습니다: {path}, {exception.Error}"
                : $"서버 요청에 실패했습니다: {path}, {exception.Result}, {exception.Error}");
            return failed;
        }

        // 4. 성공했으면 상태 코드와 본문을 돌려준다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 1. 주소와 경로를 합쳐 GET 요청을 만든다. 예: /tables/attendance_reward
        using UnityWebRequest request = UnityWebRequest.Post(BaseUrl + path, json, "application/json");
        request.timeout = TimeoutSeconds;

        try
        {
            // 2. 요청을 보내고 응답을 기다린다. UniTask로 기다리면 연결 실패와 400·500 응답이 예외로 온다.
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + token);
            }

            await request.SendWebRequest().ToUniTask();
        }
        catch (UnityWebRequestException exception)
        {
            // 3. 실패했으면 서버에 닿지 못했는지, 서버가 거절했는지 나눠 남기고, 상태 코드와 서버가 보낸 본문을 실패 응답으로 돌려준다.
            ServerResponse failed = new ServerResponse(exception.ResponseCode, exception.Text);
            Debug.LogError(failed.IsUnreachable
                ? $"서버에 연결할 수 없습니다: {path}, {exception.Error}"
                : $"서버 요청에 실패했습니다: {path}, {exception.Result}, {exception.Error}");
            return failed;
        }

        // 4. 성공했으면 상태 코드와 본문을 돌려준다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }
}