# 이슈 4. `RedDot`과 앱 복귀 갱신 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 4, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

이 이슈의 코드는 뒤의 화면 연결 작업에서 만든다.

### 새 파일

없다.

### 기존 변경

선언을 더한다. 있는 멤버의 선언은 그대로다.

```csharp
// Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 구독자가 마지막으로 알고 있는 「받을 수 있는가」.
    private bool _wasClaimable;

    // 앱이 앞으로 돌아오면 다시 판정하고, _wasClaimable과 다를 때만 값을 바꾸고 OnAttendanceChanged를 한 번 낸다.
    private void OnApplicationFocus(bool hasFocus);
}

// Assets/01_Script/UI/Attendance/UI_AttendanceButton
public class UI_AttendanceButton : MonoBehaviour
{
    // HUD의 AttendanceButton 아래 RedDot.
    [SerializeField] private GameObject _redDot;

    // 지금 있는 버튼 연결에 더해, OnAttendanceChanged를 구독하고 현재 값으로 한 번 그린다.
    private void Start();

    // OnAttendanceChanged 구독을 해제한다.
    private void OnDestroy();

    private void OnAttendanceChanged(IReadOnlyAttendance attendance);

    // 받을 수 있으면 _redDot을 켜고, 아니면 끈다.
    private void Refresh();
}
```

있는 메서드에 더하는 동작:

- `AttendanceManager.OnAwake`: 상태를 정한 뒤 `_wasClaimable`을 현재 `CanClaim`으로 맞춘다. 로그인 계정이 없어 일찍 끝나는 갈래도 같다.
- `AttendanceManager.TryClaim`: 수령에 성공하면 `_wasClaimable`을 `false`로 둔 뒤 이벤트를 낸다. 날짜를 다시 읽지 않는다(ADR-4). 이 갱신이 없으면 수령한 다음 날 돌아와도 값이 같다고 판정해 `RedDot`이 켜지지 않는다.

바꾸지 않는 것:

- `UI_AttendancePopup`: 이미 `OnAttendanceChanged`를 구독해 다시 그리므로 열린 창은 따라온다.
- `4.Domain`, `2.UseCase`, `5.Repository`.

Editor 연결: `GameScene`의 `UI_AttendanceButton._redDot`에 `RedDot`을 넣는다. `RedDot`은 프리팹에 꺼진 채 저장돼 있다.

선행 조건: `UI_AttendancePopup`의 `ClaimButton`은 아직 `Execute`에 연결돼 있지 않다(이슈 2의 화면 연결). 수령이 든 Play 확인은 그 연결 뒤에 한다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `AttendanceManager.OnApplicationFocus` | `hasFocus`가 `false` | 아무 일도 하지 않는다 |
| `AttendanceManager.OnApplicationFocus` | 출석 상태가 없음(`OnAwake`가 예외로 끝났거나 부르지 않음) | 아무 일도 하지 않는다 |
| `AttendanceManager.OnApplicationFocus` | `CanClaim`이 `_wasClaimable`과 같음(같은 날 복귀, 시작할 때, 에디터 포커스) | 아무 일도 하지 않는다 |
| `AttendanceManager.TryClaim` | 오늘 이미 받음 | `false`, `_wasClaimable` 그대로, 저장과 이벤트 없음 |
| `UI_AttendanceButton.OnDestroy` | `AttendanceManager.Instance`가 `null` | 해제하지 않고 끝낸다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: `OnApplicationFocus`로 감지, 판정이 달라졌을 때만 이벤트 한 번, `RedDot`은 `UI_AttendanceButton`이 맡는다.
- 추천해 정한 것: 기억하는 값의 이름은 `_wasClaimable`이다.
- 추천해 정한 것: 출석 상태가 없으면 복귀 처리는 아무 일도 하지 않는다. `OnAwake`가 예외로 끝난 뒤 포커스 호출에서 오류가 겹치지 않게 한다.
- 추천해 정한 것: `RedDot`은 `SetActive`로 켜고 끄므로 `GameObject`로 받는다(창의 `Highlight`, `Check`와 같은 방식).
- 추천해 정한 것: `Refresh`는 `AttendanceManager.Instance.CanClaim`을 읽는다. 버튼 활성이 아니라 값 표시라 `outgame.md`의 읽기 예외를 따른다.

## 테스트 시나리오

EditMode로 확인할 완료 조건 없음

앱 복귀와 `RedDot`은 MonoBehaviour 콜백과 화면이라 Play로 확인한다(ADR-5). 날짜별 판정은 이슈 1·3의 테스트가 다룬다.

## Play로 확인 (시나리오 아님)

- Given 오늘 안 받은 계정, When `GameScene`이 시작된다, Then `RedDot`이 켜져 있다.
- Given 켜진 `RedDot`, When 수령한다, Then 꺼진다.
- Given 수령을 마침, When 날짜를 다음 날로 바꾸고 다른 창에 갔다 돌아온다, Then `RedDot`이 한 번 켜진다.
- Given 수령을 마치고 창이 열림, When 날짜를 바꾸고 돌아온다, Then 창의 오늘 칸, 버튼, 문구가 `RedDot`과 함께 바뀐다.
- Given 같은 날, When 포커스를 잃었다 돌아온다, Then 아무 변화가 없다.
- Given Play 시작과 Game 뷰 포커스 변화, When 지켜본다, Then 불필요한 갱신이나 오류가 없다.
- Given 세로 화면, When HUD를 본다, Then `RedDot`이 잘리지 않는다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 없음 | 없음 |

완료 조건 밖에서 더한 것: 없다.
