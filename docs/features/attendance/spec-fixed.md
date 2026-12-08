# 출석체크 기능 확정 정의서

[spec-original.md](spec-original.md)를 바탕으로 인터뷰에서 확정한 규칙이다. **[추천 확정]**은 추천대로 맡긴 항목이고, 표시가 없는 항목은 교안의 답으로 직접 정한 것이다. 1~6장은 확정한 규칙이다. 8~10장(구조, 테스트, 완료 기준)은 제안 초안이며, 12장 「기술 결정 TODO」를 PRD와 ADR로 정한 뒤 확정한다.

## 1. 개요

- 하루에 한 번 출석하면 보상을 받는다. 7칸이 한 바퀴이고 반복된다.
- HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열리고 `CloseButton`으로 닫는다. **[추천 확정]** 로그인 직후 자동으로 열지 않는다.

## 2. 출석 규칙

| 항목 | 내용 |
| --- | --- |
| 하루의 기준 | 기기 시계의 날짜. 자정에 바뀐다. |
| 시계 조작 | 이번에는 막지 않는다. 나중에 서버가 날짜를 판정하게 바꾼다. |
| 받을 수 있는가 | 마지막 수령 날짜가 없거나 오늘과 다르면 받을 수 있다. |
| 빠진 날 | 1일차로 돌아가지 않는다. 하루가 지나면 그다음 칸을 받는다. |
| 7일차 이후 | 7일차를 받은 날에는 7칸 모두 체크다. 그다음 출석은 1일차의 새 바퀴다. |

저장하는 상태는 둘이다.

- `ClaimedCount`: 이번 바퀴에서 받은 칸 수(0~7)
- `LastClaimDate`: 마지막 수령 날짜(시각 없음). 한 번도 안 받았으면 없다.

계산하는 값:

- 오늘 받았는가: `LastClaimDate == 오늘`
- 오늘 받을 칸: 아직 안 받았으면 `ClaimedCount % 7 + 1`, 받았으면 없다.
- 체크할 칸 수: 오늘 안 받았고 `ClaimedCount == 7`이면 0, 그 밖에는 `ClaimedCount`
- 수령하면 `ClaimedCount = ClaimedCount % 7 + 1`, `LastClaimDate = 오늘`

## 3. 보상

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 골드 100 | 골드 100 | 젬 5 | 골드 100 | 골드 100 | 젬 5 | 젬 100 |

- 7일차만 크게 주는 이유(기획 의도): 7일을 다 채우면 젬 업그레이드를 한 번에 여러 단계 살 수 있게 한다.
- 값은 코드에 박지 않고 `Assets/07_Data/AttendanceRewardTable.asset`(ScriptableObject)에 둔다.
- **[추천 확정]** 항목이 7개가 아니거나, 수량이 0 이하이거나, 종류가 골드·젬이 아니면 시작할 때 예외로 알린다.
- 지급은 `CurrencyManager.Add`로만 한다.
- **수령 순서:** 받을 수 있는지 확인 → 오늘 칸의 보상을 읽어 둔다 → 출석을 기록·저장한다 → 읽어 둔 보상을 지급한다. 기록 뒤에 보상을 읽으면 다음 칸의 보상이 나간다.

## 4. 저장

