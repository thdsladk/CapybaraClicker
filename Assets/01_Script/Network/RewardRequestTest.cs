using UnityEngine;

// 서버의 출석 보상 테이블(JSON)을 ServerApi로 받아 JsonUtility로 읽고 Console에 찍어 보는 연습 스크립트
public class RewardRequestTest : MonoBehaviour
{
    // 서버의 출석 보상 테이블 경로.
    private const string RewardTablePath = "/tables/attendance_reward";

    private async void Start()
    {
        // 1. 서버에 출석 보상 테이블을 요청하고 응답을 기다린다.
        ServerResponse response = await ServerApi.GetAsync(RewardTablePath);

        // 실패했으면 JSON을 읽기 전에 끝낸다. 이유는 ServerApi가 Console에 남긴다.
        if (!response.IsSuccess) return;

        // 2. 응답 본문을 출석 보상 테이블로 바꾼다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);

        // 3. 보상을 한 줄씩 찍는다.
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
