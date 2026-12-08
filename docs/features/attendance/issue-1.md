# 이슈 1. 출석 창을 열고 7일 보상 보기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

`Assets/01_Script/` 아래:

- `Outgame/Attendance/4.Domain/`: `Attendance`, `IReadOnlyAttendance`, `IAttendanceRepository`, `IDateProvider`, `DeviceDateProvider`, `AttendanceReward`, `AttendanceRewardTableSO`
- `Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository`
- `Outgame/Attendance/3.Manager/AttendanceManager`
- `Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase`
- `UI/Attendance/`: `UI_AttendancePopup`, `UI_AttendanceButton`
- `Tests/Editor/Attendance/`

기획 값 에셋: `Assets/07_Data/AttendanceRewardTable.asset`(`prd.md` ADR-6, 값은 `spec-fixed.md` 3장). Red 뒤에 만든다.

```csharp
public class Attendance : IReadOnlyAttendance
{
    public const int DayCount = 7;
    public int ClaimedCount { get; private set; }         // 0~7
    public DateTime? LastClaimDate { get; private set; }  // 날짜만

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);
    public bool CanClaim(DateTime today);
    public int? GetClaimableDay(DateTime today);          // 1~7, 오늘 받았으면 null
    public int GetCheckedCount(DateTime today);
}
// IReadOnlyAttendance: 위의 두 프로퍼티와 세 메서드

public interface IAttendanceRepository
{
    Attendance Load();          // 저장값이 없으면 0칸, 날짜 없음. 저장은 이슈 2에서 추가
}

public interface IDateProvider { DateTime Today { get; } }
public class DeviceDateProvider : IDateProvider { public DateTime Today { get; } }

[Serializable]
public class AttendanceReward
{
    public CurrencyType Type { get; }
    public double Amount { get; }
}

public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceReward> Rewards { get; }
    public Currency GetReward(int day);
    public IReadOnlyList<string> Validate();              // 틀린 점 목록, 비면 통과
}

public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);
    public Attendance Load();
}

public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;
    public bool CanClaim { get; }
    public int? ClaimableDay { get; }
    public int CheckedCount { get; }
    public Currency GetReward(int day);
    protected override void OnAwake();
}

public class ClaimAttendanceUseCase { public bool CanExecute(); }
// UI_AttendancePopup: Open(), Close()   UI_AttendanceButton: 공개 멤버 없음
```

### 기존 변경

없다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance` 생성자 | 칸 수가 0~7 밖 | `ArgumentOutOfRangeException` |
| `GetReward` | 일차가 1~7 밖 | `ArgumentOutOfRangeException` |
| `Validate` | 항목이 7개가 아님, 수량이 0 이하·NaN·무한대, 종류가 골드·젬이 아님 | 이유를 모두 담은 목록 |
| 저장소 생성자 | 이메일이 비어 있음 | `ArgumentException` |
| `AttendanceManager` 시작 | 보상 표가 연결 안 됨 또는 검사 실패 | `InvalidOperationException` |
| `AttendanceManager` 시작 | 로그인 계정 없음 | 경고, `LoginScene` 열기, 0칸 유지 |

### 승인 때 함께 정한 것

- `Validate`는 인스턴스 메서드이고, 연결 안 된 표는 Manager가 확인한다.
- 칸의 동전 그림은 보상 종류에 따라 바꾼다.
- Manager의 `Current` 프로퍼티는 두지 않는다.
- 변경 이벤트는 이슈 2부터 발행한다.

## 테스트 시나리오

테스트 자리 (`Assets/01_Script/Tests/Editor/Attendance/`):

- `AttendanceTests.cs` (엔티티)
- `AttendanceRewardTableTests.cs` (보상 표)
- `PlayerPrefsAttendanceRepositoryTests.cs` (생성자만)

날짜는 테스트 안에서 고정한 값을 넘기고 `DateTime.Today`를 쓰지 않는다. 보상 표는 `ScriptableObject.CreateInstance`로 만들고 `JsonUtility`로 `_rewards`, `_type`, `_amount`를 채운다.

### 정상

- [x] [정상] `Attendance` 생성자 — 3칸과 어제 날짜로 만들면 `ClaimedCount`는 3이고 `LastClaimDate`는 어제다
- [x] [정상] `Attendance.CanClaim` — 0칸이고 날짜가 없으면 `true`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 0칸이고 날짜가 없으면 1을 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 0칸이고 날짜가 없으면 0을 돌려준다
- [x] [정상] `Attendance.CanClaim` — 3칸이고 마지막 수령이 오늘이면 `false`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸이고 마지막 수령이 오늘이면 `null`을 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸이고 마지막 수령이 오늘이면 3을 돌려준다
- [x] [정상] `Attendance.CanClaim` — 3칸이고 마지막 수령이 어제이면 `true`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸이고 마지막 수령이 어제이면 4를 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸이고 마지막 수령이 어제이면 3을 돌려준다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 1일차를 읽으면 골드 100이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 3일차를 읽으면 젬 5다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 7일차를 읽으면 젬 100이다
- [x] [정상] `AttendanceRewardTableSO.Validate` — 항목 7개, 수량 모두 0 초과, 종류 골드 또는 젬인 표는 빈 목록을 돌려준다
- [x] [정상] `AttendanceRewardTableSO.Validate` — `AttendanceRewardTable.asset`은 빈 목록을 돌려준다

### 경계

- [x] [경계] `Attendance` 생성자 — 0칸과 7칸은 예외 없이 만들어진다
- [x] [경계] `Attendance` 생성자 — 14시 30분이 든 날짜를 주면 `LastClaimDate`는 같은 날 0시다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 7일 전이면 `true`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 내일이면 `true`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 오늘 0시이고 `today`가 오늘 14시 30분이면 `false`를 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 3칸이고 마지막 수령이 내일이면 4를 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 7칸이고 마지막 수령이 어제이면 1을 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 7칸이고 마지막 수령이 오늘이면 `null`을 돌려준다
- [x] [경계] `Attendance.GetCheckedCount` — 7칸이고 마지막 수령이 어제이면 0을 돌려준다
- [x] [경계] `Attendance.GetCheckedCount` — 7칸이고 마지막 수령이 오늘이면 7을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 6개이면 항목 수 이유가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 8개이면 항목 수 이유가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량이 0인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량이 모두 0.5인 7칸 표는 빈 목록을 돌려준다

### 예외

- [x] [예외] `Attendance` 생성자 — 칸 수가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Attendance` 생성자 — 칸 수가 8이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 일차가 0이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 항목이 8개인 표에서 일차가 8이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 음수인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 NaN인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 무한대인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 종류가 `Count`인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 항목이 6개이고 수량이 0인 항목도 있으면 두 이유가 모두 목록에 든다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 `null`이면 `ArgumentException`을 던진다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`을 던진다

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_*`: 싱글톤 MonoBehaviour와 화면이라 Play로 확인한다. 보상 표가 연결 안 된 경우의 예외도 Manager의 일이라 Play에서 연결을 비워 확인한다.
- `PlayerPrefsAttendanceRepository.Load`: `PlayerPrefs`를 읽는다. 값이 없을 때 0칸인 것은 새 계정 Play 확인에서 본다.
- `DeviceDateProvider.Today`: 실행할 때마다 값이 달라진다.

