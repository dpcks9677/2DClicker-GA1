using System;
using System.Collections.Generic;

// 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

// 출석 보상 테이블 전체. 서버가 rewards라는 이름으로 보낸 목록이 담긴다
[Serializable]
public class AttendanceRewardTableDTO : IAttendanceRewardTable
{
    public List<AttendanceRewardDTO> rewards;

    public Currency GetReward(int day)
    {
        // 일차는 1부터 한 바퀴의 칸 수까지다.
        if (day < 1 || day > Attendance.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 합니다.");
        }

        // 일차의 보상 줄을 재화 값으로 바꾼다.
        AttendanceRewardDTO reward = rewards[day - 1];
        return new Currency(Enum.Parse<CurrencyType>(reward.type), reward.amount);
    }

    // 틀린 점 목록을 돌려준다. 비어 있으면 통과다.
    public IReadOnlyList<string> Validate()
    {
        // 틀린 점을 모을 목록을 만든다. 서버가 목록을 빼먹었으면 빈 표로 본다.
        List<string> errors = new List<string>();
        int count = rewards?.Count ?? 0;

        // 항목 수는 한 바퀴의 칸 수와 같아야 한다.
        if (count != Attendance.DayCount)
        {
            errors.Add($"항목 수가 {Attendance.DayCount}개여야 합니다(현재 {count}개).");
        }

        // 칸마다 수량과 종류를 본다.
        for (int i = 0; i < count; i++)
        {
            AddRewardErrors(errors, i + 1, rewards[i]);
        }

        return errors;
    }

    private static void AddRewardErrors(List<string> errors, int day, AttendanceRewardDTO reward)
    {
        // 수량은 0보다 커야 한다.
        if (reward.amount <= 0)
        {
            errors.Add($"{day}일차: 수량은 0보다 커야 합니다(현재 {reward.amount}).");
        }

        // 종류는 골드나 젬이어야 한다. 이름이 없는 종류도 걸러낸다.
        if (!Enum.TryParse(reward.type, out CurrencyType type) || (type != CurrencyType.Gold && type != CurrencyType.Gem))
        {
            errors.Add($"{day}일차: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.type}).");
        }
    }
}
