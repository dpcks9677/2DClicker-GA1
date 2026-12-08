# 출석체크 PRD

**정의서([spec-fixed.md](spec-fixed.md))와 다르면 이 문서를 따른다.**

정의서와 다른 곳 (정의서는 고치지 않았다):

- 구조와 TODO: 정의서 8장 구조는 초안이고 12장은 TODO였다. 이 문서의 ADR-1~9가 대신한다.
- 테스트 폴더: 정의서 9장의 `Tests/Editor`는 기존 테스트처럼 도메인별인 `Tests/Editor/Attendance/`다(ADR-6).
- 앱 복귀 이벤트: 정의서 9장의 마지막 항목은 EditMode 테스트가 아니라 Play로 확인한다(ADR-5, ADR-6).
- 수령 순서: 정의서 9장의 「지급되는 보상은 수령 전 오늘 칸의 보상이다」 가운데 EditMode는 칸의 보상을 읽는 규칙만 확인한다. 순서는 UseCase가 싱글톤 Manager를 부르는 곳에 있어 Play로 확인한다(`issues.md` 이슈 3).
- 서버 전환: 정의서 2장과 4장의 「서버가 판정하게 바꾼다」「저장소 구현만 바꾼다」는 부족하다. 수령 UseCase도 서버 응답을 기다리게 바뀐다(ADR-8).
- 깨진 저장값: 정의서 4장의 기본값 복원에 더해 경고 로그 한 줄을 남긴다. 안내 화면은 넣지 않는다(4장).

규칙과 화면의 근거는 `spec-fixed.md`다.

## 1. 개요

- 목적: 하루에 한 번 출석하면 골드나 젬을 받는 7칸 출석체크를 넣는다. 7칸이 한 바퀴이고 반복된다.
- 진입: HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다. 자동으로 열지 않는다.
- 핵심 규칙(자세한 것은 정의서 2~6장):
  - 하루의 기준은 기기 시계의 날짜이고 자정에 바뀐다.
  - 빠진 날이 있어도 1일차로 돌아가지 않는다. 같은 날 두 번째 수령은 막는다.
  - 저장하는 상태는 `ClaimedCount`와 `LastClaimDate`뿐이다.
  - 보상은 `Assets/07_Data/AttendanceRewardTable.asset`에서 읽고 `CurrencyManager.Add`로 지급한다.
  - 계정(이메일)마다 `PlayerPrefs`에 저장한다.
- 성공 기준(정의서 10장):
  - 컴파일 오류가 없고 `dotnet format` 검사와 EditMode 테스트를 통과한다.
  - 세로 화면(1080×2400)에서 칸 상태 셋, 버튼, 문구, `RedDot`이 맞게 보인다.
  - 앱 복귀(ADR-5)는 Play에서 기기 날짜를 바꿔 확인한다. 날짜가 바뀐 채 돌아오면 `RedDot`과 열린 창이 한 번 갱신되고, 같은 날 돌아오거나 시작할 때, 에디터 포커스가 바뀔 때는 이벤트가 나지 않는다.

## 2. 사용자 스토리

- 플레이어로서, 출석 버튼을 눌러 오늘 받을 보상과 지금까지의 진행을 한눈에 보고 싶다.
- 플레이어로서, 오늘 안 받았으면 버튼 하나로 받고 재화가 바로 늘기를 원한다.
- 플레이어로서, 오늘 이미 받았으면 비활성 버튼과 「오늘 보상을 받았어요. 내일 또 오세요!」를 보고 싶다.
- 플레이어로서, 하루를 거르더라도 그다음 칸을 받고, 7일차를 받은 다음 날에는 새 바퀴가 시작되길 원한다.
- 플레이어로서, 받을 수 있을 때 `RedDot`으로 알고 싶다. 백그라운드에서 돌아왔을 때도 맞길 원한다.
- 플레이어로서, 껐다 켜거나 계정을 바꿔도 계정별 출석 기록이 유지되길 원한다.
- 기획자로서, 보상을 코드 수정 없이 데이터 에셋에서 바꾸고, 잘못된 값은 시작할 때 알고 싶다.
- 개발자로서, 날짜 판정을 한 곳에 모아 나중에 서버 판정으로 바꿀 때 고칠 곳을 줄이고 싶다.

## 3. 기술 결정 (ADR)

`spec-fixed.md` 12장의 T1~T9를 같은 번호의 ADR로 옮겼다. 전체 구조(ADR-6)를 고르자 ADR-3과 ADR-4가 정해졌고, ADR-8은 정의서에서 이미 정한 것이다. ADR-9만 일부가 남아 있다.

### ADR-1 (T1): 날짜 공급 구현의 계층과 생성 주체

