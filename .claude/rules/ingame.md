---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
---

# 인게임 구조

- 대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다. 입력을 받는 클래스(`Clicker`, `AutoClicker`)는 `ClickInfo`를 만들어 `Hit`에 넘기기만 하고, 골드를 직접 바꾸거나 연출을 직접 부르지 않는다.
- `ClickInfo`의 대미지는 `UpgradeManager`의 `ClickPower`와 `AutoPower`로 정한다. 인게임에서 파워를 따로 계산하지 않는다.
- 골드는 `Hit` 안에서 `CurrencyManager.Add`로만 올린다. 아웃게임을 쓰는 방법은 `.claude/rules/outgame.md`를 따른다.
- 새 연출을 추가할 때는 `IFeedback` 구현 컴포넌트를 더하고 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않는다. 순서는 `add-feedback` Skill을 따른다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
- 누름을 받는 클래스(`Clicker`)는 누른 자리에 UI가 있으면 때리지 않는다.
