---
paths:
  - "Assets/01_Script/Ingame/**"
---

## 인게임 구조

클릭 한 번이 골드와 연출로 이어지는 흐름이다. 코드는 `Assets/01_Script/Ingame`에 둔다.

```
Clicker / AutoClicker ─ Hit(damage, position, ClickType) ─▶ Capybara
                                                              ├─ CurrencyManager.Add(골드 damage)
                                                              └─ FeedbackContainer.PlayAll(ClickInfo) ─▶ IFeedback들
```

- **입력 → 카피바라**: `Clicker`는 손을 뗀 위치의 콜라이더가 `Capybara`면 `UpgradeManager.ClickPower`로 `Hit`을 부른다(`ClickType.Manual`). `AutoClicker`는 간격마다 `UpgradeManager.AutoPower`로 `Hit`을 부른다(`ClickType.Auto`).
- **`Capybara.Hit`**: `ClickInfo`를 만들고 → `CurrencyManager.Add`로 골드를 올리고 → `FeedbackContainer.PlayAll`로 피드백을 재생한다. 연출 코드를 `Capybara`에 직접 넣지 않는다.
- **`ClickInfo`**: 대미지·맞은 위치·`ClickType`을 담은 읽기 전용 구조체. 피드백에는 이것 하나만 넘긴다.
- **피드백**: `IFeedback.Play(ClickInfo)`를 구현한 컴포넌트를 `Capybara` 자식에 붙이면 `FeedbackContainer`가 `Awake`에서 모아 한꺼번에 재생한다. 새 피드백은 `add-feedback` 스킬로 `Ingame/Feedback`에 추가하고, 기존 코드는 고치지 않는다.
  - 현재: `ScaleFeedback`, `FlashFeedback`, `SoundFeedback`, `CameraShakeFeedback`, `DamageFloaterFeedback`, `EffectFeedback`
- **아웃게임과의 경계**: 골드·파워 같은 저장 데이터는 인게임에 두지 않고 아웃게임 매니저(`CurrencyManager`, `UpgradeManager`)를 읽고 부르기만 한다. 그쪽 구조는 `.claude/rules/outgame.md`를 따른다.
- **오브젝트 생성·반납**: 자주 만들고 없애는 프리팹(`DamageFloater`, 파티클 이펙트)은 `Instantiate`·`Destroy` 대신 `Core/ObjectFactory`(`Create`, `Release`, LeanPool 사용)로 꺼내고 돌려보낸다.
- **트윈**: 연출은 DOTween을 쓰고, 재사용되는 오브젝트는 `OnDisable`이나 재생 직전에 이전 트윈을 끊는다.
