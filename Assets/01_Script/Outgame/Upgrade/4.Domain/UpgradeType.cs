// 업그레이드 다섯 종류
public enum UpgradeType
{
    // 클릭 파워를 고정값만큼 올린다
    ClickFlat,

    // 클릭 파워를 퍼센트만큼 올린다
    ClickPercent,

    // 자동 파워를 고정값만큼 올린다
    AutoFlat,

    // 자동 파워를 퍼센트만큼 올린다
    AutoPercent,

    // 클릭 파워와 자동 파워를 모두 퍼센트만큼 올린다
    AllPercent
}
