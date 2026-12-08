# 피버 모드 이슈

## 원칙

- 이슈 하나는 화면에서 볼 수 있는 동작 하나다. 번호 순서로 만든다.
- 규칙은 `prd.md`를 따른다. 뒤 이슈의 동작은 앞 이슈에서 만들지 않고, 테스트하지도 않는다.

## 공통 완료 조건

- 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- EditMode 테스트가 모두 통과한다.
- 세로 화면(1080×2400)에서 확인한다.

## 순서

| # | 제목 | 보여 줄 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 카피바라를 누르면 피버 게이지가 찬다 | `3%`, `6%`… 오리는 안 채움 | 없음 |
| 2 | 30번 채우면 피버가 시작되어 대미지가 두 배가 된다 | 배너, `MAX!`, 두 배 | 1 |
| 3 | 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다 | 줄어드는 게이지, `0%` | 2 |

## 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

설명: 4.Domain(`FeverSpec`, `FeverSpecSO`, `IReadOnlyFever`, `Fever`의 충전), 3.Manager(`FeverManager`와 `OnFeverChanged`), UI(`UI_FeverGauge`), 인게임(`Capybara.Hit`에서 손 클릭만 충전). 기획 값 검사를 포함한다. 가득 찼을 때의 동작은 이슈 2가 정하므로 이 이슈의 테스트는 29번 충전까지만 다룬다.

Editor 작업: `Assets/07_Data/FeverSpec.asset`(30, 10, 2), `--- Manager ---` 아래 `FeverManager`, `UI_FeverGauge`에 스크립트와 참조 연결.

### 완료 조건 — EditMode

- Given 필요 클릭이 30인 새 피버, When 아무것도 하지 않는다, Then `ChargedCount`는 0, `GaugeRatio`는 0, `PercentText`는 `0%`다.
- Given 새 피버, When 한 번 충전한다, Then `true`를 돌려주고 `ChargedCount`는 1, `GaugeRatio`는 1/30, `PercentText`는 `3%`다.
- Given 새 피버, When 두 번, 세 번, 29번 충전한다, Then `PercentText`는 차례로 `6%`, `10%`, `96%`다.
- Given 기획 값이 없음, 클릭 수가 0 이하, 시간이 0 이하·NaN·무한, 배수가 1 이하·NaN·무한, When 피버를 만든다, Then `ArgumentException` 계열 예외를 던진다.

### 완료 조건 — Play로 확인

- Given `GameScene`이 시작됨, When 게이지를 본다, Then `0%`이고 `Banner`는 꺼져 있다.
- Given 0%, When 카피바라를 한 번, 두 번 누른다, Then `3%`, `6%`가 되고 `Fill`이 그만큼 찬다.
- Given 게이지가 3%, When 오리가 여러 번 때린다, Then 게이지는 그대로다.

## 이슈 2. 30번 채우면 피버가 시작되어 대미지가 두 배가 된다

설명: 4.Domain(`Fever`의 피버 시작, `IsActive`, `RemainingSeconds`, `DamageMultiplier`), 인게임(`Capybara.Hit`이 배수를 충전보다 먼저 읽어 곱함), UI(`Fill` 그림 교체, `MAX!`, 배너). 시간이 흐르는 것은 이슈 3이다.

Editor 작업: `UI_FeverGauge`의 일반·피버 `Fill` 그림과 `Banner` 연결.

### 완료 조건 — EditMode

- Given 29번 충전한 피버, When 상태를 본다, Then `IsActive`는 `false`, `DamageMultiplier`는 1이다.
- Given 29번 충전, When 한 번 더 충전한다, Then `true`를 돌려주고 `IsActive`는 `true`, `DamageMultiplier`는 2, `PercentText`는 `MAX!`, `GaugeRatio`는 1, `RemainingSeconds`는 10이다.
- Given 피버 중, When 충전한다, Then `false`를 돌려주고 `ChargedCount`, `RemainingSeconds`, `PercentText`는 그대로다.

### 완료 조건 — Play로 확인

- Given 29번 누름, When 30번째를 누른다, Then 이 클릭의 숫자와 골드는 평소대로이고, `Fill`이 피버 그림으로 바뀌며 `MAX!`와 `FEVER MODE` 배너가 보인다.
- Given 피버 중, When 카피바라를 누르거나 오리가 때린다, Then 숫자와 늘어나는 골드가 평소의 두 배다.
- Given 배너가 켜짐, When 카피바라를 누른다, Then 배너가 클릭을 막지 않는다.

## 이슈 3. 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다

설명: 4.Domain(`Fever.Tick`), 3.Manager(`FeverManager.Update`), UI는 이미 그리는 값이 바뀌는 것을 확인한다.

### 완료 조건 — EditMode

- Given 피버 중(10초), When 4초가 흐른다, Then `true`를 돌려주고 `RemainingSeconds`는 6, `GaugeRatio`는 0.6, `IsActive`는 `true`다.
- Given 피버 중, When 10초가 흐르거나 10초를 넘겨 흐른다, Then `true`를 돌려주고 `IsActive`는 `false`, `RemainingSeconds`와 `ChargedCount`는 0, `PercentText`는 `0%`, `DamageMultiplier`는 1이다.
- Given 피버가 끝남, When 한 번 충전한다, Then `true`를 돌려주고 `PercentText`는 `3%`다.
- Given 피버가 아님, When 시간이 흐른다, Then `false`를 돌려주고 아무것도 바뀌지 않는다.
- Given 피버 중, When 0초, 음수, NaN이 흐른다, Then `false`를 돌려주고 남은 시간은 그대로다.

### 완료 조건 — Play로 확인

- Given 피버가 시작됨, When 지켜본다, Then 게이지가 10초 동안 줄어든다.
- Given 피버가 끝남, When 화면을 본다, Then `0%`, 일반 `Fill` 그림, 배너 꺼짐이고 숫자는 평소대로다.
- Given 피버가 끝남, When 한 번 누른다, Then `3%`가 된다.
