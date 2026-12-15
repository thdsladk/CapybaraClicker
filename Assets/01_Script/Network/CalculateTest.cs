using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CalculateTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/";
    [SerializeField] private RawImage _rawImage;
    [SerializeField] private int _number1 = 30;
    [SerializeField] private int _number2 = 50;

    private async void Start()
    {
        // 응답을 받을 때까지 기다린다.
        await GetText();
    }

    private async UniTask GetText()
    {
        // HTTP(문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고있다.


        // 매개변수 파라미터
        string finalUrl = $"";
        // 1. 주소로 보낸 요청 객체를 만든다.
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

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

        // 기다리는 동안 이 오브젝트가 사라졌으면 화면에 적용하지 않는다.
        if (_rawImage == null) return;

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);

        Debug.Log(_rawImage.texture.height + "x" + _rawImage.texture.width);

        // 크기 보정
        _rawImage.SetNativeSize();
    }
}