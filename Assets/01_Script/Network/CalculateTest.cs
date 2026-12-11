using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CalculateTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/";
    [SerializeField] private RawImage _rawImage;
    [SerializeField] private int _number1 = 30;
    [SerializeField] private int _number2 = 50;

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        // HTTP(문자열 전송 약속) 웹 서버는 
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고있다.


        // 매개변수 파라미터
        string finalUrl = $"";
        // 1. 주소로 보낸 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        // 2. 요청을 보낸다. (함수를 실행한다.)
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다. {_url}");
            yield break;
        }

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);

        Debug.Log(_rawImage.texture.height + "x" + _rawImage.texture.width);

        // 크기 보정
        _rawImage.SetNativeSize();
    }
}