using System;
using System.Collections.Generic;
using UnityEngine;

// 일차별 출석 보상 목록을 들고 있는 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject, IAttendanceRewardTable
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public Currency GetReward(int day)
    {
        // 일차는 1부터 한 바퀴의 칸 수까지다.
        if (day < 1 || day > Attendance.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 합니다.");
        }

        // 일차의 보상 줄을 재화 값으로 바꾼다.
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }

    // 틀린 점 목록을 돌려준다. 비어 있으면 통과다.
    public IReadOnlyList<string> Validate()
    {
        // 틀린 점을 모을 목록을 만든다.
        List<string> errors = new List<string>();

        // 항목 수는 한 바퀴의 칸 수와 같아야 한다.
        if (_rewards.Count != Attendance.DayCount)
        {
            errors.Add($"항목 수가 {Attendance.DayCount}개여야 합니다(현재 {_rewards.Count}개).");
        }

        // 칸마다 수량과 종류를 본다.
        for (int i = 0; i < _rewards.Count; i++)
        {
            AddRewardErrors(errors, i + 1, _rewards[i]);
        }

        return errors;
    }

    private static void AddRewardErrors(List<string> errors, int day, AttendanceReward reward)
    {
        // 수량은 0보다 큰 유한한 수여야 한다. NaN은 0보다 크지 않다.
        if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
        {
            errors.Add($"{day}일차: 수량은 0보다 큰 유한한 수여야 합니다(현재 {reward.Amount}).");
        }

        // 종류는 골드나 젬이어야 한다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"{day}일차: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.Type}).");
        }
    }
}