- 다른 재화 저장소처럼 계정(이메일)마다 `PlayerPrefs`에 저장한다.
- **[추천 확정]** 키: `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, `InvariantCulture`). 두 값을 모두 쓴 뒤 `PlayerPrefs.Save()`를 한 번 부른다.
- **[추천 확정]** 다음 중 하나면 깨진 것으로 보고 예외 없이 둘 다 기본값(0칸, 날짜 없음)으로 돌린다.
  - 칸 수가 정수가 아니거나 0~7 밖이다.
  - 날짜를 읽지 못한다.
  - 0칸인데 날짜가 있거나, 1칸 이상인데 날짜가 없다.
- 수령할 때만 저장한다.
- 서버 저장으로 옮길 때는 저장소 구현만 바꾼다.

## 5. 화면

프리팹은 받은 그대로 쓰고, 코드로 UI를 만들지 않는다.

### 칸 상태

`Slot1`~`Slot6`은 `Window/Days` 아래에, `Slot7`은 `Window` 바로 아래에 있다. 칸마다 `Highlight`와 `Check` 두 오브젝트만 켜고 끈다(배경과 아이콘은 그 자식이라 함께 바뀐다).

| 상태 | `Highlight` | `Check` |
| --- | --- | --- |
| 받음 | 끔 | 켬 |
| 오늘 받을 칸 | 켬 | 끔 |
| 아직 못 받음 | 끔 | 끔 |

### 버튼, 문구, 빨간 점

| 상태 | `ClaimButton` | `MessageText` | HUD `RedDot` |
| --- | --- | --- | --- |
| 받을 수 있음 | 활성 | 「오늘 출석 보상을 받으세요.」 | 켬 |
| 오늘 받음 | 비활성 | 「오늘 보상을 받았어요. 내일 또 오세요!」 | 끔 |

### 칸의 글

- `Day` 글에 일차와 보상이 함께 들어 있다(예: `7일차\n+100 젬`). 데이터 에셋의 값으로 덮어쓴다. 프리팹의 7일차 글 「+5 젬」은 확정 값과 다르다.

### 갱신

- 화면은 출석 변경 이벤트를 `Start`에서 구독하고 `OnDestroy`에서 해제한다. `Update`에서 값을 읽지 않는다.
- 출석 창은 닫아 둔 사이 날짜가 바뀔 수 있으므로, 이벤트와 별도로 **열릴 때마다** 현재 값으로 다시 그린다.
- 앱이 앞으로 돌아올 때 날짜를 다시 판정하고, 받을 수 있는지가 달라졌으면 변경 이벤트를 한 번 낸다.
- 수령하면 체크, 버튼, 문구, 빨간 점이 변경 이벤트 한 번으로 함께 바뀐다.
- 팝업은 꺼진 채 시작하므로, 빨간 점과 창 열기는 항상 켜져 있는 HUD 쪽이 맡는다.

### 이번에 넣지 않는 것

- 수령 연출(`Confetti`, `Sparkle`, `FxSparkle`, `FxGlow`, `FxRays`)은 켜지 않는다. 프리팹에서 기본으로 켜져 있으므로 코드가 꺼 둔다(`Sparkle`은 `Highlight`의 자식이라 따로 끈다).
- 자동 열기, 시계 조작 방어, 서버 저장, 빠진 날 표시.

## 6. 엣지 케이스 **[추천 확정]**

| 상황 | 처리 |
| --- | --- |
| 창을 연 채 자정을 넘김 | 감시하지 않는다. 다시 열면 맞고, 수령을 누르면 오늘 날짜로 다시 판정한다. |
| 수령 도중 앱 종료 | 기록이 먼저라 중복 지급은 없다. 그 틈에 끊기면 보상만 잃을 수 있다. |
| 로그인한 계정 없음 | 다른 Manager처럼 경고를 남기고 `LoginScene`을 연다. 저장하지 않고 기본 상태를 든다. |
| 기기 시계를 과거로 돌림 | 막지 않는다. 날짜가 다르면 받을 수 있다. |
| 계정이 바뀜 | 이메일마다 키가 달라 따로 진행한다. `GameScene`이 열릴 때 불러온다. |
| 저장값이 깨짐 | 4장대로 기본값(처음 출석)으로 돌아간다. |
| 7일차를 받은 날 | 7칸 모두 체크, 버튼 비활성, 「오늘 보상을 받았어요. 내일 또 오세요!」 |

## 7. 용어

| 말 | 이름 |
| --- | --- |
| 출석 | Attendance, AttendanceManager |
| 받은 칸 수 | ClaimedCount |
| 마지막 수령 날짜 | LastClaimDate |
| 보상 수령 | Claim |
| 출석 보상 표 | AttendanceRewardTableSO |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |

## 8. 구조 (초안)

`.claude/rules/outgame.md`의 다섯 계층을 따른다.

```
Assets/01_Script/Outgame/Attendance/
  2.UseCase/     ClaimAttendanceUseCase
  3.Manager/     AttendanceManager
  4.Domain/      Attendance, IReadOnlyAttendance, IAttendanceRepository,
                 IDateProvider, DeviceDateProvider, AttendanceRewardTableSO
  5.Repository/  PlayerPrefsAttendanceRepository
Assets/01_Script/UI/Attendance/
                 UI_AttendancePopup, UI_AttendanceButton