상태: 확정

- Context: 날짜 판정은 `IDateProvider` 한 곳으로 모은다. 구현 `DeviceDateProvider`는 `DateTime.Today`를 읽는 짧은 코드이고 저장소가 아니다.
- Decision: `DeviceDateProvider`를 `IDateProvider` 옆 `4.Domain`에 두고, `AttendanceManager`가 `OnAwake`에서 만든 뒤 `IDateProvider` 타입으로만 쓴다. 규칙 문서에 예외를 더하지 않는다.
- Alternatives: `5.Repository`에 두는 안은 「Repository는 저장 방식만 안다」와 맞지 않는다. 규칙 문서에 예외를 더하는 안은 코드 한 줄 때문에 규칙을 바꾸게 된다.
- Consequences:
  - 좋은 점: 날짜 출처를 바꾸는 자리가 한 곳이고, 엔티티 테스트에는 이 클래스가 필요 없다(ADR-4).
  - 단점: Domain에 실행 시점에 따라 결과가 달라지는 코드가 들어간다.
  - 단점: 서버를 부르는 구현은 Domain에 둘 수 없어, 서버로 옮길 때 계층을 다시 정해야 한다(ADR-8).

### ADR-2 (T2): 보상 표 검사의 위치

상태: 확정

- Context: 항목 7개, 수량 0 초과, 종류 골드·젬이어야 하고 어기면 시작할 때 예외다. `UpgradeManager`는 표 검사를 Manager 안에서 해서 EditMode로 확인할 수 없다.
- Decision: 검사 규칙을 `AttendanceRewardTableSO`(`4.Domain`)에 두고, `AttendanceManager`가 시작할 때 불러 틀리면 예외를 던진다.
- Alternatives: Manager가 직접 검사하는 안은 `UpgradeManager`와 같은 모양이지만 EditMode로 테스트할 수 없다.
- Consequences:
  - 좋은 점: 검사 규칙을 EditMode로 확인한다.
  - 단점: 업그레이드와 출석의 검사 위치가 달라진다.
  - 단점: 테스트가 ScriptableObject 인스턴스를 만들고 값을 채워야 한다. 방법은 구현 때 정한다.

### ADR-3 (T3): 계산하는 값을 누가 주는가

상태: 확정 (ADR-6의 결과)

- Context: 오늘 받았는가, 오늘 받을 칸, 체크할 칸 수는 저장하지 않고 계산한다. `UpgradeManager.ClickPower`는 Manager가 읽을 때마다 계산해 준다.
- Decision: `AttendanceManager`가 자기 `IDateProvider`의 날짜로 계산해 읽기 전용으로 내어 준다. 칸 글에 쓸 보상 값도 Manager를 통해 읽는다. 화면과 UseCase는 날짜를 묻지 않는다.
- Alternatives: 화면이 `IDateProvider`를 직접 부르는 안은 날짜를 읽는 곳이 여러 군데로 늘어난다.
- Consequences:
  - 좋은 점: 화면이 날짜 출처를 모른다. 업그레이드와 읽는 방식이 같다.
  - 단점: 읽을 때마다 날짜를 다시 읽으므로 자정에 걸리면 한 화면 안에서 값이 어긋날 수 있다.
  - 단점: Manager의 읽기 멤버가 늘어난다.

### ADR-4 (T4): 엔티티가 오늘 날짜를 받는 방식

상태: 확정 (ADR-6의 결과)

- Context: `Upgrade` 엔티티는 시계나 저장소 같은 바깥 의존이 없다.
- Decision: `Attendance`의 규칙 메서드는 오늘 날짜를 인자로 받는다. 날짜 부분만 비교한다.
- Alternatives: 엔티티가 `IDateProvider`를 드는 안은 테스트마다 가짜 구현이 필요하고 `Upgrade`와 모양이 달라진다.
- Consequences:
  - 좋은 점: 테스트에 날짜 값만 넘기면 되고 자정 경계 확인이 쉽다.
  - 단점: 호출하는 쪽이 매번 날짜를 넘겨야 한다. Manager는 한 동작 안에서 날짜를 한 번만 읽는다.

### ADR-5 (T5): 앱 복귀 감지와 변경 이벤트

상태: 확정

