using System;

// 기기 시계로 오늘 날짜를 알려 주는 클래스.
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Today;
}
