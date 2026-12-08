# 이슈 2. 오늘 출석 보상 받기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 2, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다.

### 기존 변경

`Assets/01_Script/Outgame/Attendance/` 아래에 선언을 더한다. 있는 멤버는 그대로다.

```csharp
// 4.Domain/Attendance
public class Attendance : IReadOnlyAttendance
{
    // 오늘 칸을 받는다. 칸 수는 ClaimedCount % DayCount + 1, 마지막 수령은 today의 날짜가 된다.
    public bool TryClaim(DateTime today);
}
// IReadOnlyAttendance는 바꾸지 않는다.

// 4.Domain/IAttendanceRepository
public interface IAttendanceRepository
{
    Attendance Load();
    // 받은 칸 수와 마지막 수령 날짜를 함께 저장한다.
    void Save(IReadOnlyAttendance attendance);
}

// 5.Repository/PlayerPrefsAttendanceRepository
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public void Save(IReadOnlyAttendance attendance);
}

// 3.Manager/AttendanceManager
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private IAttendanceRepository _repository;   // OnAwake의 지역 변수를 필드로 옮긴다
    // 날짜를 한 번 읽어 수령하고, 저장하고, OnAttendanceChanged를 한 번 낸다.
    public bool TryClaim();
}

// 2.UseCase/ClaimAttendanceUseCase
public class ClaimAttendanceUseCase
{
    // CanExecute → 오늘 칸의 보상 읽기 → AttendanceManager.TryClaim → CurrencyManager.Add
    public bool Execute();
}
```

저장 형식(구현 쪽 약속): 키는 지금의 `GetKey`로 만든다(`{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`). `Load`가 `GetString`으로 읽으므로 두 값 모두 `SetString`으로 쓴다. 칸 수와 날짜(`yyyy-MM-dd`)는 `InvariantCulture`로 바꾸고, 쓴 뒤 `PlayerPrefs.Save()`를 부른다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance.TryClaim` | 마지막 수령이 `today`와 같은 날 | `false`, 두 값 그대로 |
| `PlayerPrefsAttendanceRepository.Save` | 인자가 `null` | `ArgumentNullException` |
| `PlayerPrefsAttendanceRepository.Save` | `LastClaimDate`가 없음 | 날짜를 빈 문자열로 쓴다(`Load`는 처음 상태를 돌려준다) |
| `AttendanceManager.TryClaim` | 오늘 이미 받음 | `false`, 저장과 이벤트 없음 |
| `AttendanceManager.TryClaim` | 로그인 계정 없음(저장소 없음) | 저장만 건너뛴다 |
| `ClaimAttendanceUseCase.Execute` | `CanExecute`가 `false` | `false`, 기록과 지급 없음 |
| `ClaimAttendanceUseCase.Execute` | `AttendanceManager.TryClaim`이 `false` | `false`, 지급 없음 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: 수령 규칙, 같은 날 거부, 저장하는 두 값과 날짜 형식, 수령 순서, 변경 이벤트 한 번.
- 추천해 정한 것: `TryClaim`과 `Execute`는 `bool`을 돌려준다(`Upgrade.TryLevelUp`, `PurchaseUpgradeUseCase.Execute`와 같은 모양).
- 추천해 정한 것: `Save`는 읽기만 하므로 `IReadOnlyAttendance`를 받는다.
- 추천해 정한 것: 날짜 없는 상태의 저장은 예외가 아니라 빈 문자열이다(저장 뒤 불러온 값이 같다).

## 테스트 시나리오

테스트 자리 (`Assets/01_Script/Tests/Editor/Attendance/`):

- `AttendanceTests.cs` (`TryClaim`)
- `PlayerPrefsAttendanceRepositoryTests.cs` (`Save`, 저장 뒤 `Load`)
- `AttendanceRewardTableTests.cs` (오늘 칸의 보상)

날짜는 테스트 안에서 고정한 값을 쓴다. 완료 조건이 저장된 키의 값을 보므로 저장소 테스트는 `PlayerPrefs`를 쓴다. 테스트가 만든 키만 지우고, 테스트 이메일에 이미 있던 값은 보관했다가 되돌린다. `ar-SA` 테스트는 끝나면 현재 문화권을 되돌린다.

### 정상

- [x] [정상] `Attendance.TryClaim` — 0칸이고 날짜가 없으면 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 0칸에서 오늘 수령하면 `ClaimedCount`는 1이다
- [x] [정상] `Attendance.TryClaim` — 0칸에서 오늘 수령하면 `LastClaimDate`는 오늘이다
- [x] [정상] `Attendance.TryClaim` — 0칸에서 오늘 수령한 뒤 `CanClaim`(오늘)은 `false`다
- [x] [정상] `Attendance.TryClaim` — 3칸이고 마지막 수령이 어제이면 `ClaimedCount`는 4가 된다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — `a@test.com`으로 1칸과 2026-03-05를 저장하면 `a@test.com_Attendance_ClaimedCount`의 문자열은 `1`이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — `a@test.com`으로 1칸과 2026-03-05를 저장하면 `a@test.com_Attendance_LastClaimDate`의 문자열은 `2026-03-05`다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — `a@test.com`으로 1칸과 2026-03-05를 저장한 뒤 같은 이메일로 불러오면 1칸과 2026-03-05다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 4일차만 젬 7인 표에서 3칸·어제 수령의 `GetClaimableDay`(오늘)로 읽으면 젬 7이다 (이미 동작)

### 경계

- [x] [경계] `Attendance.TryClaim` — 6칸이고 마지막 수령이 어제이면 `ClaimedCount`는 7이 된다
- [x] [경계] `Attendance.TryClaim` — 7칸이고 마지막 수령이 어제이면 `ClaimedCount`는 1이 된다
- [x] [경계] `Attendance.TryClaim` — 마지막 수령이 내일이면 `LastClaimDate`는 오늘이 된다
- [x] [경계] `Attendance.TryClaim` — `today`가 오늘 14시 30분이면 `LastClaimDate`는 오늘 0시다
- [x] [경계] `PlayerPrefsAttendanceRepository.Save` — 3칸을 저장한 뒤 날짜 없는 0칸을 저장하고 불러오면 0칸, 날짜 없음이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Save` — 현재 문화권이 `ar-SA`일 때 2026-03-05를 저장하면 날짜 문자열은 `2026-03-05`다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 현재 문화권이 `ar-SA`일 때 2026-03-05를 저장하고 불러오면 `LastClaimDate`는 2026-03-05다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로 3칸을 저장한 뒤 이메일 B로 불러오면 0칸, 날짜 없음이다