- Context: 앱이 앞으로 돌아오면 날짜를 다시 판정해 `RedDot`과 열린 창을 함께 갱신해야 한다(정의서 5장).
- Decision: `AttendanceManager`가 `OnApplicationFocus`로 감지하고, 받을 수 있는지가 이전과 달라졌을 때만 변경 이벤트를 한 번 낸다.
- Alternatives: 화면마다 감지하는 안은 `RedDot`과 창이 다른 때에 바뀌고 코드가 중복된다.
- Consequences:
  - 좋은 점: 화면은 기존 이벤트 구독만으로 따라온다.
  - 단점: Manager가 이전의 「받을 수 있는가」를 기억해야 한다.
  - 단점: EditMode로 확인할 수 없어 Play로 확인한다.
  - 단점: `OnApplicationFocus`는 시작할 때나 에디터의 Game 뷰 포커스에도 불릴 수 있어 비교가 꼭 필요하다.
  - 한계: 앱이 앞에 있는 채 자정을 넘기면 잡지 않는다(정의서 6장).

### ADR-6 (T6): 전체 구조와 파일 구성

상태: 확정

- Context: 상태와 규칙이 있고 보상 지급이 `CurrencyManager`와 이어진다. 업그레이드를 엔티티, 읽기 전용 약속, Manager, UseCase로 만들어 봤으므로 같은 모양이어야 받은 코드를 검수하기 쉽다. 후보는 엔티티형, 값 객체형, 서비스 통합형이었다.
- Decision: 업그레이드와 같은 엔티티형으로 만든다.

  ```
  Assets/01_Script/Outgame/Attendance/
    2.UseCase/     ClaimAttendanceUseCase          // CanExecute / Execute
    3.Manager/     AttendanceManager               // 상태, 저장, 변경 이벤트
    4.Domain/      Attendance, IReadOnlyAttendance, IAttendanceRepository,
                   IDateProvider, DeviceDateProvider, AttendanceRewardTableSO
    5.Repository/  PlayerPrefsAttendanceRepository
  Assets/01_Script/UI/Attendance/
                   UI_AttendancePopup, UI_AttendanceButton
  Assets/07_Data/AttendanceRewardTable.asset
  Assets/01_Script/Tests/Editor/Attendance/
  ```

  - 수령 순서(UseCase): `CanExecute` 확인 → 오늘 칸의 보상을 읽어 둠 → 출석 기록 → 읽어 둔 보상 지급.
  - 저장소의 불러오기는 두 값을 함께 검사해야 하므로 한 번에 상태를 돌려준다.
  - `AttendanceManager`는 `--- Manager ---` 아래에 `DontDestroyOnLoad` 없이 둔다.
  - 팝업은 꺼진 채 시작하므로, 창 열기와 `RedDot`은 항상 켜져 있는 HUD 쪽의 `UI_AttendanceButton`이 맡는다.
- Alternatives:
  - 값 객체형(불변 상태, 순수 함수, 화면용 결과 객체): 테스트가 가장 쉽지만 `Upgrade`와 읽는 모양이 달라진다.
  - 서비스 통합형(`IAttendanceService` 하나가 판정·수령·저장, `IAuthService` 선례): 서버로 옮기기 쉬워 보이지만 규칙이 Repository에 들어가 규칙 문서와 어긋나고, 서버 전환 때는 어느 안이든 UseCase를 고쳐야 한다.
- Consequences:
  - 좋은 점: 업그레이드와 같아 읽고 검수하기 쉽고, 규칙 문서에 예외가 필요 없다.
  - 단점: 앱 복귀 이벤트는 EditMode로 확인하기 어렵다.
  - 단점: 깨진 값 검사가 저장소와 엔티티 생성 두 곳에 걸칠 수 있다. 한 곳에서 정해지게 구현한다.
  - 단점: 저장소 약속이 `IUpgradeRepository`처럼 항목별이 아니다. 두 값은 늘 함께 바뀌므로 함께 저장한다.

### ADR-7 (T7): 켜져 있는 연출 오브젝트를 끄는 주체

상태: 확정

- Context: 이번에는 수령 연출을 넣지 않는다. Editor에서 `UI_AttendancePopup.prefab`을 읽은 결과:
  - `Confetti`(루트 아래), `Slot7`의 `FxRays`·`FxGlow`·`FxSparkle`이 켜져 있다.
  - `Sparkle`은 7개로, 일곱 칸의 `Highlight` 아래에 하나씩 있고 모두 켜져 있다.
  - 칸 상태의 기본값이 섞여 있다. `Slot1`은 `Check`가 켜져 있고 `Slot2`는 `Highlight`가 켜져 있다.
- Decision: `UI_AttendancePopup` 스크립트가 시작할 때 `Confetti`, `Sparkle`, `FxSparkle`, `FxGlow`, `FxRays`를 끈다. 칸은 일곱 개 모두 `Highlight`와 `Check`를 코드가 정한다. 프리팹의 그림은 바꾸지 않고, 스크립트 붙이기와 연결만 Editor에서 한다.
- Alternatives: 프리팹에서 연출을 꺼 두는 안은 받은 프리팹의 내용을 바꾼다.
- Consequences:
  - 좋은 점: 나중에 연출을 넣을 때 끄는 코드만 바꾸면 된다.
  - 단점: 오늘 칸과 7일차 칸이 프리팹 원본보다 밋밋해진다.
  - 단점: `Sparkle`은 이름이 겹쳐 연결할 대상이 많다. 프리팹에 연출이 늘면 코드가 모르는 채 켜져 있을 수 있다.

