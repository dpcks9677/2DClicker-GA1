// 출석 상태를 불러오는 저장소의 약속.
public interface IAttendanceRepository
{
    // 저장된 값이 없거나 깨졌으면 0칸, 날짜 없음을 돌려준다.
    Attendance Load();

    // 받은 칸 수와 마지막 수령 날짜를 함께 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
