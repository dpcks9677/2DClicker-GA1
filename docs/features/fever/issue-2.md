# 이슈 2. 30번 채우면 피버가 시작되어 대미지가 두 배가 된다 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 2, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다. 테스트는 이슈 1의 `Tests/Editor/Fever/FeverTests.cs`에 더한다.

### 기존 변경

`Assets/01_Script/` 아래. 적지 않은 멤버는 이슈 1 그대로다.

- `Outgame/Fever/4.Domain/IReadOnlyFever.cs`, `Fever.cs` — 피버 시작과 피버 중 상태를 더한다.
- `UI/Fever/UI_FeverGauge.cs` — `Fill` 그림 교체와 배너 켜고 끄기를 더한다.
- `Ingame/Capybara/Capybara.cs` — 배수를 곱한다. 클래스 주석에 피버를 더한다.

```csharp
public interface IReadOnlyFever
{
    // 더하는 것
    bool IsActive { get; }              // 피버 중인지
    double RemainingSeconds { get; }    // 피버 남은 시간. 피버가 아니면 0
    double DamageMultiplier { get; }    // 피버 중이면 기획 값의 배수, 아니면 1
}

public class Fever : IReadOnlyFever
{
    // 더하는 것
    public bool IsActive { get; private set; }
    public double RemainingSeconds { get; private set; }
    public double DamageMultiplier { get; }

    // 선언은 그대로, 뜻이 바뀌는 것
    public float GaugeRatio { get; }    // 피버가 시작될 때 1
    public string PercentText { get; }  // 피버 중이면 "MAX!"
    public bool TryCharge();            // 필요 클릭에 닿으면 바로 피버를 시작하고 true, 피버 중이면 false
}

public class UI_FeverGauge : MonoBehaviour
{
    // 더하는 것
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;
    [SerializeField] private GameObject _banner;

    // 선언은 그대로. IsActive에 따라 Fill 그림과 배너도 바꾼다
    private void Refresh(IReadOnlyFever fever);
}
```

- Manager: `FeverManager`는 바꾸지 않는다. `TryCharge`가 `true`일 때만 `OnFeverChanged`를 내므로, 30번째 충전은 알리고 피버 중 클릭은 알리지 않는다.
- 인게임: `Capybara.Hit(ClickInfo)`의 선언은 그대로다. 처리 순서는 아래와 같다.
  1. 대미지가 0 이하면 끝낸다(지금 그대로).
  2. `FeverManager.Instance.Fever.DamageMultiplier`를 읽는다.
  3. 대미지에 배수를 곱하고 위치와 종류는 같은 새 `ClickInfo`를 만든다.
  4. 새 `ClickInfo`의 대미지로 골드를 올린다.
  5. 새 `ClickInfo`로 연출을 재생한다.
  6. `ClickType.Manual`이면 `FeverManager.Instance.TryCharge()`를 부른다.

  배수를 충전보다 먼저 읽으므로 30번째 클릭은 평소 대미지다.
- `Capybara` 클래스 주석: 지금 주석에 피버가 없다. 피버 중에는 대미지에 배수를 곱하고, 손 클릭은 피버 게이지를 채운다는 내용을 맞춰 적는다.

이 이슈까지는 시작한 피버가 끝나지 않는다. 시간이 흐르는 것과 끝은 이슈 3이다.

### Editor 연결

