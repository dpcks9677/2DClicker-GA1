# 출석체크 이슈 분해

[prd.md](prd.md)를 수직 슬라이스로 나눈 목록이다. [spec-fixed.md](spec-fixed.md)와 다르면 `prd.md`를 따르고, 범위 밖 항목은 `prd.md` 4장을 따른다.

## 원칙

- 이슈마다 동작 하나를 정하고 그 동작에 필요한 계층을 모두 지나간다. 계층 하나만 만드는 이슈는 없다.
- 이슈 하나만 끝내도 화면에서 보여 줄 동작이 있어야 한다.
- 뒤 이슈는 앞 이슈의 결과를 쓴다.
- 완료 조건은 Given-When-Then으로 적고, EditMode 테스트와 Play 확인으로 나눈다.

## 모든 이슈의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- `4.Domain`이나 테스트를 고친 이슈는 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드린 이슈는 세로 화면(1080×2400)에서 확인한다.
- `PlayerPrefs`를 쓰는 테스트와 확인은 자기가 만든 키만 지우고, 이미 있던 저장 값은 건드리지 않는다.
- 코드 규칙은 `CLAUDE.md`와 `.claude/rules/outgame.md`를 따른다. Manager 초기화는 `OnAwake`를 재정의한다.
- 날짜가 걸린 Play 확인은 기기 날짜를 바꿔서 하고, 끝나면 원래 날짜로 되돌린다.

## 순서 한눈에 보기

| # | 제목 | 이 이슈만 끝내도 보여 줄 수 있는 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | 버튼으로 창을 열면 7칸의 일차·보상과 오늘 칸이 보인다 | 없음 |
| 2 | 오늘 출석 보상 받기 | 수령하면 재화가 늘고 칸이 체크되며 계정별로 유지된다 | 1 |
| 3 | 하루씩 이어 받고 7일 한 바퀴 돌기 | 7일차를 받은 날은 7칸 체크, 다음 날은 새 바퀴다 | 2 |
| 4 | `RedDot`과 앱 복귀 갱신 | 받을 수 있을 때만 빨간 점이 켜지고, 돌아오면 함께 바뀐다 | 2 |
| 5 | 깨진 저장값을 처음 출석으로 복원 | 저장값이 깨진 계정도 1일차부터 창이 열린다 | 2 |

## 자를 때 적용한 점검

- 보상 표 검사만 하는 이슈는 화면에 보여 줄 것이 없어 이슈 1에 합쳤다.
- 계정별 분리는 저장 키를 만드는 이슈 2의 동작이라 이슈 2에 두었다.
- 날짜가 바뀌면 다음 칸을 받는 것은 이슈 2의 규칙으로 이미 된다. 이슈 3이 더하는 코드는 7일차 완료와 새 바퀴 표시다.

---

## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명

`AttendanceButton`을 누르면 `UI_AttendancePopup`이 열리고 7칸의 일차·보상 글과 오늘 받을 칸이 보인다. 보상은 데이터 에셋에서 읽고, 에셋이 잘못되면 시작할 때 예외가 난다. 수령은 이슈 2에서 붙인다. 구조의 뼈대(ADR-6)를 세우는 이슈라 가장 크다.

이 동작이 지나가는 계층:

- `4.Domain`: `Attendance`(`ClaimedCount`, `LastClaimDate`, 오늘 날짜를 받는 읽기 규칙), `IReadOnlyAttendance`, `IAttendanceRepository`, `IDateProvider`, `DeviceDateProvider`, `AttendanceRewardTableSO`(검사 포함)와 `AttendanceRewardTable.asset`(정의서 3장의 값)
- `5.Repository`: `PlayerPrefsAttendanceRepository`의 불러오기. 값이 없으면 0칸, 날짜 없음이다. 깨진 값은 이슈 5다.
- `3.Manager`: `AttendanceManager`. 보상 표를 검사하고, 저장소와 날짜 구현을 만들고, 계산 값과 변경 이벤트를 내어 준다. 로그인한 계정이 없으면 경고를 남기고 `LoginScene`을 연다.
- `2.UseCase`: `ClaimAttendanceUseCase.CanExecute`
- `UI`: `UI_AttendancePopup`(칸 상태, 칸 글, 문구, 버튼 활성, 연출 끄기, `CloseButton`), `UI_AttendanceButton`(창 열기). 창은 열릴 때마다 현재 값으로 다시 그린다.

