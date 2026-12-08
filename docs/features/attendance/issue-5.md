# 이슈 5. 깨진 저장값을 처음 출석으로 복원 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 5, `prd.md`, `spec-fixed.md` 4장. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다.

### 기존 변경

`Assets/01_Script/Outgame/Attendance/` 아래. 공개 선언은 그대로이고 `Load`의 동작을 바꾼다.

```csharp
// 4.Domain/IAttendanceRepository
public interface IAttendanceRepository
{
    // 저장된 값이 없거나 깨졌으면 0칸, 날짜 없음을 돌려준다.
    Attendance Load();
    void Save(IReadOnlyAttendance attendance);
}

// 5.Repository/PlayerPrefsAttendanceRepository
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public Attendance Load();
    // 저장된 두 문자열이 정상이면 true와 출석을 준다. 깨짐 기준을 정하는 유일한 곳이다.
    private static bool TryParse(string savedCount, string savedDate, out Attendance attendance);
}
```

- `Attendance`, `IReadOnlyAttendance`, `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_*`는 바꾸지 않는다. Manager는 지금처럼 `Load`가 준 값을 들고, 다음 수령의 `Save`가 깨진 값을 덮어쓴다.
- 두 키가 모두 없으면 첫 실행이라 깨짐 검사를 하지 않는다.
- 정상인 저장값: 칸 수가 0~`Attendance.DayCount`의 정수이고, 날짜는 비었거나 `yyyy-MM-dd`로 읽히며, 0칸이면 날짜가 비고 1칸 이상이면 날짜가 있다. `"0"`과 빈 날짜는 `Save`가 쓰는 처음 상태라 정상이다.
- 경고는 `Debug.LogWarning` 한 번이고, 줄바꿈 없는 글 「출석 저장값이 깨져 처음 상태로 되돌립니다.」다. 어긴 규칙이 여럿이어도 한 번이다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Load` | 두 키가 모두 없음 | 0칸, 날짜 없음, 경고 없음 |
| `Load` | 칸 수가 정수가 아니거나 없음 | 0칸, 날짜 없음, 경고 한 줄 |
| `Load` | 칸 수가 0~7 밖 | 0칸, 날짜 없음, 경고 한 줄 |
| `Load` | 날짜가 있는데 읽지 못함 | 0칸, 날짜 없음, 경고 한 줄 |
| `Load` | 0칸인데 날짜가 있음 | 0칸, 날짜 없음, 경고 한 줄 |
| `Load` | 1칸 이상인데 날짜가 없음 | 0칸, 날짜 없음, 경고 한 줄 |
| `Load` | 깨진 값을 읽음 | 저장값은 고쳐 쓰지 않는다(수령할 때만 저장) |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD·정의서가 정한 것: 깨짐 기준, 두 값 모두 기본값, 경고 한 줄, 첫 실행은 깨짐이 아님, 수령할 때만 저장.
- 추천해 정한 것: 깨짐 검사와 경고는 저장소(`TryParse`와 `Load`) 한 곳에 둔다.
  - 정수·날짜 형식은 저장된 문자열을 아는 저장소만 볼 수 있다.
  - 엔티티 생성자에 칸 수와 날짜의 짝 검사를 넣으면 날짜 없는 7칸을 허용하는 기존 테스트(`AttendanceTests`)가 깨진다.
  - 경고가 저장소에 있어 EditMode로 확인할 수 있다.
  - 생성자의 0~7 검사는 그대로 두되, 저장소는 그 예외에 기대지 않고 먼저 거른다.
- 추천해 정한 것: 경고 글은 위 문장으로 고정하고 테스트는 「출석 저장값이 깨져」로 찾는다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs`

저장값은 `a@test.com`의 두 키에 문자열로 직접 넣는다. 「날짜 키 없음」처럼 없다고 한 키는 만들지 않는다. 키 보관과 복원은 지금 테스트의 방식을 따른다. 경고 줄 수는 `UnityEngine.TestTools.LogAssert`로 확인하며, 「한 줄」은 그 경고가 한 번 나고 다른 로그가 없는 것, 「경고가 없다」는 아무 로그도 없는 것이다.

