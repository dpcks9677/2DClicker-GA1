using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// AttendanceRewardTableDTO의 보상 읽기와 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableDTOTests
{
    private AttendanceRewardTableDTO _table;

    // 서버가 보내는 모양의 JSON으로 표를 만든다. specialDay 칸만 종류와 수량을 따로 준다.
    private void CreateTable(int count = 7, int amount = 100, int specialDay = 0,
        string specialType = "Gold", int specialAmount = 100)
    {
        // 칸마다 JSON 한 덩어리를 만든다.
        List<string> rewards = new List<string>();
        for (int day = 1; day <= count; day++)
        {
            bool isSpecial = day == specialDay;
            rewards.Add("{\"day\":" + day + ",\"type\":\"" + (isSpecial ? specialType : "Gold") + "\",\"amount\":" + (isSpecial ? specialAmount : amount) + "}");
        }

        // JSON을 표로 바꾼다.
        _table = JsonUtility.FromJson<AttendanceRewardTableDTO>("{\"rewards\":[" + string.Join(",", rewards) + "]}");
    }

    [Test]
    public void 항목_7개_수량_모두_0_초과_종류_골드_또는_젬인_표는_빈_목록을_돌려준다()
    {
        // 준비: 골드와 젬이 섞인 올바른 7칸 표를 만든다.
        CreateTable(specialDay: 3, specialType: "Gem");

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void 항목이_6개이면_항목_수_이유가_든_목록을_돌려준다()
    {
        // 준비: 항목이 6개인 표를 만든다.
        CreateTable(6);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목"));
    }

    [Test]
    public void 항목이_8개이면_항목_수_이유가_든_목록을_돌려준다()
    {
        // 준비: 항목이 8개인 표를 만든다.
        CreateTable(8);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목"));
    }

    [Test]
    public void 수량이_0인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 수량이 0인 표를 만든다.
        CreateTable(specialDay: 4, specialAmount: 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 일차가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 항목이 7개인 표를 만든다.
        CreateTable(7);

        // 실행·확인: 0일차를 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => _table.GetReward(0));
    }

    [Test]
    public void 항목이_8개인_표에서_일차가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 항목이 8개인 표를 만든다.
        CreateTable(8);

        // 실행·확인: 8일차를 읽으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => _table.GetReward(8));
    }

    [Test]
    public void 수량이_음수인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 수량이 음수인 표를 만든다.
        CreateTable(specialDay: 4, specialAmount: -1);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 종류가_Count인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 종류가 Count인 표를 만든다.
        CreateTable(specialDay: 4, specialType: "Count");

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 항목이_6개이고_수량이_0인_항목도_있으면_두_이유가_모두_목록에_든다()
    {
        // 준비: 항목이 6개이고 4일차 수량이 0인 표를 만든다.
        CreateTable(6, specialDay: 4, specialAmount: 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("항목"));
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void GetReward_4일차만_젬_7인_표에서_3칸_어제_수령의_GetClaimableDay로_읽으면_젬_7이다()
    {
        // 준비: 4일차만 젬 7인 표와 어제 받은 3칸 출석을 만든다.
        CreateTable(specialDay: 4, specialType: "Gem", specialAmount: 7);
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(3, today.AddDays(-1));

        // 실행: 오늘 받을 칸의 보상을 읽는다.
        Currency reward = _table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 4일차 보상이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 7)));
    }

}