| 대상 | 할 일 |
| --- | --- |
| `Assets/02_Prefab/UI/UI_FeverGauge.prefab`의 `UI_FeverGauge` | `_normalFillSprite`에 `Assets/03_Sprite/UI/Main/Main_FeverGaugeFill.png` |
| 같은 컴포넌트 | `_feverFillSprite`에 `Assets/03_Sprite/UI/Main/FeverGaugeFill_Fever.png` |
| 같은 컴포넌트 | `_banner`에 루트의 자식 `Banner`(꺼진 채로 둔다) |

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Fever.TryCharge` | 피버 중 | `false`를 돌려주고 상태는 그대로다 |
| `Capybara.Hit` | 대미지가 0 이하 | 아무 일도 하지 않는다. 게이지도 차지 않는다 |
| `Capybara.Hit` | 씬에 `FeverManager`가 없음 | 손 클릭과 오리 공격 모두 골드를 올리기 전에 예외가 난다(`prd.md` ADR-4) |
| `UI_FeverGauge` | 새 참조 칸이 비어 있음 | 따로 검사하지 않는다. Editor 연결과 Play로 확인한다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: `IsActive`, `RemainingSeconds`, `DamageMultiplier`, `MAX!`, 피버 중 충전의 `false`, 배수를 충전보다 먼저 읽어 곱하기, `Fill` 그림 교체와 배너.
- 추천해 정한 것:
  - `RemainingSeconds`는 `double`(`DurationSeconds`와 같은 타입), `DamageMultiplier`도 `double`(대미지와 같은 타입).
  - UI 참조 이름 `_normalFillSprite`, `_feverFillSprite`, `_banner`.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`

따로 적지 않은 기획 값은 필요 클릭 30, 시간 10, 배수 2다.

### 정상

- [x] [정상] `Fever.TryCharge` — 29번 충전한 뒤 한 번 더 충전하면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Fever.IsActive` — 30번 충전하면 `true`다
- [x] [정상] `Fever.DamageMultiplier` — 30번 충전하면 2다
- [x] [정상] `Fever.PercentText` — 30번 충전하면 `MAX!`다
- [x] [정상] `Fever.GaugeRatio` — 30번 충전하면 1이다 (이미 동작)
- [x] [정상] `Fever.RemainingSeconds` — 30번 충전하면 10이다

### 경계

- [x] [경계] `Fever.IsActive` — 29번 충전하면 `false`다
- [x] [경계] `Fever.DamageMultiplier` — 29번 충전하면 1이다
- [x] [경계] `Fever.RemainingSeconds` — 29번 충전하면 0이다
- [x] [경계] `Fever.DamageMultiplier` — 배수가 3인 기획 값으로 30번 충전하면 3이다
- [x] [경계] `Fever.RemainingSeconds` — 시간이 5인 기획 값으로 30번 충전하면 5다

### 예외

- [x] [예외] `Fever.TryCharge` — 피버 중에 충전하면 `false`를 돌려준다
- [x] [예외] `Fever.ChargedCount` — 피버 중에 충전해도 충전 전 값 그대로다
- [x] [예외] `Fever.RemainingSeconds` — 피버 중에 충전해도 10 그대로다
- [x] [예외] `Fever.PercentText` — 피버 중에 충전해도 `MAX!` 그대로다

### EditMode 시나리오를 만들지 않는 것

- `UI_FeverGauge`, `Capybara.Hit`: 화면과 싱글톤 MonoBehaviour라 Play로 확인한다.

## Play로 확인 (시나리오 아님)

- Given 29번 누름, When 30번째를 누른다, Then 이 클릭의 숫자와 골드는 평소대로이고, `Fill`이 피버 그림으로 바뀌며 `MAX!`와 `FEVER MODE` 배너가 보인다.
- Given 피버 중, When 카피바라를 누르거나 오리가 때린다, Then 숫자와 늘어나는 골드가 평소의 두 배다.
- Given 배너가 켜짐, When 카피바라를 누른다, Then 배너가 클릭을 막지 않는다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 29번 충전 → `IsActive` `false`, `DamageMultiplier` 1 | 경계의 29번 `IsActive`, `DamageMultiplier` 두 줄 |
| 한 번 더 충전 → `true`, `IsActive` `true`, 2, `MAX!`, `GaugeRatio` 1, `RemainingSeconds` 10 | 정상의 여섯 줄 |
| 피버 중 충전 → `false`, `ChargedCount`·`RemainingSeconds`·`PercentText` 그대로 | 예외의 네 줄 |

완료 조건 밖에서 더한 것:

- 29번 충전의 `RemainingSeconds` 0: 시그니처의 「피버가 아니면 0」이다.
- 배수 3, 시간 5: 값을 코드에 박지 않고 기획 값을 쓰는지 확인한다.
