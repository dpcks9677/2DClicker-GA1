// 출석 상태를 불러오는 저장소의 약속.
public interface IAttendanceRepository
{
    // 저장된 값이 없으면 0칸, 날짜 없음을 돌려준다.
    Attendance Load();
}