Assets/07_Data/AttendanceRewardTable.asset
```

- 참조 방향: UI → UseCase → Manager → Domain. 화면은 값 읽기와 이벤트 구독만 Manager를 바로 쓰고 `IReadOnlyAttendance`로 받는다.
- 출석 기록과 보상 지급은 `ClaimAttendanceUseCase`가 3장의 수령 순서대로 엮는다.
- 날짜는 `IDateProvider` 한 곳에서만 읽는다. Unity 6에는 `DateOnly`가 없어 `DateTime`의 날짜 부분을 쓴다.
- Hierarchy: `AttendanceManager`는 `--- Manager ---` 아래에 `DontDestroyOnLoad` 없이 둔다. 팝업은 `HUD`의 자식으로 꺼 둔 채 이미 놓았다.

## 9. 테스트 (초안, `Assets/01_Script/Tests/Editor`)

- 처음에는 받을 수 있고 오늘 칸이 1이다.
- 수령한 날에는 다시 받을 수 없고 칸 수가 1이다. 다음 날에는 오늘 칸이 2다.
- 하루를 걸러도 그다음 칸이 열린다.
- 7일차를 받은 날은 체크 7칸이고 받을 수 없다. 다음 날은 체크 0칸, 오늘 칸 1이며 수령하면 칸 수가 1이다.
- 자정 직전과 직후의 날짜 경계.
- 지급되는 보상은 수령 전 오늘 칸의 보상이다(3일차에는 젬 5).
- 보상 표 검사: 7개가 아님, 수량 0 이하, 골드·젬이 아닌 종류.
- 저장 키와 날짜 형식의 왕복, 깨진 값(범위 밖, 날짜 읽기 실패, 칸 수와 날짜 불일치)의 기본값 복원.
- 앱 복귀 때 받을 수 있는지가 달라지면 변경 이벤트가 한 번 난다.

## 10. 완료 기준 (초안)

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- EditMode 테스트가 모두 통과한다.
- 세로 화면(1080×2400)에서 칸 상태, 버튼, 문구, 빨간 점을 확인한다.

## 11. 구현 때 확인할 것

- 칸의 `Amount` 글은 일곱 칸 모두 「100」인데 화면에 따로 보이지 않는다. 쓰는 자리인지 확인한다.
- 칸의 `Coin` 그림은 프리팹에 골드·젬이 확정 값과 같은 순서로 들어 있다. 표의 종류가 바뀔 때 그림도 바꿀지 정한다.
- `ClaimButton`, `CloseButton`, `AttendanceButton`에는 Inspector 연결이 없으므로 코드에서 연결한다.

## 12. 기술 결정 TODO

아래 추천은 PRD와 ADR에서 검토할 출발점이며 확정이 아니다.

| # | 결정할 것 | 추천과 이유 |
| --- | --- | --- |
| T1 | 오늘 날짜를 알려 주는 코드를 어느 계층에 두고 누가 만드는가 | `4.Domain`에 약속과 기기 시계 구현을 두고 Manager가 `OnAwake`에서 만든다. 순수 .NET 코드이고 서버 판정으로 바꿀 때 이것만 갈아 끼운다. |
| T2 | 보상 표 검사를 어디에 두는가 | 표(Domain)의 검사 메서드에 두고 Manager가 시작할 때 부른다. EditMode 테스트가 가능하다. |
| T3 | 계산하는 값을 누가 화면에 주는가 | Manager. 화면이 날짜 출처를 몰라도 된다. |
| T4 | 엔티티가 오늘 날짜를 어떻게 받는가 | 메서드 인자. 테스트에서 날짜 값만 넘기면 된다. |
| T5 | 앱 복귀를 누가 감지하는가 | Manager. 이벤트가 한 곳에서 한 번 나간다. |
| T6 | 파일·클래스 구성(UseCase, Manager, 엔티티, 저장소, 화면 둘)과 씬 배치 | T1~T5를 정한 뒤 8장 초안을 확정한다. |
| T7 | 기본으로 켜져 있는 연출 오브젝트를 누가 끄는가 | 화면 코드가 시작할 때 끈다. 프리팹 파일은 받은 그대로 둔다. |
| T8 | 범위의 「게임 서버 저장」과 이번 로컬 저장의 관계 | 이번에는 로컬로 두고 서버 전환은 별도 작업으로 적는다. |
| T9 | 「Manager끼리 부르지 않는다」는 규칙과, 기존 Manager가 `AccountManager`에서 이메일을 읽는 코드가 어긋난다 | 규칙 문서에 「로그인 계정 읽기」를 예외로 적는다. 기존 코드를 바꾸지 않아도 된다. |
