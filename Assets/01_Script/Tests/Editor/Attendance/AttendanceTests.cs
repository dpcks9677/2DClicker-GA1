using System;
using NUnit.Framework;

// Attendance 엔티티가 정해 둔 날짜·칸 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceTests
{
    // 테스트의 기준이 되는 고정한 오늘 날짜.
    private static readonly DateTime Today = new DateTime(2026, 1, 15);

    [Test]
    public void 생성자_3칸과_어제_날짜로_만들면_ClaimedCount는_3이고_LastClaimDate는_어제다()
    {
        // 준비: 어제 날짜를 정한다.
        DateTime yesterday = Today.AddDays(-1);

        // 실행: 3칸과 어제 날짜로 만든다.
        Attendance attendance = new Attendance(3, yesterday);

        // 확인: 칸 수와 날짜가 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(yesterday));
    }

    [Test]
    public void CanClaim_0칸이고_날짜가_없으면_true를_돌려준다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 기준으로 CanClaim을 부른다.
        bool result = attendance.CanClaim(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_0칸이고_날짜가_없으면_1을_돌려준다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void GetCheckedCount_0칸이고_날짜가_없으면_0을_돌려준다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 기준으로 GetCheckedCount를 부른다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CanClaim_3칸이고_마지막_수령이_오늘이면_false를_돌려준다()
    {
        // 준비: 마지막 수령이 오늘인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 기준으로 CanClaim을 부른다.
        bool result = attendance.CanClaim(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetClaimableDay_3칸이고_마지막_수령이_오늘이면_null을_돌려준다()
    {
        // 준비: 마지막 수령이 오늘인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetCheckedCount_3칸이고_마지막_수령이_오늘이면_3을_돌려준다()
    {
        // 준비: 마지막 수령이 오늘인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 기준으로 GetCheckedCount를 부른다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void CanClaim_3칸이고_마지막_수령이_어제이면_true를_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행: 오늘 기준으로 CanClaim을 부른다.
        bool result = attendance.CanClaim(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetClaimableDay_3칸이고_마지막_수령이_어제이면_4를_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(4));
    }

    [Test]
    public void GetCheckedCount_3칸이고_마지막_수령이_어제이면_3을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행: 오늘 기준으로 GetCheckedCount를 부른다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(3));
    }

    [TestCase(0)]
    [TestCase(7)]
    public void 생성자_0칸과_7칸은_예외_없이_만들어진다(int claimedCount)
    {
        // 실행·확인: 만들 때 예외가 없어야 한다.
        Assert.DoesNotThrow(() => new Attendance(claimedCount));
    }

    [Test]
    public void 생성자_14시_30분이_든_날짜를_주면_LastClaimDate는_같은_날_0시다()
    {
        // 준비: 14시 30분이 든 날짜를 정한다.
        DateTime afternoon = Today.AddHours(14).AddMinutes(30);

        // 실행: 그 날짜로 만든다.
        Attendance attendance = new Attendance(3, afternoon);

        // 확인: 같은 날 0시여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 마지막_수령이_7일_전이면_true를_돌려준다()
    {
        // 준비: 마지막 수령이 7일 전인 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-7));

        // 실행: 오늘 기준으로 CanClaim을 부른다.
        bool result = attendance.CanClaim(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 마지막_수령이_내일이면_true를_돌려준다()
    {
        // 준비: 마지막 수령이 내일인 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(1));

        // 실행: 오늘 기준으로 CanClaim을 부른다.
        bool result = attendance.CanClaim(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 마지막_수령이_오늘_0시이고_today가_오늘_14시_30분이면_false를_돌려준다()
    {
        // 준비: 마지막 수령이 오늘 0시인 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 14시 30분 기준으로 받을 수 있는지 본다.
        bool result = attendance.CanClaim(Today.AddHours(14).AddMinutes(30));

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetClaimableDay_3칸이고_마지막_수령이_내일이면_4를_돌려준다()
    {
        // 준비: 마지막 수령이 내일인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(1));

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(4));
    }

    [Test]
    public void GetClaimableDay_7칸이고_마지막_수령이_어제이면_1을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void GetClaimableDay_7칸이고_마지막_수령이_오늘이면_null을_돌려준다()
    {
        // 준비: 마지막 수령이 오늘인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 기준으로 GetClaimableDay를 부른다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetCheckedCount_7칸이고_마지막_수령이_어제이면_0을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 기준으로 GetCheckedCount를 부른다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void GetCheckedCount_7칸이고_마지막_수령이_오늘이면_7을_돌려준다()
    {
        // 준비: 마지막 수령이 오늘인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 기준으로 GetCheckedCount를 부른다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 기대한 값이어야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수가_마이너스1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 칸 수 -1로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1));
    }

    [Test]
    public void 칸_수가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 칸 수 8로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8));
    }

    [Test]
    public void TryClaim_0칸이고_날짜가_없으면_true를_돌려준다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령을 시도한다.
        bool result = attendance.TryClaim(Today);

        // 확인: 받았어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void TryClaim_0칸에서_오늘_수령하면_ClaimedCount는_1이다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_0칸에서_오늘_수령하면_LastClaimDate는_오늘이다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령이 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void TryClaim_0칸에서_오늘_수령한_뒤_CanClaim은_false다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 오늘은 더 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void TryClaim_3칸이고_마지막_수령이_어제이면_ClaimedCount는_4가_된다()
    {
        // 준비: 마지막 수령이 어제인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 4이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void TryClaim_6칸이고_마지막_수령이_어제이면_ClaimedCount는_7이_된다()
    {
        // 준비: 마지막 수령이 어제인 6칸 출석을 만든다.
        Attendance attendance = new Attendance(6, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void TryClaim_7칸이고_마지막_수령이_어제이면_ClaimedCount는_1이_된다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_수령이_내일이면_LastClaimDate는_오늘이_된다()
    {
        // 준비: 마지막 수령이 내일인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령이 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void today가_오늘_14시_30분이면_LastClaimDate는_오늘_0시다()
    {
        // 준비: 날짜가 없는 0칸 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 14시 30분에 수령한다.
        attendance.TryClaim(Today.AddHours(14).AddMinutes(30));

        // 확인: 마지막 수령이 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_수령한_상태에서_다시_부르면_false를_돌려준다()
    {
        // 준비: 오늘 수령한 1칸 출석을 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 오늘 수령을 시도한다.
        bool result = attendance.TryClaim(Today);

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void TryClaim_3칸이고_마지막_수령이_오늘이면_부른_뒤에도_ClaimedCount는_3이다()
    {
        // 준비: 마지막 수령이 오늘인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void TryClaim_3칸이고_마지막_수령이_오늘이면_부른_뒤에도_LastClaimDate는_오늘이다()
    {
        // 준비: 마지막 수령이 오늘인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령이 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void TryClaim_마지막_수령이_오늘_0시이고_today가_오늘_14시_30분이면_false를_돌려준다()
    {
        // 준비: 마지막 수령이 오늘 0시인 3칸 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 14시 30분에 수령을 시도한다.
        bool result = attendance.TryClaim(Today.AddHours(14).AddMinutes(30));

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void TryClaim_1칸이고_마지막_수령이_어제일_때_오늘_수령하면_ClaimedCount는_2다()
    {
        // 준비: 마지막 수령이 어제인 1칸 출석을 만든다.
        Attendance attendance = new Attendance(1, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void GetClaimableDay_2칸이고_마지막_수령이_사흘_전이면_오늘_3을_돌려준다()
    {
        // 준비: 마지막 수령이 사흘 전인 2칸 출석을 만든다.
        Attendance attendance = new Attendance(2, Today.AddDays(-3));

        // 실행: 오늘 받을 칸을 묻는다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 건너뛴 날과 상관없이 3이어야 한다.
        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void TryClaim_6칸이고_마지막_수령이_어제일_때_오늘_수령하면_ClaimedCount는_7이다()
    {
        // 준비: 마지막 수령이 어제인 6칸 출석을 만든다.
        Attendance attendance = new Attendance(6, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void GetCheckedCount_6칸이고_마지막_수령이_어제일_때_오늘_수령한_뒤에는_오늘_7을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 6칸 출석을 만들고 오늘 수령한다.
        Attendance attendance = new Attendance(6, Today.AddDays(-1));
        attendance.TryClaim(Today);

        // 실행: 오늘 체크한 칸 수를 묻는다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 7칸 모두 체크여야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void CanClaim_6칸이고_마지막_수령이_어제일_때_오늘_수령한_뒤에는_오늘_false를_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 6칸 출석을 만들고 오늘 수령한다.
        Attendance attendance = new Attendance(6, Today.AddDays(-1));
        attendance.TryClaim(Today);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 어느_날_00_00_00에_수령한_뒤_그날_23_59_59로_물으면_false를_돌려준다()
    {
        // 준비: 어느 날 00:00:00에 수령한다.
        Attendance attendance = new Attendance();
        Assert.That(attendance.TryClaim(Today), Is.True);

        // 실행: 그날 23:59:59 기준으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today.AddHours(23).AddMinutes(59).AddSeconds(59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 어느_날_00_00_00에_수령한_뒤_다음_날_00_00_00으로_물으면_true를_돌려준다()
    {
        // 준비: 어느 날 00:00:00에 수령한다.
        Attendance attendance = new Attendance();
        Assert.That(attendance.TryClaim(Today), Is.True);

        // 실행: 다음 날 00:00:00 기준으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(Today.AddDays(1));

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetCheckedCount_7칸이고_마지막_수령이_어제이면_오늘_0을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 체크한 칸 수를 묻는다.
        int result = attendance.GetCheckedCount(Today);

        // 확인: 새 바퀴라 0이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void GetClaimableDay_7칸이고_마지막_수령이_어제이면_오늘_1을_돌려준다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 받을 칸을 묻는다.
        int? result = attendance.GetClaimableDay(Today);

        // 확인: 1일차로 돌아가야 한다.
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_7칸이고_마지막_수령이_어제일_때_오늘_수령하면_ClaimedCount는_1이다()
    {
        // 준비: 마지막 수령이 어제인 7칸 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }
}
