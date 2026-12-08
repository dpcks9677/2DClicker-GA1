using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// PlayerPrefsAttendanceRepository의 생성, 저장, 불러오기를 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "a@test.com";
    private const string EmailB = "b@test.com";
    private const string CountKeyA = EmailA + "_Attendance_ClaimedCount";
    private const string DateKeyA = EmailA + "_Attendance_LastClaimDate";

    private static readonly string[] TestKeys =
    {
        CountKeyA,
        DateKeyA,
        EmailB + "_Attendance_ClaimedCount",
        EmailB + "_Attendance_LastClaimDate",
    };

    private static readonly DateTime ClaimDate = new DateTime(2026, 3, 5);
    private static readonly Regex BrokenWarning = new Regex("출석 저장값이 깨져");

    // 테스트 전에 이미 있던 값. 끝나면 되돌린다.
    private readonly Dictionary<string, string> _backup = new Dictionary<string, string>();

    [SetUp]
    public void SetUp()
    {
        // 이미 있던 값은 보관하고 빈 상태에서 시작한다.
        _backup.Clear();
        foreach (string key in TestKeys)
        {
            if (PlayerPrefs.HasKey(key))
            {
                _backup[key] = PlayerPrefs.GetString(key);
                PlayerPrefs.DeleteKey(key);
            }
        }
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 키를 지우고 보관한 값을 되돌린다.
        foreach (string key in TestKeys)
        {
            PlayerPrefs.DeleteKey(key);
            if (_backup.TryGetValue(key, out string value))
            {
                PlayerPrefs.SetString(key, value);
            }
        }

        PlayerPrefs.Save();
    }

    // 현재 문화권을 ar-SA로 바꾼 채 실행하고 되돌린다.
    private static void RunInArabicCulture(Action action)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    // a@test.com의 두 키에 저장값을 넣는다. null인 키는 만들지 않는다.
    private static void SetSavedValues(string count, string date)
    {
        if (count != null)
        {
            PlayerPrefs.SetString(CountKeyA, count);
        }

        if (date != null)
        {
            PlayerPrefs.SetString(DateKeyA, date);
        }
    }

    [Test]
    public void 이메일이_null이면_ArgumentException을_던진다()
    {
        // 실행·확인: null 이메일로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 실행·확인: 빈 문자열 이메일로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }

    [Test]
    public void Save_atestcom으로_1칸과_20260305를_저장하면_ClaimedCount_키의_문자열은_1이다()
    {
        // 준비: a@test.com 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 1칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, ClaimDate));

        // 확인: 칸 수 문자열이 저장돼야 한다.
        Assert.That(PlayerPrefs.GetString(CountKeyA), Is.EqualTo("1"));
    }

    [Test]
    public void Save_atestcom으로_1칸과_20260305를_저장하면_LastClaimDate_키의_문자열은_20260305다()
    {
        // 준비: a@test.com 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 1칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, ClaimDate));

        // 확인: 날짜 문자열이 저장돼야 한다.
        Assert.That(PlayerPrefs.GetString(DateKeyA), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void Load_atestcom으로_1칸과_20260305를_저장한_뒤_같은_이메일로_불러오면_1칸과_20260305다()
    {
        // 준비: 1칸과 2026-03-05를 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(1, ClaimDate));

        // 실행: 같은 이메일의 새 저장소로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(1));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
    }

    [Test]
    public void Save_3칸을_저장한_뒤_날짜_없는_0칸을_저장하고_불러오면_0칸_날짜_없음이다()
    {
        // 준비: 3칸을 저장해 둔다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, ClaimDate));

        // 실행: 날짜 없는 0칸을 저장하고 불러온다.
        repository.Save(new Attendance());
        Attendance loaded = repository.Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void Save_현재_문화권이_arSA일_때_20260305를_저장하면_날짜_문자열은_20260305다()
    {
        // 준비: a@test.com 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: ar-SA에서 저장한다.
        RunInArabicCulture(() => repository.Save(new Attendance(1, ClaimDate)));

        // 확인: 날짜 문자열이 그레고리력 형식이어야 한다.
        Assert.That(PlayerPrefs.GetString(DateKeyA), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void Load_현재_문화권이_arSA일_때_20260305를_저장하고_불러오면_LastClaimDate는_20260305다()
    {
        // 준비: a@test.com 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: ar-SA에서 저장하고 불러온다.
        Attendance loaded = null;
        RunInArabicCulture(() =>
        {
            repository.Save(new Attendance(1, ClaimDate));
            loaded = repository.Load();
        });

        // 확인: 날짜가 그대로여야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
    }

    [Test]
    public void Load_이메일_A로_3칸을_저장한_뒤_이메일_B로_불러오면_0칸_날짜_없음이다()
    {
        // 준비: 이메일 A로 3칸을 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, ClaimDate));

        // 실행: 이메일 B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void Save_null을_주면_ArgumentNullException을_던진다()
    {
        // 준비: a@test.com 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행·확인: null을 저장하면 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => repository.Save(null));
    }

    [Test]
    public void 두_키가_모두_없으면_0칸_날짜_없음이다()
    {
        // 준비: 두 키를 만들지 않는다.

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 두_키가_모두_없으면_경고가_없다()
    {
        // 준비: 두 키를 만들지 않는다.

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 아무 로그도 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_7_날짜_20260305이면_7칸_20260305다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("7", "2026-03-05");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
    }

    [Test]
    public void 칸_수_7_날짜_20260305이면_경고가_없다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("7", "2026-03-05");

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 아무 로그도 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_0_날짜가_빈_문자열이면_경고가_없다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("0", string.Empty);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 아무 로그도 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_8_날짜_20260305이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("8", "2026-03-05");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_8_날짜_20260305이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("8", "2026-03-05");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_마이너스1_날짜_20260305이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("-1", "2026-03-05");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_마이너스1_날짜_20260305이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("-1", "2026-03-05");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_0_날짜_20260305이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("0", "2026-03-05");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_0_날짜_20260305이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("0", "2026-03-05");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_1_날짜_키_없음이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("1", null);

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_1_날짜_키_없음이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("1", null);
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_3_날짜_notadate이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("3", "not-a-date");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_3_날짜_notadate이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("3", "not-a-date");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_abc_날짜_20260305이면_0칸_날짜_없음이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("abc", "2026-03-05");

        // 실행: 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 기대와 같아야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_abc_날짜_20260305이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("abc", "2026-03-05");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_키_없음_날짜_20260305이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues(null, "2026-03-05");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_0_날짜_notadate이면_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("0", "not-a-date");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_8_날짜_notadate처럼_두_규칙을_어겨도_경고가_한_줄이다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("8", "not-a-date");
        LogAssert.Expect(LogType.Warning, BrokenWarning);

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 경고 한 번 말고 다른 로그가 없어야 한다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸_수_3_날짜_notadate를_불러온_뒤에도_두_키의_문자열은_그대로다()
    {
        // 준비: 저장값을 문자열로 직접 넣는다.
        SetSavedValues("3", "not-a-date");

        // 실행: 불러온다.
        new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 두 키의 문자열이 그대로여야 한다.
        Assert.That(PlayerPrefs.GetString(CountKeyA), Is.EqualTo("3"));
        Assert.That(PlayerPrefs.GetString(DateKeyA), Is.EqualTo("not-a-date"));
    }
}
