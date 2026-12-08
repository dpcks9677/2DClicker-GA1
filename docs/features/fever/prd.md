# 피버 모드 PRD

**정의서([spec-fixed.md](spec-fixed.md))와 다르면 이 문서를 따른다.** 지금 다른 곳은 없다.

## 1. 개요

- 목적: 연달아 누르는 재미에 보상 구간을 넣는다.
- 진입: 없음. `HUD`의 `UI_FeverGauge`가 늘 보인다.
- 핵심 규칙: 손 클릭 30번이면 10초 동안 손과 오리의 대미지·골드가 두 배다. 피버 중 게이지는 남은 시간만큼 줄고, 끝나면 0에서 다시 모은다.
- 성공 기준: `spec-fixed.md` 10장.

## 2. 사용자 스토리

- 플레이어로서, 누를 때마다 게이지가 오르는 것을 보고 싶다.
- 플레이어로서, 게이지가 가득 차면 배너와 두 배 숫자로 피버를 알고 싶다.
- 플레이어로서, 줄어드는 게이지로 피버가 언제 끝나는지 알고 싶다.
- 기획자로서, 클릭 수·시간·배수를 코드 수정 없이 에셋에서 바꾸고 싶다.

## 3. 기술 결정 (ADR)

### ADR-1: 전체 구조

상태: 확정

- Context: 상태(모은 클릭, 피버 중, 남은 시간)와 규칙을 EditMode로 확인해야 한다.
- Decision: 엔티티형. `Fever`(상태와 규칙, `IReadOnlyFever`), `FeverSpec`(기획 값), `FeverSpecSO`(에셋), `FeverManager`, `UI_FeverGauge`.
- Alternatives: 값 객체형은 매 프레임 새 객체를 만든다. 서비스 통합형은 저장도 서버도 없는 기능에 약속이 하나 더 생긴다.
- Consequences:
  - 좋은 점: 업그레이드·출석과 같은 모양이고, 규칙 전체를 Unity 객체 없이 테스트한다.
  - 단점: 값 세 개짜리 기능에 파일이 여섯 개다.

### ADR-2: 계층

상태: 확정

- Context: `outgame.md`는 아웃게임을 오래 남는 상태로 정의하지만, 인게임에는 계층 규칙이 없다. 피버 상태는 남지 않는다.
- Decision: `Outgame/Fever`의 `4.Domain`과 `3.Manager`를 쓴다. UseCase(매니저 하나만 씀)와 Repository(저장 안 함)는 만들지 않는다. 인게임은 `FeverManager`로만 읽고 바꾼다.
- Alternatives: `Ingame/Fever`에 한 클래스로 두면 파일이 적지만 도메인 테스트와 Stop 훅의 대상에서 빠진다.
- Consequences:
  - 좋은 점: 도메인 테스트와 Stop 훅이 규칙을 지킨다.
  - 단점: 저장하지 않는 상태가 아웃게임 폴더에 있다.

### ADR-3: 시간 흐름

상태: 확정

- Context: 피버는 10초 뒤 끝나고, 게이지는 그동안 계속 줄어야 한다.
- Decision: `FeverManager.Update`가 `Fever.Tick(Time.deltaTime)`을 부르고, 바뀌었으면 `OnFeverChanged`를 낸다.
- Alternatives: 코루틴이나 DOTween 타이머는 남은 시간이 도메인 밖에 생긴다.
- Consequences:
  - 좋은 점: 시간 규칙을 초 단위 인자로 테스트한다.
  - 단점: 피버 중에는 이벤트가 매 프레임 난다.
  - 단점: 백그라운드에서는 시간이 멈춘다.

### ADR-4: 배수를 곱하는 곳

상태: 확정

- Context: 대미지는 모두 `Capybara.Hit`으로 들어온다(`ingame.md`).
- Decision: `Hit`이 배수를 먼저 읽고, 곱한 `ClickInfo`로 골드와 연출을 처리한 뒤, `ClickType.Manual`이면 충전한다.
- Alternatives: `Clicker`와 `AutoClicker`에서 곱하면 두 곳에 같은 코드가 생기고 「인게임에서 파워를 따로 계산하지 않는다」와 어긋난다.
- Consequences:
  - 좋은 점: 손과 오리가 한 곳에서 두 배가 되고, 30번째 클릭은 평소 대미지로 남는다.
  - 단점: `Capybara`가 `FeverManager`를 알게 되고, 씬에 매니저가 없으면 타격이 예외를 낸다.

## 4. Out of Scope

- 피버 상태 저장: 10초짜리 상태라 남길 이유가 없다.
- 시간이 지나면 게이지 감소: 정의서에 없다.
- 피버 업그레이드(시간·배수 늘리기): 업그레이드 5종 밖이다.
- 배너 애니메이션, 화면 효과: 프리팹의 켜고 끄기만 쓴다.
- 전용 효과음과 배경음: 에셋이 없다.
- 카피바라와 대미지 숫자의 색 변화: 숫자가 두 배인 것으로 충분하다.
- 남은 시간 숫자: 게이지가 대신한다.
- 피버 횟수 통계: 통계 화면은 만들지 않는다.

## 5. 용어

`spec-fixed.md` 7장을 따른다.
