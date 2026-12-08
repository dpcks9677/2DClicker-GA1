# 이슈 3. 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 3, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다. 테스트는 이슈 1의 `Tests/Editor/Fever/FeverTests.cs`에 더한다.

### 기존 변경

`Assets/01_Script/` 아래. 적지 않은 멤버는 이슈 1·2 그대로다.

- `Outgame/Fever/4.Domain/Fever.cs` — 시간 흐름과 피버 끝을 더한다.
- `Outgame/Fever/4.Domain/IReadOnlyFever.cs` — 멤버는 그대로다. `GaugeRatio` 주석에 피버 중의 뜻을 더한다.
- `Outgame/Fever/3.Manager/FeverManager.cs` — 매 프레임 시간을 흘린다. `OnFeverChanged` 주석에 시간 흐름을 더한다.

```csharp
public class Fever : IReadOnlyFever
{
    // 더하는 것
    public bool Tick(double deltaSeconds);  // 피버 남은 시간을 줄이고 true. 0 이하가 되면 피버를 끝낸다

    // 선언은 그대로, 뜻이 바뀌는 것
    public float GaugeRatio { get; }        // 피버 중이면 남은 시간 / 피버 시간, 아니면 모은 클릭 / 필요한 클릭
}

public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 더하는 것
    private void Update();                  // Tick(Time.deltaTime)이 true면 OnFeverChanged를 한 번 낸다
}
```

- 피버가 끝나면 `IsActive`는 `false`, `RemainingSeconds`와 `ChargedCount`는 0이다. 10초를 넘겨 흘러도 `RemainingSeconds`는 음수가 아니라 0이다.
- `Tick`은 상태를 바꾸므로 `IReadOnlyFever`에 넣지 않는다.
- UI: `UI_FeverGauge`는 바꾸지 않는다. 지금 `Refresh`가 `GaugeRatio`, `PercentText`, `IsActive`를 이미 그린다.
- 인게임: `Capybara`는 바꾸지 않는다. 피버가 끝나면 `DamageMultiplier`가 1이 된다.

### Editor 연결

없다. `FeverManager`, `UI_FeverGauge`, `FeverSpec.asset`은 이슈 1·2의 연결 그대로다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Fever.Tick` | 피버가 아님 | `false`를 돌려주고 상태는 그대로다 |
| `Fever.Tick` | 피버 중에 `deltaSeconds`가 0, 음수, NaN | `false`를 돌려주고 상태는 그대로다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: `Fever.Tick`, `FeverManager.Update`, `Tick`의 `true`·`false`, 남은 시간 비율의 게이지, 끝난 뒤의 값.
- 추천해 정한 것:
  - 매개변수 `double deltaSeconds`: `RemainingSeconds`와 같은 타입이고, 테스트가 시간을 직접 넣는다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`

따로 적지 않은 기획 값은 필요 클릭 30, 시간 10, 배수 2다. 「피버 중」은 30번 충전해 남은 시간이 10인 상태다.

### 정상

- [x] [정상] `Fever.Tick` — 피버 중에 4초가 흐르면 `true`를 돌려준다
- [x] [정상] `Fever.RemainingSeconds` — 피버 중에 4초가 흐르면 6이다
- [x] [정상] `Fever.GaugeRatio` — 피버 중에 4초가 흐르면 0.6이다
- [x] [정상] `Fever.IsActive` — 피버 중에 4초가 흐르면 `true`다
- [x] [정상] `Fever.TryCharge` — 10초가 흘러 피버가 끝난 뒤 한 번 충전하면 `true`를 돌려준다
- [x] [정상] `Fever.PercentText` — 10초가 흘러 피버가 끝난 뒤 한 번 충전하면 `3%`다

### 경계