구현 때 확인할 것:

- 칸의 `Amount` 글은 일곱 칸 모두 「100」이다. 쓰는 자리인지 확인한다.
- `Coin` 그림은 확정 값의 종류와 같게 들어 있다. 표의 종류가 바뀔 때 그림도 바꿀지 정한다.
- `ClaimButton`, `CloseButton`에는 Inspector 연결이 없어 코드로 연결한다.
- 프리팹 루트 `Canvas`는 World Space로 저장돼 있지만 `HUD` 아래에 놓여 있다. 눌림과 크기를 확인한다.
- 검사 메서드가 틀린 점을 돌려줄지 직접 예외를 던질지, 테스트에서 표의 값을 채우는 방법.
- 보상 표가 Manager에 연결되지 않은 경우는 표의 검사로 잡을 수 없으므로 Manager가 확인해 예외를 던진다.

### 완료 조건 (EditMode 테스트)

- Given 0칸에 날짜 없음, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 칸은 1, 체크할 칸 수는 0이다.
- Given 3칸에 마지막 수령이 오늘, When 오늘 날짜로 묻는다, Then 받을 수 없고 오늘 칸이 없으며 체크할 칸 수는 3이다.
- Given 3칸에 마지막 수령이 어제, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 칸은 4, 체크할 칸 수는 3이다.
- Given 마지막 수령 날짜가 미래, When 오늘 날짜로 묻는다, Then 받을 수 있다.
- Given 확정 값의 보상 표, When 1·3·7일차를 읽는다, Then 골드 100, 젬 5, 젬 100이다.
- Given 항목 7개에 수량이 0보다 크고 종류가 골드·젬인 표, When 검사한다, Then 통과한다.
- Given 항목이 6개 또는 8개인 표, When 검사한다, Then 실패한다.
- Given 수량이 0 또는 음수인 항목, When 검사한다, Then 실패한다.
- Given 종류가 `Count`인 항목, When 검사한다, Then 실패한다.

### 완료 조건 (Play로 확인)

- Given 새 계정, When 출석 버튼을 누른다, Then 창이 열리고 `1일차\n+100 골드`부터 `7일차\n+100 젬`까지 표의 글이 보인다.
- Given 새 계정의 출석 창, When 칸을 본다, Then 1일차만 `Highlight`가 켜지고 `Check`는 일곱 칸 모두 꺼져 있다.
- Given 새 계정의 출석 창, When 버튼과 문구를 본다, Then `ClaimButton`이 활성이고 「오늘 출석 보상을 받으세요.」다.
- Given 출석 창, When 화면을 본다, Then `Confetti`, `Sparkle`, `FxSparkle`, `FxGlow`, `FxRays`가 보이지 않는다.
- Given 열린 창, When `CloseButton`을 누르고 출석 버튼을 다시 누른다, Then 닫혔다가 다시 열린다.
- Given 로그인 직후, When 그냥 둔다, Then 창은 자동으로 열리지 않는다.
- Given 로그인 없이 `GameScene`을 Play, When 시작한다, Then 경고가 남고 `LoginScene`이 열린다.
- Given 보상 표 항목을 6개로 줄임, When Play한다, Then 어긴 규칙이 적힌 예외가 난다. 확인 뒤 값을 되돌린다.

---

## 이슈 2. 오늘 출석 보상 받기

### 설명

`ClaimButton`을 누르면 오늘 칸의 보상이 지급되고 칸이 체크되며, 같은 날 두 번째 수령은 막힌다. 기록은 계정별로 저장된다.

이 동작이 지나가는 계층:

- `4.Domain`: 수령 규칙(`ClaimedCount % 7 + 1`, `LastClaimDate` = 오늘, 같은 날 거부)
- `5.Repository`: 저장(두 값을 쓰고 `PlayerPrefs.Save()`, 날짜는 `yyyy-MM-dd`, `InvariantCulture`)
- `3.Manager`: 날짜를 한 번 읽어 수령하고, 저장하고, 변경 이벤트를 한 번 낸다.
- `2.UseCase`: `Execute`. `CanExecute` → 보상 읽기 → 기록 → 지급
- `UI`: 누름을 `Execute`로 넘기고, 결과는 변경 이벤트로 다시 그린다.

