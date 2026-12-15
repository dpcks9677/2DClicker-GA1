using System;

// 기기 현지 시각으로 오늘 날짜를 알려 주는 IClock 구현체
public class LocalClock : IClock
{
    // DateTime.Now.Date
    public DateTime Today => DateTime.Now.Date;
}
