using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// AttendanceRewardTableSO의 보상 읽기와 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string AssetPath = "Assets/07_Data/AttendanceRewardTable.asset";

    private AttendanceRewardTableSO _table;

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 표만 지운다. 에셋에서 읽은 표는 담지 않는다.
        if (_table != null)
        {
            UnityEngine.Object.DestroyImmediate(_table);
        }
    }

    // 직렬화 필드를 JSON으로 채워 표를 만든다. specialDay 칸만 종류와 수량을 따로 준다.
    private void CreateTable(int count = 7, string amount = "100", int specialDay = 0,
        CurrencyType specialType = CurrencyType.Gold, string specialAmount = "100")
    {
        // 칸마다 JSON 한 덩어리를 만든다.
        List<string> rewards = new List<string>();
        for (int day = 1; day <= count; day++)
        {
            bool isSpecial = day == specialDay;
            int type = (int)(isSpecial ? specialType : CurrencyType.Gold);
            rewards.Add("{\"_type\":" + type + ",\"_amount\":" + (isSpecial ? specialAmount : amount) + "}");
        }

        // 표를 만들고 목록을 덮어쓴다.
        _table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_rewards\":[" + string.Join(",", rewards) + "]}", _table);
    }

    // 기획 값 에셋을 읽는다. 없으면 이유를 적어 실패한다.
    private static AttendanceRewardTableSO LoadAsset()
    {
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(AssetPath);
        Assert.That(table, Is.Not.Null, "에셋이 없습니다: " + AssetPath);
        return table;
    }

    [Test]
    public void AttendanceRewardTableasset에서_1일차를_읽으면_골드_100이다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 1일차 보상을 읽는다.
        Currency reward = table.GetReward(1);

        // 확인: 정해진 종류와 수량이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void AttendanceRewardTableasset에서_3일차를_읽으면_젬_5다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 3일차 보상을 읽는다.
        Currency reward = table.GetReward(3);

        // 확인: 정해진 종류와 수량이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void AttendanceRewardTableasset에서_7일차를_읽으면_젬_100이다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 7일차 보상을 읽는다.
        Currency reward = table.GetReward(7);

        // 확인: 정해진 종류와 수량이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 항목_7개_수량_모두_0_초과_종류_골드_또는_젬인_표는_빈_목록을_돌려준다()
    {
        // 준비: 골드와 젬이 섞인 올바른 7칸 표를 만든다.
        CreateTable(specialDay: 3, specialType: CurrencyType.Gem);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void AttendanceRewardTableasset은_빈_목록을_돌려준다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = table.Validate();

        // 확인: 틀린 점이 없어야 한다.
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
        CreateTable(specialDay: 4, specialAmount: "0");

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 수량이_모두_0점5인_7칸_표는_빈_목록을_돌려준다()
    {
        // 준비: 수량이 모두 0.5인 표를 만든다.
        CreateTable(amount: "0.5");

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Is.Empty);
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
        CreateTable(specialDay: 4, specialAmount: "-1");

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 수량이_NaN인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 수량이 NaN인 표를 만든다.
        CreateTable(specialDay: 4, specialAmount: "NaN");

        // 준비 확인: 값이 실제로 NaN로 채워졌는지 본다.
        Assert.That(_table.Rewards[3].Amount, Is.NaN);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 4일차를 알리는 내용이 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 수량이_무한대인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 수량이 무한대인 표를 만든다.
        CreateTable(specialDay: 4, specialAmount: "Infinity");

        // 준비 확인: 값이 실제로 무한대로 채워졌는지 본다.
        Assert.That(_table.Rewards[3].Amount, Is.EqualTo(double.PositiveInfinity));

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 4일차를 알리는 내용이 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 종류가_Count인_항목이_있으면_그_칸_번호가_든_목록을_돌려준다()
    {
        // 준비: 4일차 종류가 Count인 표를 만든다.
        CreateTable(specialDay: 4, specialType: CurrencyType.Count);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 기대한 내용이 목록에 있어야 한다.
        Assert.That(errors, Has.Some.Contains("4"));
    }

    [Test]
    public void 항목이_6개이고_수량이_0인_항목도_있으면_두_이유가_모두_목록에_든다()
    {
        // 준비: 항목이 6개이고 4일차 수량이 0인 표를 만든다.
        CreateTable(6, specialDay: 4, specialAmount: "0");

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
        CreateTable(specialDay: 4, specialType: CurrencyType.Gem, specialAmount: "7");
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(3, today.AddDays(-1));

        // 실행: 오늘 받을 칸의 보상을 읽는다.
        Currency reward = _table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 4일차 보상이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 7)));
    }

    [Test]
    public void AttendanceRewardTableasset에서_2칸_어제_수령의_GetClaimableDay로_읽으면_젬_5다()
    {
        // 준비: 기획 값 에셋과 어제 받은 2칸 출석을 만든다.
        AttendanceRewardTableSO table = LoadAsset();
        DateTime today = new DateTime(2026, 1, 15);
        Attendance attendance = new Attendance(2, today.AddDays(-1));

        // 실행: 오늘 받을 칸의 보상을 읽는다.
        Currency reward = table.GetReward(attendance.GetClaimableDay(today).Value);

        // 확인: 젬 5여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }
}