### 완료 조건 (EditMode 테스트)

- Given 처음 상태, When 오늘 수령한다, Then 1칸에 마지막 수령이 오늘이고 더 받을 수 없다.
- Given 오늘 수령한 상태, When 다시 수령한다, Then 거부되고 값이 그대로다.
- Given 이메일 `a@test.com`, When 1칸과 2026-03-05를 저장한다, Then `a@test.com_Attendance_ClaimedCount`는 1, `a@test.com_Attendance_LastClaimDate`는 `2026-03-05`다.
- Given 위 저장, When 같은 이메일로 불러온다, Then 같은 값이다.
- Given 현재 문화권이 `ar-SA`, When 저장하고 불러온다, Then 문자열은 `yyyy-MM-dd`이고 같은 날짜다.
- Given 이메일 A로 3칸 저장, When 이메일 B로 불러온다, Then 0칸에 날짜 없음이다.
- Given 3칸이고 마지막 수령이 어제, When 수령 전에 오늘 칸의 보상을 읽는다, Then 4일차 보상이다.

### 완료 조건 (Play로 확인)

- Given 골드 0인 새 계정의 출석 창, When `ClaimButton`을 누른다, Then HUD 골드가 100이 된다.
- Given 수령 직후, When 창을 본다, Then 1일차는 `Check`가 켜지고 `Highlight`가 꺼지며, 2일차는 표시가 없고, 버튼은 비활성, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 수령 순간, When 화면을 본다, Then 연출이 나타나지 않는다.
- Given 수령을 마침, When 비활성 버튼을 누른다, Then 골드가 늘지 않는다.
- Given 수령을 마침, When Play를 다시 시작해 같은 계정으로 창을 연다, Then 체크와 골드가 그대로다.
- Given 계정 A가 수령, When 계정 B로 로그인해 창을 연다, Then B는 처음 출석이다. A로 돌아오면 체크가 남아 있다.

---

## 이슈 3. 하루씩 이어 받고 7일 한 바퀴 돌기

### 설명

7일차를 받은 날에는 7칸이 체크로 보이고 다음 날 새 바퀴가 시작된다. 날짜가 바뀌면 다음 칸을 받는 것은 이슈 2의 규칙으로 이미 되고, 이 이슈가 더하는 코드는 새 바퀴의 체크 비움이다. 거른 날, 자정 경계, 보상 순서도 화면에서 처음 확인한다.

이 동작이 지나가는 계층:

- `4.Domain`: 체크할 칸 수(7칸이고 오늘 안 받았으면 0)
- `3.Manager`, `UI`: 창이 열릴 때 비운 상태가 보인다. 초기화를 저장하지 않는다.

### 완료 조건 (EditMode 테스트)

- Given 1칸을 어제 받음, When 오늘 수령한다, Then 2칸이다.
- Given 2칸을 사흘 전에 받음, When 오늘 묻는다, Then 오늘 칸은 3이다.
- Given 어느 날 00:00에 수령, When 그날 23:59:59로 묻는다, Then 받을 수 없다. 다음 날 00:00:00에는 받을 수 있다.
- Given 6칸을 어제 받음, When 오늘 수령한다, Then 7칸, 체크 7, 받을 수 없다.
- Given 7칸을 어제 받음, When 오늘 묻는다, Then 체크 0, 오늘 칸 1이고, 수령하면 1칸이다.
- Given 2칸이고 마지막 수령이 어제, When 오늘 칸의 보상을 읽는다, Then 젬 5다.

### 완료 조건 (Play로 확인)

날짜를 바꾼 뒤에는 창을 닫았다 다시 연다.

