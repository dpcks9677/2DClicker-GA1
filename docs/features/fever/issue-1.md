# 이슈 1. 카피바라를 누르면 피버 게이지가 찬다 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

`Assets/01_Script/` 아래:

- `Outgame/Fever/4.Domain/`: `FeverSpec`, `FeverSpecSO`, `IReadOnlyFever`, `Fever`
- `Outgame/Fever/3.Manager/FeverManager`
- `UI/Fever/UI_FeverGauge`
- `Tests/Editor/Fever/FeverTests`

```csharp
// 피버 기획 값. 값 검사는 Fever를 만들 때 한다
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private double _durationSeconds;
    [SerializeField] private double _damageMultiplier;

    public int RequiredClicks { get; }
    public double DurationSeconds { get; }
    public double DamageMultiplier { get; }

    public FeverSpec(int requiredClicks, double durationSeconds, double damageMultiplier);
}

// 기획 값 에셋
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec;
    public FeverSpec Spec { get; }
}

// 피버를 읽기만 하는 약속
public interface IReadOnlyFever
{
    int ChargedCount { get; }
    float GaugeRatio { get; }      // 모은 클릭 / 필요한 클릭
    string PercentText { get; }    // 정수 계산으로 내림한 "3%"
}

// 모은 클릭 수와 충전 규칙
public class Fever : IReadOnlyFever
{
    public int ChargedCount { get; private set; }
    public float GaugeRatio { get; }
    public string PercentText { get; }

    public Fever(FeverSpec spec);
    public bool TryCharge();       // 한 번 채우고 true
}

// 피버 상태를 들고 있는 싱글톤
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specAsset;

    public event Action<IReadOnlyFever> OnFeverChanged;
    public IReadOnlyFever Fever { get; }

    protected override void OnAwake();
    public bool TryCharge();       // 채워졌으면 OnFeverChanged를 한 번 내고 true
}

// HUD의 피버 게이지 화면
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private TextMeshProUGUI _percentText;

    private void Start();          // 구독하고 현재 값으로 한 번 그린다
    private void OnDestroy();      // 구독 해제
    private void Refresh(IReadOnlyFever fever);
}
```

### 기존 변경

- `Ingame/Capybara/Capybara.cs` — `public void Hit(ClickInfo clickInfo)`의 선언은 그대로다. 골드와 연출 뒤에, `ClickType.Manual`이면 `FeverManager.Instance.TryCharge()`를 부른다. 대미지가 0 이하면 지금의 이른 반환 때문에 충전하지 않는다.

### Editor 연결

| 대상 | 할 일 |
| --- | --- |
| `Assets/07_Data/FeverSpec.asset` (`FeverSpecSO`) | 새로 만든다. `_requiredClicks` 30, `_durationSeconds` 10, `_damageMultiplier` 2 |
| `GameScene`의 `--- Manager ---` | 아래에 `FeverManager` 오브젝트를 만들고 `FeverManager`를 붙인다. `_specAsset`에 `FeverSpec.asset` |
| `Assets/02_Prefab/UI/UI_FeverGauge.prefab` | 루트에 `UI_FeverGauge`를 붙인다. `_fillImage`에 `Gauge/Fill`, `_percentText`에 `Gauge/Percent` |

`GameScene`의 `HUD` 아래에는 `UI_FeverGauge`가 이미 놓여 있고, `Banner`는 프리팹에서 꺼져 있다. `Banner`와 피버 `Fill` 그림 연결은 이슈 2다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Fever` 생성자 | 기획 값이 `null` | `ArgumentNullException` |
| `Fever` 생성자 | `RequiredClicks`가 0 이하 | `ArgumentOutOfRangeException` |
| `Fever` 생성자 | `DurationSeconds`가 0 이하·NaN·무한 | `ArgumentOutOfRangeException` |
| `Fever` 생성자 | `DamageMultiplier`가 1 이하·NaN·무한 | `ArgumentOutOfRangeException` |
| `FeverManager` 시작 | 에셋이 연결 안 됨 | `InvalidOperationException` |
| `FeverManager` 시작 | 에셋의 값이 틀림 | `Fever` 생성자의 예외가 그대로 난다 |
| `Capybara.Hit` | 씬에 `FeverManager`가 없음 | 손 클릭에서 예외가 난다(`prd.md` ADR-4) |

가득 찬 뒤의 `TryCharge`는 이 이슈에서 정하지 않는다(이슈 2).

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: 타입 이름, 계층, `OnFeverChanged`, `ChargedCount`·`GaugeRatio`·`PercentText`, 충전의 `true` 반환, 손 클릭만 충전.
- 추천해 정한 것:
  - `TryCharge`: `Upgrade.TryLevelUp`과 같은 이름 꼴이다.
  - `FeverSpec` 생성자: 테스트가 NaN·무한을 Unity 객체 없이 넣는다.
  - 시간·배수는 `double`(대미지와 같은 타입), `GaugeRatio`는 `float`(`fillAmount`와 같은 타입).
  - 계정 확인은 하지 않는다. 저장이 없고, 로그인 없는 실행은 `UpgradeManager`가 이미 `LoginScene`으로 보낸다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`