### 정상

- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 두 키가 모두 없으면 0칸, 날짜 없음이다 (이미 동작)
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 두 키가 모두 없으면 경고가 없다 (이미 동작)
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `7`, 날짜 `2026-03-05`이면 7칸, 2026-03-05다 (이미 동작)
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `7`, 날짜 `2026-03-05`이면 경고가 없다 (이미 동작)

### 경계

- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `0`, 날짜가 빈 문자열이면 경고가 없다 (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `8`, 날짜 `2026-03-05`이면 0칸, 날짜 없음이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `8`, 날짜 `2026-03-05`이면 경고가 한 줄이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `-1`, 날짜 `2026-03-05`이면 0칸, 날짜 없음이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `-1`, 날짜 `2026-03-05`이면 경고가 한 줄이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `0`, 날짜 `2026-03-05`이면 0칸, 날짜 없음이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `0`, 날짜 `2026-03-05`이면 경고가 한 줄이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `1`, 날짜 키 없음이면 0칸, 날짜 없음이다 (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `1`, 날짜 키 없음이면 경고가 한 줄이다

### 예외

- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `3`, 날짜 `not-a-date`이면 0칸, 날짜 없음이다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `3`, 날짜 `not-a-date`이면 경고가 한 줄이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `abc`, 날짜 `2026-03-05`이면 0칸, 날짜 없음이다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `abc`, 날짜 `2026-03-05`이면 경고가 한 줄이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 키 없음, 날짜 `2026-03-05`이면 경고가 한 줄이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `0`, 날짜 `not-a-date`이면 경고가 한 줄이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `8`, 날짜 `not-a-date`처럼 두 규칙을 어겨도 경고가 한 줄이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 `3`, 날짜 `not-a-date`를 불러온 뒤에도 두 키의 문자열은 그대로다 (이미 동작)

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager`, `UI_*`: 바꾸지 않는다. 복원한 값으로 창이 열리고 수령이 저장되는 것은 Play로 확인한다.

## Play로 확인 (시나리오 아님)

- Given 테스트 계정의 칸 수를 9로 바꿈, When 창을 연다, Then 1일차가 오늘 칸이고 경고가 한 줄이며 안내 화면은 없다.
- Given 위 계정, When 수령하고 Play를 다시 시작한다, Then 1일차 체크가 유지되고 경고가 없다.
- Given 위 계정이 수령 전, When HUD를 본다, Then `RedDot`이 켜져 있다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 저장값 없음 → 0칸, 날짜 없음, 경고 없음 | 정상의 「두 키가 모두 없으면」 두 줄 |
| 칸 수 8 또는 -1 → 기본값, 경고 한 줄 | 경계의 `8` 두 줄, `-1` 두 줄 |
| 날짜 `not-a-date` → 두 값 모두 기본값 | 예외의 `3`·`not-a-date` 첫 줄 |
| 0칸인데 날짜 있음 → 기본값 | 경계의 `0`·`2026-03-05` 첫 줄 |
| 1칸 이상인데 날짜 없음 → 기본값 | 경계의 `1`·날짜 키 없음 첫 줄 |
| 7칸과 정상 날짜 → 그대로 | 정상의 `7`·`2026-03-05` 첫 줄 |

완료 조건 밖에서 더한 것:

- `7`·정상 날짜의 경고 없음, `0`·빈 날짜의 경고 없음: 정상 값을 깨짐으로 보지 않는지 확인한다.
- `not-a-date`, 0칸에 날짜, 1칸에 날짜 없음의 경고 한 줄: 이슈 설명의 「경고 로그 한 줄」이다.
- `abc`, 칸 수 키 없음: 정의서 4장의 「칸 수가 정수가 아니거나」다.
- `0`·`not-a-date`: 읽지 못한 날짜를 빈 날짜로 보지 않는지 확인한다.
- 두 규칙을 함께 어긴 값: 경고가 두 번 나지 않는지 확인한다.
- 불러온 뒤 저장값 그대로: 정의서 4장의 「수령할 때만 저장한다」다.