- Given 오늘 1일차 수령, When 날짜를 하루 뒤로 바꾼다, Then 1일차는 체크, 2일차는 `Highlight`, 버튼 활성이다.
- Given 2칸을 받음, When 이틀 뒤로 바꾸고 수령한다, Then 3일차가 체크되고 젬이 5 늘며 골드 100은 지급되지 않는다.
- Given 6칸을 받음, When 다음 날 수령한다, Then 젬이 100 늘고 7칸 모두 체크, 버튼 비활성이다.
- Given 7일차를 받은 날, When 하루 뒤로 바꾼다, Then 체크가 모두 비고 1일차가 오늘 칸이다. 수령하면 골드 100이 늘고 1일차만 체크된다.
- Given 수령을 마침, When 날짜를 과거로 돌린다, Then 받을 수 있다(막지 않는다).

---

## 이슈 4. `RedDot`과 앱 복귀 갱신

### 설명

`RedDot`은 오늘 받을 수 있을 때만 켜진다. `AttendanceManager`가 `OnApplicationFocus`로 앱 복귀를 감지해, 받을 수 있는지가 달라졌을 때만 변경 이벤트를 한 번 낸다(ADR-5).

이 동작이 지나가는 계층:

- `3.Manager`: 이전 판정을 기억하고, 복귀 때 다시 판정한다.
- `UI`: `UI_AttendanceButton`이 `RedDot`을 켜고 끈다. 열린 창도 같은 이벤트로 갱신된다.

### 완료 조건 (EditMode 테스트)

새로 확인할 규칙이 없다. 날짜별 판정은 이슈 1·3의 테스트가 다루고, 앱 복귀는 MonoBehaviour 콜백이라 Play로 확인한다.

### 완료 조건 (Play로 확인)

- Given 오늘 안 받은 계정, When `GameScene`이 시작된다, Then `RedDot`이 켜져 있다.
- Given 켜진 `RedDot`, When 수령한다, Then 꺼진다.
- Given 수령을 마침, When 날짜를 다음 날로 바꾸고 다른 창에 갔다 돌아온다, Then `RedDot`이 한 번 켜진다.
- Given 수령을 마치고 창이 열림, When 날짜를 바꾸고 돌아온다, Then 창의 오늘 칸, 버튼, 문구가 `RedDot`과 함께 바뀐다.
- Given 같은 날, When 포커스를 잃었다 돌아온다, Then 아무 변화가 없다.
- Given Play 시작과 Game 뷰 포커스 변화, When 지켜본다, Then 불필요한 갱신이나 오류가 없다.
- Given 세로 화면, When HUD를 본다, Then `RedDot`이 잘리지 않는다.

---

## 이슈 5. 깨진 저장값을 처음 출석으로 복원

### 설명

저장값이 깨졌으면 예외 없이 0칸, 날짜 없음으로 돌아가고 경고 로그 한 줄만 남긴다. 깨짐의 기준은 정의서 4장이다. 값이 아예 없는 첫 실행은 깨짐이 아니다.

이 동작이 지나가는 계층:

- `5.Repository`: 깨짐 판정, 기본값 복원, 경고
- `3.Manager`, `UI`: 복원한 값으로 창이 열리고 이후 수령이 정상 저장된다.

구현 때 정할 것: 깨짐 검사 규칙이 저장소와 엔티티 두 곳에 갈리지 않게 한 곳을 정한다. 경고를 저장소 밖에서 남기기로 하면 아래의 경고 확인은 Play로 옮긴다.

### 완료 조건 (EditMode 테스트)

- Given 저장값 없음, When 불러온다, Then 0칸, 날짜 없음이고 경고가 없다.
- Given 칸 수가 8 또는 -1, When 불러온다, Then 기본값이고 경고가 한 줄이다.
- Given 날짜가 `not-a-date`, When 불러온다, Then 두 값 모두 기본값이다.
- Given 0칸인데 날짜가 있음, When 불러온다, Then 기본값이다.
- Given 1칸 이상인데 날짜가 없음, When 불러온다, Then 기본값이다.
- Given 7칸과 정상 날짜, When 불러온다, Then 그대로다.

### 완료 조건 (Play로 확인)

- Given 테스트 계정의 칸 수를 9로 바꿈, When 창을 연다, Then 1일차가 오늘 칸이고 경고가 한 줄이며 안내 화면은 없다.
- Given 위 계정, When 수령하고 Play를 다시 시작한다, Then 1일차 체크가 유지되고 경고가 없다.
- Given 위 계정이 수령 전, When HUD를 본다, Then `RedDot`이 켜져 있다.
