using System;

// 오늘 날짜를 알려 주는 약속.
public interface IDateProvider
{
    DateTime Today { get; }
}