## Play로 확인 (시나리오 아님)

- Given 새 계정, When 출석 버튼을 누른다, Then 창이 열리고 `1일차\n+100 골드`부터 `7일차\n+100 젬`까지 표의 글이 보인다.
- Given 새 계정의 출석 창, When 칸을 본다, Then 1일차만 `Highlight`가 켜지고 `Check`는 일곱 칸 모두 꺼져 있다.
- Given 새 계정의 출석 창, When 버튼과 문구를 본다, Then `ClaimButton`이 활성이고 「오늘 출석 보상을 받으세요.」다.
- Given 출석 창, When 화면을 본다, Then `Confetti`, `Sparkle`, `FxSparkle`, `FxGlow`, `FxRays`가 보이지 않는다.
- Given 열린 창, When `CloseButton`을 누르고 출석 버튼을 다시 누른다, Then 닫혔다가 다시 열린다.
- Given 로그인 직후, When 그냥 둔다, Then 창은 자동으로 열리지 않는다.
- Given 로그인 없이 `GameScene`을 Play, When 시작한다, Then 경고가 남고 `LoginScene`이 열린다.
- Given 보상 표 항목을 6개로 줄임, When Play한다, Then 어긴 규칙이 적힌 예외가 난다. 확인 뒤 값을 되돌린다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 0칸·날짜 없음 → 받을 수 있고 칸 1, 체크 0 | 정상의 0칸 `CanClaim`·`GetClaimableDay`·`GetCheckedCount` |
| 3칸·오늘 수령 → 받을 수 없고 칸 없음, 체크 3 | 정상의 「마지막 수령이 오늘」 세 줄 |
| 3칸·어제 수령 → 받을 수 있고 칸 4, 체크 3 | 정상의 「마지막 수령이 어제」 세 줄 |
| 마지막 수령이 미래 → 받을 수 있다 | 경계의 「내일」 `CanClaim` |
| 1·3·7일차가 골드 100, 젬 5, 젬 100 | 정상의 `GetReward` 세 줄 |
| 항목 7개·수량 0 초과·골드 또는 젬 → 통과 | 정상의 `Validate` 두 줄 |
| 항목 6개 또는 8개 → 실패 | 경계의 `Validate` 6개, 8개 |
| 수량 0 또는 음수 → 실패 | 경계의 수량 0, 예외의 음수 |
| 종류가 `Count` → 실패 | 예외의 `Count` |

완료 조건 밖에서 더한 것:

- `Attendance` 생성자 다섯 줄(값 보관, 0·7 허용, 시각 제거, -1·8 예외): 시그니처의 생성자 규칙이다.
- 7칸 상태 네 줄: 같은 읽기 규칙의 경계다. 새 바퀴로 실제 도는 동작은 이슈 3이다.
- `CanClaim`의 7일 전, 0시와 14시 30분, `GetClaimableDay`의 미래: 날짜 비교의 경계다.
- `GetReward`의 0과 8: 「실패하는 경우」의 일차 범위다. 8은 항목이 8개인 표로 확인해, 목록 크기 때문에 우연히 통과하지 않게 한다.
- `Validate`의 0.5, NaN, 무한대, 두 이유 모으기: 「실패하는 경우」의 검사 줄이다.
- 저장소 생성자의 `null`·빈 문자열: 「실패하는 경우」의 저장소 줄이다.
