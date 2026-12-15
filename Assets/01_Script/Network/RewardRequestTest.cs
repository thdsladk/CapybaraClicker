using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 서버의 출석 보상 테이블(JSON)을 받아 JsonUtility로 읽고 Console에 찍어 보는 연습 스크립트
public class RewardRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    private async void Start()
    {
        // 1. 주소로 보낼 GET 요청을 만든다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        try
        {
            // 2. 요청을 보내고 응답을 기다린다. UniTask로 기다리면 실패가 예외로 온다.
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            // 실패했으면 이유를 남기고 JSON을 읽기 전에 끝낸다.
            Debug.LogError($"출석 보상 테이블을 받지 못했습니다: {exception.Result}, {exception.Error}");
            return;
        }

        // 3. 요청에 성공하면 응답 본문을 출석 보상 테이블로 바꾼다.
        string json = request.downloadHandler.text;
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);

        // 4. 보상을 한 줄씩 찍는다.
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