### 예외

- [x] [예외] `Attendance.TryClaim` — 오늘 수령한 상태에서 다시 부르면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 3칸이고 마지막 수령이 오늘이면 부른 뒤에도 `ClaimedCount`는 3이다
- [x] [예외] `Attendance.TryClaim` — 마지막 수령이 오늘 0시이고 `today`가 오늘 14시 30분이면 `false`를 돌려준다
- [x] [예외] `PlayerPrefsAttendanceRepository.Save` — `null`을 주면 `ArgumentNullException`을 던진다
- [x] [예외] `Attendance.TryClaim` — 3칸이고 마지막 수령이 오늘이면 부른 뒤에도 `LastClaimDate`는 오늘이다 (이미 동작)

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager.TryClaim`, `ClaimAttendanceUseCase.Execute`: 싱글톤 MonoBehaviour를 부르므로 Play로 확인한다. 「실패하는 경우」의 Manager·UseCase 줄도 같다.
- `ClaimButton` 연결: 화면 변경은 뒤에 따로 연결하고 Play로 확인한다.

## Play로 확인 (시나리오 아님)

- Given 골드 0인 새 계정의 출석 창, When `ClaimButton`을 누른다, Then HUD 골드가 100이 된다.
- Given 수령 직후, When 창을 본다, Then 1일차는 `Check`가 켜지고 `Highlight`가 꺼지며, 2일차는 표시가 없고, 버튼은 비활성, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 수령 순간, When 화면을 본다, Then 연출이 나타나지 않는다.
- Given 수령을 마침, When 비활성 버튼을 누른다, Then 골드가 늘지 않는다.
- Given 수령을 마침, When Play를 다시 시작해 같은 계정으로 창을 연다, Then 체크와 골드가 그대로다.
- Given 계정 A가 수령, When 계정 B로 로그인해 창을 연다, Then B는 처음 출석이다. A로 돌아오면 체크가 남아 있다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 처음 상태에서 수령 → 1칸, 오늘, 더 받을 수 없다 | 정상의 0칸 `TryClaim` 네 줄 |
| 다시 수령 → 거부되고 값이 그대로 | 예외의 `TryClaim` 세 줄 |
| `a@test.com` 저장 → 두 키의 값 | 정상의 `Save` 두 줄 |
| 같은 이메일로 불러오면 같은 값 | 정상의 `Load` |
| `ar-SA`에서 `yyyy-MM-dd`와 같은 날짜 | 경계의 `ar-SA` 두 줄 |
| A로 저장, B로 불러오면 처음 상태 | 경계의 이메일 A·B |
| 3칸·어제 → 수령 전 4일차 보상 | 정상의 `GetReward` |

완료 조건 밖에서 더한 것:

- 3칸에서 4칸, 6칸에서 7칸, 7칸에서 1칸: 이슈의 수령 규칙 `ClaimedCount % 7 + 1`이다.
- 마지막 수령이 내일, `today`가 14시 30분: 날짜 비교와 저장의 경계다.
- 날짜 없는 상태의 저장, `Save(null)`: 「실패하는 경우」의 저장소 줄이다.

## 자율 루프 STOP

- 단계: 완료 조건 검증(ac-verifier). EditMode 완료 조건 7개 중 충족 6, 부분 충족 1, 미충족 0.
- 이유: 「오늘 수령한 상태에서 다시 수령하면 거부되고 값이 그대로다」에서 거부와 `ClaimedCount` 유지는 확인하지만, 거부 뒤 `LastClaimDate`가 그대로인지 보는 테스트가 없다. 구현은 값을 바꾸기 전에 반환하므로 맞다.
- 더할 시나리오(제안): `- [ ] [예외] Attendance.TryClaim — 3칸이고 마지막 수령이 오늘이면 부른 뒤에도 LastClaimDate는 오늘이다 (이미 동작)`
- 여기까지: 시나리오 OK(21개), Red OK(20개 실패 + 이미 동작 1개), Green OK(EditMode 92/92, 테스트 파일 변경 없음).
- 남은 변경(커밋하지 않음): `Assets/01_Script/Outgame/Attendance/`의 코드 5개, `Assets/01_Script/Tests/Editor/Attendance/`의 테스트 3개, 이 문서.
- 이슈 3~5는 시작하지 않았다.

- 해결(사용자 승인): 위 시나리오의 테스트를 더해 EditMode 93/93 통과. 검증 단계부터 다시 돌린다.
