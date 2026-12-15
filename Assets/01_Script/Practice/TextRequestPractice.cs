using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 목표 : 웹(HTTP)서버가 제공해주는 텍스트를 받아온다.
public class TextRequestPractice : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/";

    private async void Start()
    {
        // 텍스트를 받아 올 때까지 기다린다.
        await GetText();
    }

    private async UniTask GetText()
    {
        // HTTP(문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고있다.

        // 1. 주소로 보낸 요청 객체를 만든다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        try
        {
            // 2. 요청을 보낸다. 응답이 올 때까지 비동기로 기다린다. UniTask로 기다리면 연결 실패와 400·500 응답이 예외로 온다.
            await request.SendWebRequest().ToUniTask();
        }
        catch (UnityWebRequestException exception)
        {
            // 3. 요청이 실패했으면 이유를 남기고 끝낸다.
            Debug.LogError($"텍스트를 받지 못했습니다. {_url} / {exception.Result}, {exception.Error}");
            return;
        }

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
    }
}
