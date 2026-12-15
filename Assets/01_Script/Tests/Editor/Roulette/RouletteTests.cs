using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// 룰렛 엔티티가 정해 둔 규칙(보상표 검사, 남은 횟수, 가중치 뽑기)을 지키는지 확인하는 테스트.
public class RouletteTests
{
    // 확정 하루 횟수
    private const int DailySpinCount = 3;

    // 오늘
    private static readonly DateTime Today = new DateTime(2026, 1, 1);

    // 오늘 밤 11시 59분
    private static readonly DateTime TodayNight = new DateTime(2026, 1, 1, 23, 59, 0);

    // 어제
    private static readonly DateTime Yesterday = new DateTime(2025, 12, 31);

    // 내일 (기기 시계가 과거로 갔을 때의 마지막 날짜)
    private static readonly DateTime Tomorrow = new DateTime(2026, 1, 2);

    // ---------- 태스크 1: 보상표 검사 ----------

    [Test]
    public void 확정_보상표로_만들면_칸_0부터_5까지_표_순서대로_보상을_돌려주고_하루_횟수는_3이다()
    {
        // 준비: 확정 보상표로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행: 칸 0부터 5까지 보상을 차례로 읽는다.
        List<Currency> rewards = new List<Currency>();
        for (int i = 0; i < Roulette.SlotCount; i++)
        {
            rewards.Add(roulette.GetReward(i));
        }

        // 확인: 젬 1, 2, 3, 5, 10, 30 순서이고 하루 횟수는 3이어야 한다.
        Currency[] expected =
        {
            new Currency(CurrencyType.Gem, 1),
            new Currency(CurrencyType.Gem, 2),
            new Currency(CurrencyType.Gem, 3),
            new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gem, 10),
            new Currency(CurrencyType.Gem, 30),
        };
        Assert.That(rewards, Is.EqualTo(expected));
        Assert.That(roulette.DailySpinCount, Is.EqualTo(DailySpinCount));
    }

    [Test]
    public void 골드_칸이_있는_보상표도_만들어지고_그_칸의_보상은_골드다()
    {
        // 준비: 칸 2를 골드 500으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[2] = CreateSpec(CurrencyType.Gold, 500, 18);

        // 실행: 룰렛을 만든다.
        Roulette roulette = new Roulette(specs, DailySpinCount);

        // 확인: 칸 2의 보상이 골드 500이어야 한다.
        Assert.That(roulette.GetReward(2), Is.EqualTo(new Currency(CurrencyType.Gold, 500)));
    }

    [TestCase(5)]
    [TestCase(7)]
    [TestCase(0)]
    public void 칸이_6개가_아닌_보상표로_만들면_예외가_난다(int count)
    {
        // 준비: 칸 수를 바꾼 보상표를 만든다.
        List<RouletteSlotSpec> specs = new List<RouletteSlotSpec>();
        for (int i = 0; i < count; i++)
        {
            specs.Add(CreateSpec(CurrencyType.Gem, 1, 10));
        }

        // 실행·확인: 예외가 나고 메시지에 실제 칸 수가 들어 있어야 한다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Roulette(specs, DailySpinCount));
        StringAssert.Contains($"{count}칸", exception.Message);
    }

    [Test]
    public void 보상표가_null이면_예외가_난다()
    {
        // 실행·확인: null 보상표로 만들면 ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Roulette(null, DailySpinCount));
    }

    [Test]
    public void 비어_있는_칸이_있으면_예외가_난다()
    {
        // 준비: 칸 3을 비운다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[3] = null;

        // 실행·확인: 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Roulette(specs, DailySpinCount));
    }

    [TestCase(CurrencyType.Ruby)]
    [TestCase(CurrencyType.Count)]
    [TestCase((CurrencyType)99)]
    public void 골드_젬이_아닌_재화가_있으면_예외가_난다(CurrencyType type)
    {
        // 준비: 칸 1의 재화를 골드·젬이 아닌 것으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[1] = CreateSpec(type, 2, 25);

        // 실행·확인: 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Roulette(specs, DailySpinCount));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void 하루_횟수가_1보다_작으면_예외가_난다(int dailySpinCount)
    {
        // 실행·확인: 하루 횟수가 0 이하이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(CreateSpecs(), dailySpinCount));
    }

    [Test]
    public void 개수나_가중치가_0인_칸이_있어도_예외_없이_만들어진다()
    {
        // 준비: 칸 1의 가중치를 0, 칸 2의 개수를 0으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[1] = CreateSpec(CurrencyType.Gem, 2, 0);
        specs[2] = CreateSpec(CurrencyType.Gem, 0, 18);

        // 실행·확인: 스펙이 허용한 값이므로 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Roulette(specs, DailySpinCount));
    }

    [Test]
    public void 개수가_음수인_칸은_0개로_보인다()
    {
        // 준비: 칸 0의 개수를 -5로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[0] = CreateSpec(CurrencyType.Gem, -5, 35);

        // 실행: 룰렛을 만든다.
        Roulette roulette = new Roulette(specs, DailySpinCount);

        // 확인: 칸 0의 보상은 젬 0개여야 한다.
        Assert.That(roulette.GetReward(0), Is.EqualTo(new Currency(CurrencyType.Gem, 0)));
    }

    [TestCase(-1)]
    [TestCase(6)]
    public void 칸_범위_밖의_보상을_물으면_예외가_난다(int slotIndex)
    {
        // 준비: 확정 보상표로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행·확인: 범위 밖 칸을 물으면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => roulette.GetReward(slotIndex));
    }

    // ---------- 태스크 2: 남은 횟수 ----------

    [Test]
    public void 오늘_한_번도_돌리지_않았으면_남은_횟수는_3이고_돌릴_수_있다()
    {
        // 준비: 확정 보상표로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행·확인: 남은 횟수는 3이고 돌릴 수 있어야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 한_번_돌리면_성공하고_남은_횟수는_2_마지막_날짜는_오늘이_된다()
    {
        // 준비: 확정 보상표로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행: 오늘 밤에 한 번 돌린다.
        bool result = roulette.TrySpin(TodayNight, 0.5, out int _, out Currency _);

        // 확인: 성공하고 남은 횟수 2, 쓴 횟수 1, 마지막 날짜는 시각을 버린 오늘이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_3번_돌렸으면_다시_돌릴_때_실패하고_상태가_바뀌지_않는다()
    {
        // 준비: 오늘 3번 돌린다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);
        for (int i = 0; i < DailySpinCount; i++)
        {
            roulette.TrySpin(Today, 0.5, out int _, out Currency _);
        }

        // 실행: 네 번째로 돌린다.
        bool result = roulette.TrySpin(Today, 0.5, out int slotIndex, out Currency reward);

        // 확인: 실패하고 결과는 비어 있으며, 남은 횟수 0과 쓴 횟수 3이 그대로여야 한다.
        Assert.That(result, Is.False);
        Assert.That(slotIndex, Is.EqualTo(-1));
        Assert.That(reward, Is.EqualTo(default(Currency)));
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
    }

    [TestCase(-0.01)]
    [TestCase(1.0)]
    [TestCase(double.NaN)]
    public void roll이_0_이상_1_미만이_아니면_예외가_난다(double roll)
    {
        // 준비: 확정 보상표로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행·확인: 범위 밖 roll이면 예외가 나고 횟수는 줄지 않아야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => roulette.TrySpin(Today, roll, out int _, out Currency _));
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    // ---------- 태스크 2: 가중치 뽑기 ----------

    [TestCase(0.0, 0)]
    [TestCase(0.3499, 0)]
    [TestCase(0.35, 1)]
    [TestCase(0.5999, 1)]
    [TestCase(0.6, 2)]
    [TestCase(0.78, 3)]
    [TestCase(0.9, 4)]
    [TestCase(0.9699, 4)]
    [TestCase(0.97, 5)]
    [TestCase(0.9999, 5)]
    public void 확정_가중치에서_roll_경계값으로_돌리면_정해진_칸이_뽑힌다(double roll, int expectedSlot)
    {
        // 준비: 확정 보상표(가중치 35, 25, 18, 12, 7, 3)로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);

        // 실행: roll로 돌린다.
        roulette.TrySpin(Today, roll, out int slotIndex, out Currency reward);

        // 확인: 정해진 칸이 뽑히고 그 칸의 보상을 돌려줘야 한다.
        Assert.That(slotIndex, Is.EqualTo(expectedSlot));
        Assert.That(reward, Is.EqualTo(roulette.GetReward(expectedSlot)));
    }

    [TestCase(0.0, 0)]
    [TestCase(0.3499, 0)]
    [TestCase(0.35, 1)]
    [TestCase(0.97, 5)]
    [TestCase(0.9999, 5)]
    public void 가중치를_모두_두_배로_해도_같은_칸이_뽑힌다(double roll, int expectedSlot)
    {
        // 준비: 가중치를 모두 두 배(합 200)로 한 보상표로 룰렛을 만든다.
        List<RouletteSlotSpec> specs = new List<RouletteSlotSpec>
        {
            CreateSpec(CurrencyType.Gem, 1, 70),
            CreateSpec(CurrencyType.Gem, 2, 50),
            CreateSpec(CurrencyType.Gem, 3, 36),
            CreateSpec(CurrencyType.Gem, 5, 24),
            CreateSpec(CurrencyType.Gem, 10, 14),
            CreateSpec(CurrencyType.Gem, 30, 6),
        };
        Roulette roulette = new Roulette(specs, DailySpinCount);

        // 실행: roll로 돌린다.
        roulette.TrySpin(Today, roll, out int slotIndex, out Currency _);

        // 확인: 합 100일 때와 같은 칸이 뽑혀야 한다.
        Assert.That(slotIndex, Is.EqualTo(expectedSlot));
    }

    [Test]
    public void 확정_가중치에서_roll을_고르게_바꾸면_칸마다_가중치만큼_뽑힌다()
    {
        // 준비: 칸마다 뽑힌 횟수를 센다.
        int[] counts = new int[Roulette.SlotCount];

        // 실행: roll을 0부터 0.99까지 0.01씩 바꿔 100번 돌린다 (매번 새 룰렛).
        for (int i = 0; i < 100; i++)
        {
            Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount);
            roulette.TrySpin(Today, i / 100.0, out int slotIndex, out Currency _);
            counts[slotIndex]++;
        }

        // 확인: 35, 25, 18, 12, 7, 3번씩 뽑혀야 한다.
        Assert.That(counts, Is.EqualTo(new[] { 35, 25, 18, 12, 7, 3 }));
    }

    [Test]
    public void 가중치가_0인_칸은_한_번도_뽑히지_않는다()
    {
        // 준비: 칸 1의 가중치를 0으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[1] = CreateSpec(CurrencyType.Gem, 2, 0);

        // 실행·확인: roll을 0부터 0.99까지 바꿔도 칸 1은 뽑히지 않아야 한다.
        Assert.That(CollectPickedSlots(specs), Has.No.Member(1));
    }

    [Test]
    public void 개수가_0인_칸은_한_번도_뽑히지_않는다()
    {
        // 준비: 칸 2의 개수를 0으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[2] = CreateSpec(CurrencyType.Gem, 0, 18);

        // 실행·확인: roll을 0부터 0.99까지 바꿔도 칸 2는 뽑히지 않아야 한다.
        Assert.That(CollectPickedSlots(specs), Has.No.Member(2));
    }

    [Test]
    public void 가중치가_음수인_칸은_한_번도_뽑히지_않는다()
    {
        // 준비: 칸 5의 가중치를 -3으로 바꾼다.
        List<RouletteSlotSpec> specs = CreateSpecs();
        specs[5] = CreateSpec(CurrencyType.Gem, 30, -3);

        // 실행·확인: roll을 0부터 0.99까지 바꿔도 칸 5는 뽑히지 않아야 한다.
        Assert.That(CollectPickedSlots(specs), Has.No.Member(5));
    }

    [Test]
    public void 모든_칸의_가중치가_0이면_돌릴_수_없고_횟수도_줄지_않는다()
    {
        // 준비: 모든 칸의 가중치를 0으로 한 보상표로 룰렛을 만든다.
        List<RouletteSlotSpec> specs = new List<RouletteSlotSpec>();
        for (int i = 0; i < Roulette.SlotCount; i++)
        {
            specs.Add(CreateSpec(CurrencyType.Gem, 1, 0));
        }

        Roulette roulette = new Roulette(specs, DailySpinCount);

        // 실행: 돌려 본다.
        bool result = roulette.TrySpin(Today, 0.5, out int _, out Currency _);

        // 확인: 당첨 칸이 없어 돌릴 수 없고, 실패하며 남은 횟수는 3 그대로여야 한다.
        Assert.That(roulette.HasWinnableSlot, Is.False);
        Assert.That(roulette.CanSpin(Today), Is.False);
        Assert.That(result, Is.False);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    // ---------- 태스크 3: 저장된 상태와 자정 초기화 ----------

    [Test]
    public void 어제_3번_돌린_상태로_만든_룰렛은_오늘_남은_횟수가_3이다()
    {
        // 준비: 어제 3번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 3, Yesterday);

        // 실행·확인: 자정이 지났으므로 남은 횟수는 3이고 돌릴 수 있어야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 어제_밤_11시59분에_다_쓴_룰렛도_오늘_0시에는_다시_가득_찬다()
    {
        // 준비: 어제 밤 11시 59분에 3번 다 쓴 상태로 룰렛을 만든다 (시각은 버려진다).
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 3, new DateTime(2025, 12, 31, 23, 59, 0));

        // 실행·확인: 오늘 0시에는 남은 횟수가 3이어야 한다.
        Assert.That(roulette.GetRemaining(new DateTime(2026, 1, 1, 0, 0, 0)), Is.EqualTo(3));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 닷새_전에_1번_돌린_룰렛도_오늘_남은_횟수는_3이다()
    {
        // 준비: 5일 전에 1번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 1, Today.AddDays(-5));

        // 실행·확인: 안 쓴 횟수는 쌓이지 않으므로 3이어야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 어제_3번_돌린_룰렛을_오늘_돌리면_남은_횟수는_2_마지막_날짜는_오늘이_된다()
    {
        // 준비: 어제 3번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 3, Yesterday);

        // 실행: 오늘 돌린다.
        bool result = roulette.TrySpin(Today, 0.5, out int _, out Currency _);

        // 확인: 성공하고 쓴 횟수는 1부터 다시 세며, 마지막 날짜는 오늘이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_2번_돌린_상태로_만든_룰렛은_남은_횟수가_1이다()
    {
        // 준비: 오늘 2번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 2, Today);

        // 실행·확인: 남은 횟수는 1이어야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(1));
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_돌린_룰렛은_오늘_남은_횟수가_0이고_돌릴_수_없다()
    {
        // 준비: 기기 시계가 과거로 가서 마지막 날짜가 내일인 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 3, Tomorrow);

        // 실행·확인: 초기화하지 않으므로 남은 횟수는 0이고 돌릴 수 없어야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
        Assert.That(roulette.TrySpin(Today, 0.5, out int _, out Currency _), Is.False);
    }

    [Test]
    public void 마지막_날짜가_내일이고_1번_돌린_룰렛을_오늘_돌리면_남은_횟수는_1이고_날짜는_내일_그대로다()
    {
        // 준비: 마지막 날짜가 내일이고 1번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 1, Tomorrow);

        // 실행: 오늘 돌린다.
        bool result = roulette.TrySpin(Today, 0.5, out int _, out Currency _);

        // 확인: 성공하고 남은 횟수는 1이며, 날짜는 과거로 덮어쓰지 않아야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(1));
        Assert.That(roulette.UsedCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Tomorrow));
    }

    [Test]
    public void 하루_횟수_5짜리_보상표와_오늘_3번_돌린_상태면_남은_횟수는_2이다()
    {
        // 준비: 하루 횟수 5와 오늘 3번 돌린 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), 5, 3, Today);

        // 실행·확인: 쓴 횟수 기준으로 남은 횟수는 2여야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
    }

    [Test]
    public void 하루_횟수보다_많이_쓴_상태로_만들면_남은_횟수는_0이다()
    {
        // 준비: 하루 횟수를 5에서 3으로 줄인 뒤 오늘 4번 쓴 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 4, Today);

        // 실행·확인: 남은 횟수는 0 밑으로 내려가지 않아야 한다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
    }

    [Test]
    public void 쓴_횟수_0_마지막_날짜_null로_만들면_한_번도_돌리지_않은_상태다()
    {
        // 준비: 기록 없는 상태로 룰렛을 만든다.
        Roulette roulette = new Roulette(CreateSpecs(), DailySpinCount, 0, null);

        // 실행·확인: 쓴 횟수 0, 날짜 null, 남은 횟수 3이어야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.Null);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 쓴_횟수가_음수이면_예외가_난다()
    {
        // 실행·확인: 음수 쓴 횟수로 만들면 예외가 나야 한다 (보정은 매니저가 먼저 한다).
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(CreateSpecs(), DailySpinCount, -1, Today));
    }

    [Test]
    public void 쓴_횟수가_있는데_날짜가_없으면_예외가_난다()
    {
        // 실행·확인: 돌린 기록은 있는데 날짜가 없으면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Roulette(CreateSpecs(), DailySpinCount, 2, null));
    }

    // ---------- 도우미 ----------

    private static HashSet<int> CollectPickedSlots(List<RouletteSlotSpec> specs)
    {
        // roll을 0부터 0.99까지 0.01씩 바꿔 돌려 뽑힌 칸을 모은다 (매번 새 룰렛).
        HashSet<int> picked = new HashSet<int>();
        for (int i = 0; i < 100; i++)
        {
            Roulette roulette = new Roulette(specs, DailySpinCount);
            roulette.TrySpin(Today, i / 100.0, out int slotIndex, out Currency _);
            picked.Add(slotIndex);
        }

        return picked;
    }

    private static List<RouletteSlotSpec> CreateSpecs()
    {
        // 확정 보상표: 젬 1, 2, 3, 5, 10, 30 / 가중치 35, 25, 18, 12, 7, 3
        return new List<RouletteSlotSpec>
        {
            CreateSpec(CurrencyType.Gem, 1, 35),
            CreateSpec(CurrencyType.Gem, 2, 25),
            CreateSpec(CurrencyType.Gem, 3, 18),
            CreateSpec(CurrencyType.Gem, 5, 12),
            CreateSpec(CurrencyType.Gem, 10, 7),
            CreateSpec(CurrencyType.Gem, 30, 3),
        };
    }

    private static RouletteSlotSpec CreateSpec(CurrencyType type, double amount, int weight)
    {
        // RouletteSlotSpec은 읽기 전용이라, JsonUtility로 직렬화 필드에 값을 채워 만든다.
        string amountText = amount.ToString("R", CultureInfo.InvariantCulture);
        string json = $"{{\"_currencyType\":{(int)type},\"_amount\":{amountText},\"_weight\":{weight}}}";
        return JsonUtility.FromJson<RouletteSlotSpec>(json);
    }
}
