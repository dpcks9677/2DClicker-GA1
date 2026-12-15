using System.Collections.Generic;
using UnityEngine;

// 출석 보상 기획 값(AttendanceRewardSpec) 7줄을 담는 테이블 에셋
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new List<AttendanceRewardSpec>();

    // 1일차부터 7일차까지의 보상 기획 값. 코드에서는 읽기만 한다
    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;
}
