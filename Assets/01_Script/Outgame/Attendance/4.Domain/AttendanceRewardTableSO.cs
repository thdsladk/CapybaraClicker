using System.Collections.Generic;
using UnityEngine;

// 출석 7칸의 보상(AttendanceReward) 목록을 담는 테이블 에셋. Inspector에서 채우고 코드에서는 읽기만 한다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;
}
