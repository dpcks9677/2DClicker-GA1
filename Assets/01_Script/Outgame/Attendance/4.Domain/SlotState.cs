// 출석 창 한 칸의 상태
public enum SlotState
{
    // 받은 칸 (UI: DoneCover, Check)
    Claimed,

    // 오늘 받을 칸 (UI: ReadyBg, Highlight, Sparkle)
    Ready,

    // 아직 먼 칸
    Locked
}
