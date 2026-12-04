---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 맞았을 때 재생하는 새 연출을 더해 달라는 요청에 쓴다.
---

# add-feedback

`IFeedback`을 구현하는 새 피드백 컴포넌트 `<이름>Feedback.cs` 하나를 `Assets/01_Script/Ingame/Feedback/`에 만든다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`, `FeedbackContainer.cs`
- 같은 폴더의 기존 피드백(`ScaleFeedback.cs`, `FlashFeedback.cs` 등)

## 작업 순서

1. `IFeedback.PlayFeedback`의 매개변수를 확인하고, 새 연출에 필요한 참조와 조절값을 정리한다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `CurrencyManager`, `UpgradeManager`나 기존 피드백을 바꿔야 하면 파일을 만들기 전에 멈추고 이유를 알린다.
3. `Assets/01_Script/Ingame/Feedback/`에 `<이름>Feedback.cs` 하나만 만든다.
4. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 서식 검사를 돌린다. Unity CLI가 연결돼 있으면 다시 컴파일해 Console을 확인한다. 연결이 없으면 컴파일 미확인으로 보고한다.

## 구현 규칙

- `PlayFeedback`은 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백, `Capybara`, `CurrencyManager`, `UpgradeManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 두고, 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 끊고 기준값에서 시작한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다.
- 씬과 프리팹은 건드리지 않는다.

## 보고할 것

- 새 파일과 기존 파일 변경 여부
- 서식 검사 결과와 Console 확인 여부
- 붙일 오브젝트, 연결할 칸, Play에서 볼 동작
