using System;
using NUnit.Framework;

// Fever 엔티티의 충전 규칙과 기획 값 검사를 확인하는 테스트.
public class FeverTests
{
    private const int RequiredClicks = 30;
    private const double DurationSeconds = 10;
    private const double DamageMultiplier = 2;

    private static Fever CreateFever()
    {
        // 기본 기획 값으로 새 피버를 만든다.
        return new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));
    }

    private static Fever CreateChargedFever(int count)
    {
        // 기본 기획 값의 피버를 정한 횟수만큼 충전한다.
        return Charge(CreateFever(), count);
    }

    private static Fever CreateChargedFever(FeverSpec spec, int count)
    {
        // 받은 기획 값의 피버를 정한 횟수만큼 충전한다.
        return Charge(new Fever(spec), count);
    }

    private static Fever Charge(Fever fever, int count)
    {
        // 정한 횟수만큼 충전한다.
        for (int i = 0; i < count; i++)
        {
            fever.TryCharge();
        }

        return fever;
    }

    private static Fever CreateTickedFever(int count, double seconds)
    {
        // 정한 횟수만큼 충전한 뒤 시간을 흘린다.
        Fever fever = CreateChargedFever(count);
        fever.Tick(seconds);
        return fever;
    }

    [Test]
    public void ChargedCount_새_피버면_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
    }

    [Test]
    public void GaugeRatio_새_피버면_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 새_피버면_0퍼센트다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 새_피버에서_한_번_충전하면_true를_돌려준다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 한 번 충전한다.
        bool result = fever.TryCharge();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 한_번_충전하면_1이다()
    {
        // 준비와 실행: 새 피버를 1번 충전한다.
        Fever fever = CreateChargedFever(1);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
    }

    [Test]
    public void 한_번_충전하면_30분의_1이다()
    {
        // 준비와 실행: 새 피버를 1번 충전한다.
        Fever fever = CreateChargedFever(1);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / RequiredClicks));
    }

    [Test]
    public void 한_번_충전하면_3퍼센트다()
    {
        // 준비와 실행: 새 피버를 1번 충전한다.
        Fever fever = CreateChargedFever(1);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 두_번_충전하면_6퍼센트다()
    {
        // 준비와 실행: 새 피버를 2번 충전한다.
        Fever fever = CreateChargedFever(2);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("6%"));
    }

    [Test]
    public void 세_번_충전하면_10퍼센트다()
    {
        // 준비와 실행: 새 피버를 3번 충전한다.
        Fever fever = CreateChargedFever(3);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("10%"));
    }

    [Test]
    public void PercentText_29번_충전하면_96퍼센트다()
    {
        // 준비와 실행: 새 피버를 29번 충전한다.
        Fever fever = CreateChargedFever(29);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("96%"));
    }

    [Test]
    public void 필요_클릭이_1이면_예외_없이_만들어진다()
    {
        // 실행과 확인: 예외 없이 만들어져야 한다.
        Assert.DoesNotThrow(() => new Fever(new FeverSpec(1, DurationSeconds, DamageMultiplier)));
    }

    [Test]
    public void 시간이_0점1이면_예외_없이_만들어진다()
    {
        // 실행과 확인: 예외 없이 만들어져야 한다.
        Assert.DoesNotThrow(() => new Fever(new FeverSpec(RequiredClicks, 0.1, DamageMultiplier)));
    }

    [Test]
    public void 배수가_1점1이면_예외_없이_만들어진다()
    {
        // 실행과 확인: 예외 없이 만들어져야 한다.
        Assert.DoesNotThrow(() => new Fever(new FeverSpec(RequiredClicks, DurationSeconds, 1.1)));
    }

    [Test]
    public void 기획_값이_null이면_ArgumentNullException을_던진다()
    {
        // 실행과 확인: 기획 값 없이 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [Test]
    public void 필요_클릭이_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(0, DurationSeconds, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 필요_클릭이_마이너스1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(-1, DurationSeconds, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 시간이_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, 0, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 시간이_마이너스1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, -1, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 시간이_NaN이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, double.NaN, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 시간이_양의_무한대면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, double.PositiveInfinity, DamageMultiplier);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 배수가_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, DurationSeconds, 1);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 배수가_0점5면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, DurationSeconds, 0.5);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 배수가_NaN이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, DurationSeconds, double.NaN);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 배수가_양의_무한대면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 잘못된 값이 든 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, DurationSeconds, double.PositiveInfinity);

        // 실행과 확인: 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void TryCharge_29번_충전한_뒤_한_번_더_충전하면_true를_돌려준다()
    {
        // 준비: 29번 충전한다.
        Fever fever = CreateChargedFever(29);

        // 실행: 한 번 더 충전한다.
        bool result = fever.TryCharge();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsActive_30번_충전하면_true다()
    {
        // 준비와 실행: 새 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(30);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void DamageMultiplier_30번_충전하면_2다()
    {
        // 준비와 실행: 새 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(30);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2));
    }

    [Test]
    public void PercentText_30번_충전하면_MAX다()
    {
        // 준비와 실행: 새 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(30);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void GaugeRatio_30번_충전하면_1이다()
    {
        // 준비와 실행: 새 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(30);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
    }

    [Test]
    public void RemainingSeconds_30번_충전하면_10이다()
    {
        // 준비와 실행: 새 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(30);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10));
    }

    [Test]
    public void IsActive_29번_충전하면_false다()
    {
        // 준비와 실행: 새 피버를 29번 충전한다.
        Fever fever = CreateChargedFever(29);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void DamageMultiplier_29번_충전하면_1이다()
    {
        // 준비와 실행: 새 피버를 29번 충전한다.
        Fever fever = CreateChargedFever(29);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void RemainingSeconds_29번_충전하면_0이다()
    {
        // 준비와 실행: 새 피버를 29번 충전한다.
        Fever fever = CreateChargedFever(29);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0));
    }

    [Test]
    public void 배수가_3인_기획_값으로_30번_충전하면_3이다()
    {
        // 준비와 실행: 바꾼 기획 값의 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(new FeverSpec(RequiredClicks, DurationSeconds, 3), RequiredClicks);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(3));
    }

    [Test]
    public void 시간이_5인_기획_값으로_30번_충전하면_5다()
    {
        // 준비와 실행: 바꾼 기획 값의 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(new FeverSpec(RequiredClicks, 5, DamageMultiplier), RequiredClicks);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(5));
    }

    [Test]
    public void 피버_중에_충전하면_false를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 피버 중에 한 번 더 충전한다.
        bool result = fever.TryCharge();

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_충전해도_충전_전_값_그대로다()
    {
        // 준비: 30번 충전해 피버를 시작하고 충전 전 값을 적어 둔다.
        Fever fever = CreateChargedFever(RequiredClicks);
        int before = fever.ChargedCount;

        // 실행: 피버 중에 한 번 더 충전한다.
        fever.TryCharge();

        // 확인: 충전 전 값 그대로여야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(before));
    }

    [Test]
    public void 피버_중에_충전해도_10_그대로다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 피버 중에 한 번 더 충전한다.
        fever.TryCharge();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10));
    }

    [Test]
    public void 피버_중에_충전해도_MAX_그대로다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 피버 중에 한 번 더 충전한다.
        fever.TryCharge();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 피버_중에_4초가_흐르면_true를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 4초를 흘린다.
        bool result = fever.Tick(4);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 피버_중에_4초가_흐르면_6이다()
    {
        // 준비와 실행: 피버 중에 4초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(6));
    }

    [Test]
    public void 피버_중에_4초가_흐르면_0점6이다()
    {
        // 준비와 실행: 피버 중에 4초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.6f));
    }

    [Test]
    public void 피버_중에_4초가_흐르면_true다()
    {
        // 준비와 실행: 피버 중에 4초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void TryCharge_10초가_흘러_피버가_끝난_뒤_한_번_충전하면_true를_돌려준다()
    {
        // 준비: 피버 중에 10초를 흘려 피버를 끝낸다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 실행: 한 번 충전한다.
        bool result = fever.TryCharge();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void PercentText_10초가_흘러_피버가_끝난_뒤_한_번_충전하면_3퍼센트다()
    {
        // 준비: 피버 중에 10초를 흘려 피버를 끝낸다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 실행: 한 번 충전한다.
        fever.TryCharge();

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 피버_중에_10초가_흐르면_true를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 10초를 흘린다.
        bool result = fever.Tick(10);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 피버_중에_10초가_흐르면_false다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void RemainingSeconds_피버_중에_10초가_흐르면_0이다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0));
    }

    [Test]
    public void ChargedCount_피버_중에_10초가_흐르면_0이다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버_중에_10초가_흐르면_0퍼센트다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 피버_중에_10초가_흐르면_1이다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void GaugeRatio_피버_중에_10초가_흐르면_0이다()
    {
        // 준비와 실행: 피버 중에 10초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 10);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 피버_중에_11초가_흐르면_true를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 11초를 흘린다.
        bool result = fever.Tick(11);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 피버_중에_11초가_흐르면_false다()
    {
        // 준비와 실행: 피버 중에 11초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 11);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void RemainingSeconds_피버_중에_11초가_흐르면_0이다()
    {
        // 준비와 실행: 피버 중에 11초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 11);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0));
    }

    [Test]
    public void ChargedCount_피버_중에_11초가_흐르면_0이다()
    {
        // 준비와 실행: 피버 중에 11초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 11);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버_중에_11초가_흐르면_0퍼센트다()
    {
        // 준비와 실행: 피버 중에 11초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 11);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 피버_중에_11초가_흐르면_1이다()
    {
        // 준비와 실행: 피버 중에 11초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 11);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 피버_중에_9점9초가_흐르면_true다()
    {
        // 준비와 실행: 피버 중에 9.9초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 9.9);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버_중에_4초가_두_번_흐르면_2다()
    {
        // 준비: 피버 중에 4초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 4);

        // 실행: 4초를 한 번 더 흘린다.
        fever.Tick(4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(2));
    }

    [Test]
    public void 시간이_5인_기획_값의_피버_중에_4초가_흐르면_0점2다()
    {
        // 준비: 시간이 5인 기획 값의 피버를 30번 충전한다.
        Fever fever = CreateChargedFever(new FeverSpec(RequiredClicks, 5, DamageMultiplier), RequiredClicks);

        // 실행: 4초를 흘린다.
        fever.Tick(4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.2f));
    }

    [Test]
    public void Tick_3번_충전한_피버가_아닌_상태에서_4초가_흐르면_false를_돌려준다()
    {
        // 준비: 3번 충전한다.
        Fever fever = CreateChargedFever(3);

        // 실행: 4초를 흘린다.
        bool result = fever.Tick(4);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void ChargedCount_3번_충전한_상태에서_4초가_흘러도_3이다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(3));
    }

    [Test]
    public void GaugeRatio_3번_충전한_상태에서_4초가_흘러도_0점1이다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.1f));
    }

    [Test]
    public void PercentText_3번_충전한_상태에서_4초가_흘러도_10퍼센트다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("10%"));
    }

    [Test]
    public void IsActive_3번_충전한_상태에서_4초가_흘러도_false다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void RemainingSeconds_3번_충전한_상태에서_4초가_흘러도_0이다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0));
    }

    [Test]
    public void DamageMultiplier_3번_충전한_상태에서_4초가_흘러도_1이다()
    {
        // 준비와 실행: 3번 충전한 상태에서 4초를 흘린다.
        Fever fever = CreateTickedFever(3, 4);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 피버_중에_0초가_흐르면_false를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: 0초를 흘린다.
        bool result = fever.Tick(0);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_0초가_흘러도_10이다()
    {
        // 준비와 실행: 피버 중에 0초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, 0);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10));
    }

    [Test]
    public void 피버_중에_마이너스1초가_흐르면_false를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: -1초를 흘린다.
        bool result = fever.Tick(-1);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_마이너스1초가_흘러도_10이다()
    {
        // 준비와 실행: 피버 중에 -1초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, -1);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10));
    }

    [Test]
    public void 피버_중에_NaN초가_흐르면_false를_돌려준다()
    {
        // 준비: 30번 충전해 피버를 시작한다.
        Fever fever = CreateChargedFever(RequiredClicks);

        // 실행: NaN초를 흘린다.
        bool result = fever.Tick(double.NaN);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_NaN초가_흘러도_10이다()
    {
        // 준비와 실행: 피버 중에 NaN초를 흘린다.
        Fever fever = CreateTickedFever(RequiredClicks, double.NaN);

        // 확인: 기대한 값이어야 한다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10));
    }
}
