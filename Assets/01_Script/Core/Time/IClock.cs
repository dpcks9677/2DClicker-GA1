using System;

// 오늘 날짜를 알려 주는 약속. 테스트에서 날짜를 흉내 내거나 서버 시각으로 바꿀 수 있게 한다
public interface IClock
{
    // 오늘 날짜 (시각은 버린 날짜)
    DateTime Today { get; }
}
