using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 출석 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceTests
{
    // 값을 바꿔 볼 줄의 자리 (4일차, 50 젬)
    private const int ChangedIndex = 3;

    // ---------- 정상 ----------

    [Test]
    public void 골드_젬으로_된_확정_보상표_7줄이면_예외_없이_만들어진다()
    {
        // 준비: 확정 보상표 7줄을 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 출석을 만들어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Attendance(specs));
    }

    [Test]
    public void 확정_보상표로_1일차부터_7일차까지_차례로_물으면_표_순서대로_보상을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 1일차부터 7일차까지 보상을 차례로 읽는다.
        List<Currency> rewards = new List<Currency>();
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            rewards.Add(attendance.GetReward(day));
        }

        // 확인: 10 젬, 20 젬, 1000000 골드, 50 젬, 100 젬, 500 젬, 1000 젬 순서여야 한다.
        Currency[] expected =
        {
            new Currency(CurrencyType.Gem, 10),
            new Currency(CurrencyType.Gem, 20),
            new Currency(CurrencyType.Gold, 1000000),
            new Currency(CurrencyType.Gem, 50),
            new Currency(CurrencyType.Gem, 100),
            new Currency(CurrencyType.Gem, 500),
            new Currency(CurrencyType.Gem, 1000),
        };
        Assert.That(rewards, Is.EqualTo(expected));
    }

    // ---------- 경계 ----------

    [Test]
    public void 첫_칸인_1일차를_물으면_10_젬을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 1일차의 보상을 읽는다.
        Currency reward = attendance.GetReward(1);

        // 확인: 10 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 마지막_칸인_7일차를_물으면_1000_젬을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 7일차의 보상을 읽는다.
        Currency reward = attendance.GetReward(7);

        // 확인: 1000 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void 보상표에서_0일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 0일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetReward(0));
    }

    [Test]
    public void 보상표에서_8일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 8일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetReward(8));
    }

    [Test]
    public void 보상표가_6줄이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표에서 마지막 줄을 뺀다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.RemoveAt(specs.Count - 1);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 보상표가_8줄이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표에 한 줄을 더한다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.Add(CreateSpec(CurrencyType.Gem, 10));

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_0이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 0으로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Gem, 0);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 보상표가_6줄이면_예외_메시지에_실제_줄_수_6줄이_들어_있다()
    {
        // 준비: 확정 보상표에서 마지막 줄을 뺀다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.RemoveAt(specs.Count - 1);

        // 실행: 출석을 만들어 난 예외를 받는다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Attendance(specs));

        // 확인: 메시지에 실제 줄 수 6줄이 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("6줄"));
    }

    // ---------- 예외 ----------

    [Test]
    public void 보상표가_null이면_ArgumentNullException이_난다()
    {
        // 실행·확인: null로 출석을 만들면 null 인자 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Attendance(null));
    }

    [Test]
    public void 보상표가_0줄이면_ArgumentException이_난다()
    {
        // 준비: 빈 보상표를 만든다.
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>();

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄이_null이면_ArgumentException이_난다()
    {
        // 준비: 한 줄을 null로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = null;

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_음수_10이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 -10으로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Gem, -10);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_NaN이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 NaN으로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.NaN);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_양의_무한대이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 양의 무한대로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.PositiveInfinity);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_Ruby이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 Ruby로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Ruby, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_Count이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 Count로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Count, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_음의_무한대이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 음의 무한대로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.NegativeInfinity);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_정의되지_않은_값_99이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 정의되지 않은 값 99로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec((CurrencyType)99, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_정의되지_않은_값_음수_1이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 정의되지 않은 값 -1로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec((CurrencyType)(-1), 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    // ---------- 오늘의 출석 보상 받기: 정상 ----------

    [Test]
    public void 한_번도_받지_않은_출석이면_오늘_받을_수_있다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 오늘 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void 한_번도_받지_않은_출석이면_1일차는_Ready이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 1일차는 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Ready));
    }

    [Test]
    public void 한_번도_받지_않은_출석이면_2일차부터_7일차는_모두_Locked이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 2~7일차는 모두 아직 먼 칸이어야 한다.
        for (int day = 2; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Locked), $"{day}일차");
        }
    }

    [Test]
    public void 한_번도_받지_않은_출석에서_오늘_TryClaim하면_true를_돌려준다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 오늘 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 성공해야 한다.
        Assert.That(success, Is.True);
    }

    [Test]
    public void 한_번도_받지_않은_출석에서_오늘_TryClaim하면_reward는_10_젬이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 1일차 보상 10 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 한_번도_받지_않은_출석에서_오늘_TryClaim하면_ClaimedCount는_1이_된다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 한_번도_받지_않은_출석에서_오늘_TryClaim하면_LastClaimDate는_오늘이_된다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_TryClaim한_뒤에는_1일차가_Claimed이다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행·확인: 1일차는 받은 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Claimed));
    }

    // ---------- 오늘의 출석 보상 받기: 경계 ----------

    [Test]
    public void 한_번도_받지_않은_출석은_ClaimedCount가_0이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 받은 칸 수가 0이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 한_번도_받지_않은_출석은_LastClaimDate가_null이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 마지막으로 받은 날짜가 없어야 한다.
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 슬롯_상태에서_0일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 0일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(0, Today));
    }

    [Test]
    public void 슬롯_상태에서_8일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 8일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(8, Today));
    }

    [Test]
    public void 낮_12시에_받은_뒤_같은_날_밤_11시_59분으로_다시_TryClaim하면_false이다()
    {
        // 준비: 오늘 낮 12시에 받은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());
        attendance.TryClaim(TodayNoon, out Currency _);

        // 실행: 같은 날 밤 11시 59분으로 다시 받는다.
        bool success = attendance.TryClaim(TodayNight, out Currency _);

        // 확인: 시각이 아니라 날짜로 비교하므로 실패해야 한다.
        Assert.That(success, Is.False);
    }

    [Test]
    public void 낮_12시를_today로_TryClaim하면_LastClaimDate는_시각_없이_그날_자정이_된다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 오늘 낮 12시로 받는다.
        attendance.TryClaim(TodayNoon, out Currency _);

        // 확인: 시각 없이 그날 자정이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_TryClaim한_뒤에는_2일차부터_7일차가_모두_Locked이다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행·확인: 2~7일차는 모두 아직 먼 칸이어야 한다.
        for (int day = 2; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Locked), $"{day}일차");
        }
    }

    // ---------- 오늘의 출석 보상 받기: 예외 ----------

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_다시_TryClaim하면_false를_돌려준다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 같은 날 다시 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 실패해야 한다.
        Assert.That(success, Is.False);
    }

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_다시_TryClaim하면_reward는_금액_0이다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 보상 금액이 0이어야 한다.
        Assert.That(reward.IsZero, Is.True);
    }

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_다시_TryClaim해도_ClaimedCount는_1_그대로이다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_다시_TryClaim해도_LastClaimDate는_오늘_그대로이다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 오늘 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_물으면_받을_수_없다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행·확인: 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘_이미_받은_출석에서_같은_날_1일차부터_7일차를_모두_물어도_Ready인_칸이_없다()
    {
        // 준비: 오늘 한 번 받은 출석을 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행·확인: 1~7일차 어느 칸도 오늘 받을 칸이 아니어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.Not.EqualTo(SlotState.Ready), $"{day}일차");
        }
    }

    // ---------- 출석 기록 저장하기: 정상 ----------

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제로_만들면_ClaimedCount는_3이다()
    {
        // 준비·실행: 받은 칸 수 3, 마지막으로 받은 날짜 어제로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제로_만들면_LastClaimDate는_어제이다()
    {
        // 준비·실행: 받은 칸 수 3, 마지막으로 받은 날짜 어제로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 확인: 마지막으로 받은 날짜가 어제여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제인_출석에서_오늘_1일차부터_3일차를_물으면_모두_Claimed이다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 실행·확인: 1~3일차는 모두 받은 칸이어야 한다.
        for (int day = 1; day <= 3; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Claimed), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제인_출석에서_오늘_4일차를_물으면_Ready이다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 실행·확인: 4일차는 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetSlotState(4, Today), Is.EqualTo(SlotState.Ready));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제인_출석에서_오늘_5일차부터_7일차를_물으면_모두_Locked이다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 실행·확인: 5~7일차는 모두 아직 먼 칸이어야 한다.
        for (int day = 5; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Locked), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_어제인_출석에서_오늘_물으면_받을_수_있다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Yesterday);

        // 실행·확인: 오늘 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_오늘인_출석에서_오늘_물으면_받을_수_없다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 오늘인 출석을 만든다 (오늘 받고 다시 켠 상태).
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today);

        // 실행·확인: 오늘 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_오늘인_출석에서_오늘_1일차를_물으면_Claimed이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today);

        // 실행·확인: 1일차는 받은 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Claimed));
    }

    // ---------- 출석 기록 저장하기: 경계 ----------

    [Test]
    public void ClaimedCount_0_LastClaimDate_null로_만들면_ClaimedCount는_0이다()
    {
        // 준비·실행: 받은 칸 수 0, 마지막으로 받은 날짜 null로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 0, null);

        // 확인: 받은 칸 수가 0이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void ClaimedCount_0_LastClaimDate_null로_만들면_LastClaimDate는_null이다()
    {
        // 준비·실행: 받은 칸 수 0, 마지막으로 받은 날짜 null로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 0, null);

        // 확인: 마지막으로 받은 날짜가 없어야 한다.
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void ClaimedCount_0_LastClaimDate_null로_만든_출석에서_오늘_1일차를_물으면_Ready이다()
    {
        // 준비: 받은 칸 수 0, 마지막으로 받은 날짜 null인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 0, null);

        // 실행·확인: 1일차는 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Ready));
    }

    [Test]
    public void ClaimedCount_7_최댓값_LastClaimDate_오늘이면_예외_없이_만들어지고_ClaimedCount는_7이다()
    {
        // 준비: 확정 보상표를 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행: 받은 칸 수 7, 마지막으로 받은 날짜 오늘로 출석을 만든다.
        Attendance attendance = null;
        Assert.DoesNotThrow(() => attendance = new Attendance(specs, 7, Today));

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void ClaimedCount가_음수_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표를 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 받은 칸 수 -1로 만들면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(specs, -1, Yesterday));
    }

    [Test]
    public void ClaimedCount가_8이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표를 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 받은 칸 수 8로 만들면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(specs, 8, Yesterday));
    }

    [Test]
    public void LastClaimDate에_어제_낮_12시를_넘기면_LastClaimDate는_시각_없이_어제_자정이_된다()
    {
        // 준비: 어제 낮 12시를 만든다.
        DateTime yesterdayNoon = new DateTime(2025, 12, 31, 12, 0, 0);

        // 실행: 어제 낮 12시를 마지막으로 받은 날짜로 넘겨 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, yesterdayNoon);

        // 확인: 시각 없이 어제 자정이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Yesterday));
    }

    // ---------- 출석 기록 저장하기: 예외 ----------

    [Test]
    public void ClaimedCount가_99이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표를 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 받은 칸 수 99로 만들면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(specs, 99, Yesterday));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_null이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표를 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 받은 칸이 있는데 날짜가 없으면 정확히 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs, 3, null));
    }

    [Test]
    public void 저장된_상태로_만들_때_보상표가_null이면_ArgumentNullException이_난다()
    {
        // 실행·확인: 보상표 null로 만들면 null 인자 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Attendance(null, 3, Yesterday));
    }

    [Test]
    public void 저장된_상태로_만들_때_보상표가_6줄이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표에서 마지막 줄을 뺀다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.RemoveAt(specs.Count - 1);

        // 실행·확인: 저장된 상태로 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs, 3, Yesterday));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_오늘인_출석에서_오늘_TryClaim하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today);

        // 실행: 오늘 다시 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 실패해야 한다.
        Assert.That(success, Is.False);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_오늘인_출석에서_오늘_TryClaim해도_ClaimedCount는_1_그대로이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today);

        // 실행: 오늘 다시 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    // ---------- 다음 날 이어서 받기: 정상 ----------

    [Test]
    public void ClaimedCount_1_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Yesterday);

        // 실행: 오늘 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 성공해야 한다.
        Assert.That(success, Is.True);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_reward는_2일차_보상_20_젬이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 2일차 보상 20 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_ClaimedCount는_2가_된다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_LastClaimDate는_오늘이_된다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_3일_전인_출석에서_오늘_TryClaim하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 3일 전인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Today.AddDays(-3));

        // 실행: 오늘 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 성공해야 한다.
        Assert.That(success, Is.True);
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_3일_전인_출석에서_오늘_TryClaim하면_reward는_4일차_보상_50_젬이다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 3일 전인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Today.AddDays(-3));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 4일차 보상 50 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [Test]
    public void ClaimedCount_3_LastClaimDate_3일_전인_출석에서_오늘_TryClaim하면_ClaimedCount는_4가_된다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날짜 3일 전인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 3, Today.AddDays(-3));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 빠진 날은 넘어가고 받은 칸 수는 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void ClaimedCount_2_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_reward는_3일차_보상_1000000_골드이다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 2, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 3일차 보상 1000000 골드여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    // ---------- 다음 날 이어서 받기: 경계 ----------

    [Test]
    public void ClaimedCount_1_LastClaimDate에_어제_밤_11시_59분을_넘겨_만든_출석에서_오늘_자정으로_물으면_받을_수_있다()
    {
        // 준비: 어제 밤 11시 59분을 마지막으로 받은 날짜로 넘겨 출석을 만든다.
        DateTime yesterdayNight = new DateTime(2025, 12, 31, 23, 59, 0);
        Attendance attendance = new Attendance(CreateSpecs(), 1, yesterdayNight);

        // 실행·확인: 오늘 자정으로 물으면 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void ClaimedCount_5_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_reward는_6일차_보상_500_젬이다()
    {
        // 준비: 받은 칸 수 5, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 5, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 6일차 보상 500 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 500)));
    }

    [Test]
    public void ClaimedCount_5_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_ClaimedCount는_6이_된다()
    {
        // 준비: 받은 칸 수 5, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 5, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 6이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(6));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_물으면_받을_수_없다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(1));

        // 실행·확인: 오늘 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    // ---------- 다음 날 이어서 받기: 예외 ----------

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_TryClaim하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다 (기기 시계가 과거로 감).
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(1));

        // 실행: 오늘 받는다.
        bool success = attendance.TryClaim(Today, out Currency _);

        // 확인: 실패해야 한다.
        Assert.That(success, Is.False);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_TryClaim하면_reward는_금액_0이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(1));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 보상은 비어 있어야 한다.
        Assert.That(reward.IsZero, Is.True);
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_TryClaim해도_ClaimedCount는_1_그대로이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(1));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_TryClaim해도_LastClaimDate는_내일_그대로이다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다.
        DateTime tomorrow = Today.AddDays(1);
        Attendance attendance = new Attendance(CreateSpecs(), 1, tomorrow);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 내일 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(tomorrow));
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_내일인_출석에서_오늘_1일차부터_7일차를_모두_물어도_Ready인_칸이_없다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(1));

        // 실행·확인: 1~7일차 어디도 오늘 받을 칸이 아니어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.Not.EqualTo(SlotState.Ready), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_1_LastClaimDate가_일주일_뒤인_출석에서_오늘_물으면_받을_수_없다()
    {
        // 준비: 받은 칸 수 1, 마지막으로 받은 날짜 일주일 뒤인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 1, Today.AddDays(7));

        // 실행·확인: 오늘 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    // ---------- 7일을 채우면 1일차부터 다시 받기 ----------

    [Test]
    public void ClaimedCount_6_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 6, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 6, Yesterday);

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(Today, out Currency _);

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void ClaimedCount_6_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_reward는_7일차_보상_1000_젬이다()
    {
        // 준비: 받은 칸 수 6, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 6, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 7일차 보상 1000 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void ClaimedCount_6_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_ClaimedCount는_7이_된다()
    {
        // 준비: 받은 칸 수 6, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 6, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void ClaimedCount_6_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_1일차부터_7일차를_물으면_모두_Claimed이다()
    {
        // 준비: 받은 칸 수 6, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 6, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행·확인: 1~7일차가 모두 받은 칸이어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Claimed), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_물으면_받을_수_있다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행·확인: 오늘 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_1일차를_물으면_Ready이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행·확인: 1일차가 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Ready));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_2일차부터_7일차를_물으면_모두_Locked이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행·확인: 2~7일차가 모두 아직 먼 칸이어야 한다.
        for (int day = 2; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Locked), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_예외_없이_true를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행·확인: 오늘 받아도 예외가 나지 않고 true여야 한다.
        bool result = false;
        Assert.DoesNotThrow(() => result = attendance.TryClaim(Today, out Currency _));
        Assert.That(result, Is.True);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_reward는_1일차_보상_10_젬이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 1일차 보상 10 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하면_LastClaimDate는_오늘이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_1일차를_물으면_Claimed이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행·확인: 1일차가 받은 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Claimed));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_2일차부터_7일차를_물으면_모두_Locked이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행·확인: 2~7일차가 모두 아직 먼 칸이어야 한다.
        for (int day = 2; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Locked), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하고_다음_날_TryClaim하면_reward는_2일차_보상_20_젬이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행: 다음 날 받는다.
        attendance.TryClaim(Today.AddDays(1), out Currency reward);

        // 확인: 2일차 보상 20 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim하고_다음_날_TryClaim하면_ClaimedCount는_2가_된다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행: 다음 날 받는다.
        attendance.TryClaim(Today.AddDays(1), out Currency _);

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    // ---------- 7일을 채우면 1일차부터 다시 받기: 경계 ----------

    [Test]
    public void ClaimedCount_7_LastClaimDate_오늘인_출석에서_오늘_물으면_받을_수_없다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 오늘인 출석(7일차를 받은 날)을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today);

        // 실행·확인: 오늘 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_오늘인_출석에서_오늘_1일차부터_7일차를_물으면_모두_Claimed이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today);

        // 실행·확인: 1~7일차가 모두 받은 칸이어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Claimed), $"{day}일차");
        }
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate에_어제_밤_11시_59분을_넘겨_만든_출석에서_오늘_자정으로_1일차를_물으면_Ready이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜에 어제 밤 11시 59분을 넘겨 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday.AddHours(23).AddMinutes(59));

        // 실행·확인: 오늘 자정 기준으로 1일차가 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(SlotState.Ready));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_3일_전인_출석에서_오늘_TryClaim하면_reward는_1일차_보상_10_젬이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 3일 전인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(-3));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 1일차 보상 10 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_3일_전인_출석에서_오늘_TryClaim하면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 3일 전인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(-3));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_물으면_받을_수_없다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(1));

        // 실행·확인: 오늘 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_TryClaim하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(1));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(Today, out Currency _);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_TryClaim하면_reward는_금액_0이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(1));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 보상은 금액 0이어야 한다.
        Assert.That(reward.IsZero, Is.True);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_TryClaim해도_ClaimedCount는_7_그대로이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(1));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_TryClaim해도_LastClaimDate는_내일_그대로이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        DateTime tomorrow = Today.AddDays(1);
        Attendance attendance = new Attendance(CreateSpecs(), 7, tomorrow);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 마지막으로 받은 날짜가 내일 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(tomorrow));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate가_내일인_출석에서_오늘_1일차부터_7일차를_물으면_모두_Claimed이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 내일인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today.AddDays(1));

        // 실행·확인: 1~7일차가 모두 받은 칸이어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(SlotState.Claimed), $"{day}일차");
        }
    }

    // ---------- 7일을 채우면 1일차부터 다시 받기: 예외 ----------

    [Test]
    public void ClaimedCount_7_LastClaimDate_오늘인_출석에서_오늘_TryClaim하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today);

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(Today, out Currency _);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_오늘인_출석에서_오늘_TryClaim해도_ClaimedCount는_7_그대로이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 오늘인 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Today);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_다시_TryClaim하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행: 같은 날 다시 받는다.
        bool result = attendance.TryClaim(Today, out Currency _);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_다시_TryClaim하면_reward는_금액_0이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out Currency reward);

        // 확인: 보상은 금액 0이어야 한다.
        Assert.That(reward.IsZero, Is.True);
    }

    [Test]
    public void ClaimedCount_7_LastClaimDate_어제인_출석에서_오늘_TryClaim한_뒤_같은_날_다시_TryClaim해도_ClaimedCount는_1_그대로이다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날짜 어제인 출석에서 오늘 받는다.
        Attendance attendance = new Attendance(CreateSpecs(), 7, Yesterday);
        attendance.TryClaim(Today, out Currency _);

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out Currency _);

        // 확인: 받은 칸 수가 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    // ---------- 서버 DTO 보상표 ----------

    // 서버가 실제로 주는 형식의 보상표 JSON
    private const string ServerTableJson =
        "{\"rewards\":[" +
        "{\"day\":1,\"type\":\"Gem\",\"amount\":999}," +
        "{\"day\":2,\"type\":\"Gem\",\"amount\":999}," +
        "{\"day\":3,\"type\":\"Gold\",\"amount\":3000}," +
        "{\"day\":4,\"type\":\"Gem\",\"amount\":4000}," +
        "{\"day\":5,\"type\":\"Gem\",\"amount\":5000}," +
        "{\"day\":6,\"type\":\"Gem\",\"amount\":5000}," +
        "{\"day\":7,\"type\":\"Gem\",\"amount\":70000}]}";

    [Test]
    public void 서버_JSON을_DTO로_읽어_출석을_만들면_JSON_순서대로_보상을_돌려준다()
    {
        // 준비: 서버 JSON을 DTO 테이블로 읽는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerTableJson);

        // 실행: DTO 목록으로 출석을 만든다.
        Attendance attendance = new Attendance(table.rewards);

        // 확인: 1일차 999 젬, 3일차 3000 골드, 7일차 70000 젬이어야 한다.
        Assert.That(attendance.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gem, 999)));
        Assert.That(attendance.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gold, 3000)));
        Assert.That(attendance.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 70000)));
    }

    [Test]
    public void 같은_값의_Spec_목록과_DTO_목록으로_만든_출석은_보상이_같다()
    {
        // 준비: 같은 값을 Spec 목록(SO 쪽)과 DTO 목록(서버 쪽)으로 만든다.
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>
        {
            CreateSpec(CurrencyType.Gem, 999),
            CreateSpec(CurrencyType.Gem, 999),
            CreateSpec(CurrencyType.Gold, 3000),
            CreateSpec(CurrencyType.Gem, 4000),
            CreateSpec(CurrencyType.Gem, 5000),
            CreateSpec(CurrencyType.Gem, 5000),
            CreateSpec(CurrencyType.Gem, 70000),
        };
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerTableJson);

        // 실행: 두 목록으로 각각 출석을 만든다.
        Attendance fromSpecs = new Attendance(specs);
        Attendance fromDto = new Attendance(table.rewards);

        // 확인: 모든 일차의 보상이 같아야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(fromDto.GetReward(day), Is.EqualTo(fromSpecs.GetReward(day)), $"{day}일차");
        }
    }

    [Test]
    public void DTO의_재화_종류_이름을_알_수_없으면_예외로_알린다()
    {
        // 준비: 4일차 type을 정의되지 않은 이름으로 바꾼다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerTableJson);
        table.rewards[ChangedIndex].type = "Banana";

        // 실행·확인: 출석을 만들면 ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(table.rewards));
    }

    // ---------- 도우미 ----------

    // 테스트가 정한 "오늘" 날짜 (자정)
    private static readonly DateTime Today = new DateTime(2026, 1, 1);

    // 오늘의 전날 (자정)
    private static readonly DateTime Yesterday = new DateTime(2025, 12, 31);

    // 오늘 낮 12시
    private static readonly DateTime TodayNoon = new DateTime(2026, 1, 1, 12, 0, 0);

    // 오늘 밤 11시 59분
    private static readonly DateTime TodayNight = new DateTime(2026, 1, 1, 23, 59, 0);

    private static Attendance CreateClaimedAttendance()
    {
        // 오늘 TryClaim을 한 번 한 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());
        attendance.TryClaim(Today, out Currency _);
        return attendance;
    }

    private static List<AttendanceRewardSpec> CreateSpecs()
    {
        // 확정 보상표: 10 젬, 20 젬, 1000000 골드, 50 젬, 100 젬, 500 젬, 1000 젬
        return new List<AttendanceRewardSpec>
        {
            CreateSpec(CurrencyType.Gem, 10),
            CreateSpec(CurrencyType.Gem, 20),
            CreateSpec(CurrencyType.Gold, 1000000),
            CreateSpec(CurrencyType.Gem, 50),
            CreateSpec(CurrencyType.Gem, 100),
            CreateSpec(CurrencyType.Gem, 500),
            CreateSpec(CurrencyType.Gem, 1000),
        };
    }

    private static AttendanceRewardSpec CreateSpec(CurrencyType type, double amount)
    {
        // AttendanceRewardSpec은 읽기 전용이라, JsonUtility로 직렬화 필드에 값을 채워 만든다.
        string amountText = amount.ToString("R", CultureInfo.InvariantCulture);
        string json = $"{{\"_currencyType\":{(int)type},\"_amount\":{amountText}}}";
        return JsonUtility.FromJson<AttendanceRewardSpec>(json);
    }

    private static void SetAmount(AttendanceRewardSpec spec, double amount)
    {
        // JSON으로 쓸 수 없는 금액(NaN, 무한대)은 직렬화 필드에 직접 넣는다.
        FieldInfo field = typeof(AttendanceRewardSpec).GetField("_amount", BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(spec, amount);
    }
}
