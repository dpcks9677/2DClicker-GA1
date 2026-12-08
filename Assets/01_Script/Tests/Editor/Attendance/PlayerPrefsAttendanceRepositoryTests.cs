using System;
using NUnit.Framework;

// PlayerPrefsAttendanceRepository 생성자가 빈 이메일을 막는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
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
}