- [x] [경계] `Fever.Tick` — 피버 중에 10초가 흐르면 `true`를 돌려준다
- [x] [경계] `Fever.IsActive` — 피버 중에 10초가 흐르면 `false`다
- [x] [경계] `Fever.RemainingSeconds` — 피버 중에 10초가 흐르면 0이다
- [x] [경계] `Fever.ChargedCount` — 피버 중에 10초가 흐르면 0이다
- [x] [경계] `Fever.PercentText` — 피버 중에 10초가 흐르면 `0%`다
- [x] [경계] `Fever.DamageMultiplier` — 피버 중에 10초가 흐르면 1이다
- [x] [경계] `Fever.GaugeRatio` — 피버 중에 10초가 흐르면 0이다
- [x] [경계] `Fever.Tick` — 피버 중에 11초가 흐르면 `true`를 돌려준다
- [x] [경계] `Fever.IsActive` — 피버 중에 11초가 흐르면 `false`다
- [x] [경계] `Fever.RemainingSeconds` — 피버 중에 11초가 흐르면 0이다
- [x] [경계] `Fever.ChargedCount` — 피버 중에 11초가 흐르면 0이다
- [x] [경계] `Fever.PercentText` — 피버 중에 11초가 흐르면 `0%`다
- [x] [경계] `Fever.DamageMultiplier` — 피버 중에 11초가 흐르면 1이다
- [x] [경계] `Fever.IsActive` — 피버 중에 9.9초가 흐르면 `true`다
- [x] [경계] `Fever.RemainingSeconds` — 피버 중에 4초가 두 번 흐르면 2다
- [x] [경계] `Fever.GaugeRatio` — 시간이 5인 기획 값의 피버 중에 4초가 흐르면 0.2다

### 예외

- [x] [예외] `Fever.Tick` — 3번 충전한 피버가 아닌 상태에서 4초가 흐르면 `false`를 돌려준다
- [x] [예외] `Fever.ChargedCount` — 3번 충전한 상태에서 4초가 흘러도 3이다
- [x] [예외] `Fever.GaugeRatio` — 3번 충전한 상태에서 4초가 흘러도 0.1이다
- [x] [예외] `Fever.PercentText` — 3번 충전한 상태에서 4초가 흘러도 `10%`다
- [x] [예외] `Fever.IsActive` — 3번 충전한 상태에서 4초가 흘러도 `false`다
- [x] [예외] `Fever.RemainingSeconds` — 3번 충전한 상태에서 4초가 흘러도 0이다
- [x] [예외] `Fever.DamageMultiplier` — 3번 충전한 상태에서 4초가 흘러도 1이다
- [x] [예외] `Fever.Tick` — 피버 중에 0초가 흐르면 `false`를 돌려준다
- [x] [예외] `Fever.RemainingSeconds` — 피버 중에 0초가 흘러도 10이다
- [x] [예외] `Fever.Tick` — 피버 중에 -1초가 흐르면 `false`를 돌려준다
- [x] [예외] `Fever.RemainingSeconds` — 피버 중에 -1초가 흘러도 10이다
- [x] [예외] `Fever.Tick` — 피버 중에 NaN초가 흐르면 `false`를 돌려준다
- [x] [예외] `Fever.RemainingSeconds` — 피버 중에 NaN초가 흘러도 10이다

### EditMode 시나리오를 만들지 않는 것

- `FeverManager.Update`, `UI_FeverGauge`: 싱글톤 MonoBehaviour와 화면이라 Play로 확인한다.

## Play로 확인 (시나리오 아님)

- Given 피버가 시작됨, When 지켜본다, Then 게이지가 10초 동안 줄어든다.
- Given 피버가 끝남, When 화면을 본다, Then `0%`, 일반 `Fill` 그림, 배너 꺼짐이고 숫자는 평소대로다.
- Given 피버가 끝남, When 한 번 누른다, Then `3%`가 된다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 피버 중 4초 → `true`, 6, 0.6, `IsActive` `true` | 정상의 「4초가 흐르면」 네 줄 |
| 10초 또는 넘겨 흐름 → `true`, `false`, 남은 시간 0, `ChargedCount` 0, `0%`, 배수 1 | 경계의 10초 여섯 줄, 11초 여섯 줄 |
| 끝난 뒤 한 번 충전 → `true`, `3%` | 정상의 「끝난 뒤」 두 줄 |
| 피버가 아닐 때 시간 흐름 → `false`, 아무것도 안 바뀜 | 예외의 「3번 충전」 일곱 줄 |
| 피버 중 0초, 음수, NaN → `false`, 남은 시간 그대로 | 예외의 0초·-1초·NaN초 여섯 줄 |

완료 조건 밖에서 더한 것:

- 10초 뒤 `GaugeRatio` 0: 끝난 뒤 게이지가 비는지 확인한다.
- 9.9초 뒤 `IsActive` `true`: 끝나는 경계의 반대쪽이다.
- 4초 두 번: `Update`가 나눠 부르므로 시간이 쌓여 줄어야 한다.
- 시간 5의 게이지 0.2: 피버 시간을 코드에 박지 않고 기획 값을 쓰는지 확인한다.