### ADR-8 (T8): 저장 범위

상태: 확정 (정의서에서 정한 것)

- Context: `CLAUDE.md` 범위에는 게임 서버 저장이 있지만, 이번 출석은 로컬 저장과 기기 날짜로 정했다.
- Decision: 로컬 `PlayerPrefs`와 기기 날짜로 만든다. 서버 저장과 서버 날짜 판정은 별도 작업이다.
- Alternatives: 이번에 서버 저장까지 넣는 안은 정의서에서 범위 밖으로 정했다.
- Consequences:
  - 좋은 점: 범위가 작다.
  - 단점: 기기 시계나 `PlayerPrefs`를 바꾸면 반복해서 받을 수 있다.
  - 단점: 서버 전환은 저장소나 `IDateProvider` 구현 교체만으로 끝나지 않는다. UseCase가 서버 응답을 기다려야 하고 화면의 버튼 처리도 영향을 받는다.

### ADR-9 (T9): Manager가 로그인 계정을 읽는 것

상태: 일부 확정

- Context: `outgame.md`는 「Manager끼리는 서로 부르지 않는다」고 하는데, `CurrencyManager`와 `UpgradeManager`는 `OnAwake`에서 `AccountManager.Instance`로 이메일을 읽는다.
- Decision: `AttendanceManager`도 같은 방식으로 읽는다(ADR-6의 「같은 모양」).
- TODO: 이 읽기를 `outgame.md`에 예외로 적을지는 아직 정하지 않았다. 규칙 문서를 고치는 일이라 사용자가 정한다. 추천은 예외 한 줄을 적는 것이다.
- Alternatives: 이메일을 바깥에서 넣어 주는 안은 기존 Manager 둘까지 고치고 초기화 순서를 새로 만들어야 한다.
- Consequences:
  - 좋은 점: 로그인 확인과 `LoginScene` 이동이 기존과 같게 동작한다.
  - 단점: 예외를 적기 전까지 규칙 문서와 코드가 어긋난다.

## 4. Out of Scope

필요하면 별도 요청으로 더한다.

- 로그인 직후 창 자동 열기
- 시계 조작 방어와 서버 날짜 판정, 서버 저장(ADR-8)
- `PlayerPrefs` 조작 방어(체크섬, 암호화)
- 빠진 날 표시, 초기화 안내
- 깨진 저장값을 복원했다는 안내 화면(경고 로그 한 줄만 허용)
- 수령 연출을 만들거나 켜는 일. 켜져 있는 연출을 끄는 일은 범위 안이다(ADR-7).
- 수령 후 창 자동 닫기
- 「골드 100 획득」 같은 수령 결과 문구나 토스트
- 효과음과 버튼 피드백
- 다음 출석까지 남은 시간 표시
- 창을 연 채 자정을 넘길 때의 실시간 갱신(`Update` 감시)
- 7일차 칸의 추가 강조
- 수령 도중 종료로 못 받은 보상의 복구
- 누적·연속 출석 일수
- 보상 표의 Inspector 검증(`OnValidate`)
- 날짜를 옮기는 디버그 도구와 PlayMode 테스트
- 씬·프리팹 파일을 손으로 고치는 일(연결은 Editor에서 한다)

## 5. 용어 정의

| 말 | 이름 | 설명 |
| --- | --- | --- |
| 출석 | Attendance, AttendanceManager | 하루 한 번 보상을 받는 기능과 그 Manager |
| 받은 칸 수 | ClaimedCount | 이번 바퀴에서 받은 칸 수(0~7) |
| 마지막 수령 날짜 | LastClaimDate | 시각 없는 날짜. 없으면 받은 적이 없다 |
| 보상 수령 | Claim | 오늘 칸의 보상을 받는 동작 |
| 출석 보상 표 | AttendanceRewardTableSO | 7칸 보상 기획 값 |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem | 보상 종류 |
| 오늘 날짜 | IDateProvider.Today | 날짜 판정을 모으는 약속 |
| 오늘 받을 칸 | (계산 값) | `ClaimedCount % 7 + 1`. 오늘 받았으면 없다 |
| 체크할 칸 수 | (계산 값) | 오늘 안 받았고 7칸이면 0, 그 밖에는 `ClaimedCount` |