따로 적지 않은 기획 값은 필요 클릭 30, 시간 10, 배수 2다.

### 정상

- [x] [정상] `Fever.ChargedCount` — 새 피버면 0이다
- [x] [정상] `Fever.GaugeRatio` — 새 피버면 0이다
- [x] [정상] `Fever.PercentText` — 새 피버면 `0%`다
- [x] [정상] `Fever.TryCharge` — 새 피버에서 한 번 충전하면 `true`를 돌려준다
- [x] [정상] `Fever.ChargedCount` — 한 번 충전하면 1이다
- [x] [정상] `Fever.GaugeRatio` — 한 번 충전하면 1/30이다
- [x] [정상] `Fever.PercentText` — 한 번 충전하면 `3%`다
- [x] [정상] `Fever.PercentText` — 두 번 충전하면 `6%`다
- [x] [정상] `Fever.PercentText` — 세 번 충전하면 `10%`다

### 경계

- [x] [경계] `Fever.PercentText` — 29번 충전하면 `96%`다
- [x] [경계] `Fever` 생성자 — 필요 클릭이 1이면 예외 없이 만들어진다
- [x] [경계] `Fever` 생성자 — 시간이 0.1이면 예외 없이 만들어진다
- [x] [경계] `Fever` 생성자 — 배수가 1.1이면 예외 없이 만들어진다

### 예외

- [x] [예외] `Fever` 생성자 — 기획 값이 `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `Fever` 생성자 — 필요 클릭이 0이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 필요 클릭이 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 시간이 0이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 시간이 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 시간이 NaN이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 시간이 양의 무한대면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 배수가 1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 배수가 0.5면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 배수가 NaN이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Fever` 생성자 — 배수가 양의 무한대면 `ArgumentOutOfRangeException`을 던진다

### EditMode 시나리오를 만들지 않는 것

- `FeverManager`, `UI_FeverGauge`, `Capybara.Hit`: 싱글톤 MonoBehaviour와 화면이라 Play로 확인한다.
- `FeverSpec`, `FeverSpecSO`의 값 읽기: 규칙이 없다. `FeverSpec.asset`은 Editor 연결 때 만들고 Play에서 `3%`로 확인한다.

## Play로 확인 (시나리오 아님)

- Given `GameScene`이 시작됨, When 게이지를 본다, Then `0%`이고 `Banner`는 꺼져 있다.
- Given 0%, When 카피바라를 한 번, 두 번 누른다, Then `3%`, `6%`가 되고 `Fill`이 그만큼 찬다.
- Given 게이지가 3%, When 오리가 여러 번 때린다, Then 게이지는 그대로다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 새 피버 → `ChargedCount` 0, `GaugeRatio` 0, `0%` | 정상의 「새 피버면」 세 줄 |
| 한 번 충전 → `true`, 1, 1/30, `3%` | 정상의 「한 번 충전하면」 네 줄 |
| 두 번, 세 번, 29번 → `6%`, `10%`, `96%` | 정상의 두 번·세 번, 경계의 29번 |
| 기획 값 없음, 클릭 0 이하, 시간 0 이하·NaN·무한, 배수 1 이하·NaN·무한 → `ArgumentException` 계열 | 예외의 열한 줄 |

완료 조건 밖에서 더한 것:

- 필요 클릭 1, 시간 0.1, 배수 1.1의 생성 성공: 검사 경계의 허용 쪽이다. 충전은 하지 않는다.
