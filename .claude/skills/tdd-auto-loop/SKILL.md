---
name: tdd-auto-loop
description: 이슈를 CLAUDE.md의 「TDD 이슈 사이클」 순서로 사람에게 묻지 않고 끝까지 돌릴 때 쓴다. `/tdd-auto-loop fever 2`처럼 기능 이름과 이슈 번호 하나나 `/tdd-auto-loop fever 1-3`처럼 범위를 준다. 단계마다 서브에이전트를 띄워 JSON 결과로 다음 단계를 정하고, 멈춤 조건에 걸리면 이유를 남기고 끝낸다. 화면 연결과 Play 확인은 이 세션이 직접 한다.
---

# 자율 TDD 루프 (tdd-auto-loop)

입력: `[기능] 이슈번호` (`$ARGUMENTS`). 예: `fever 1`, `fever 1-3`, `2`. 번호만 주면 `docs/features/*/issues.md`가 하나뿐일 때만 그 폴더이고, 여럿이면 STOP이다. 범위면 번호 순서로 한 이슈씩 돌리고, 한 이슈가 STOP이면 거기서 멈춘다.

순서: 시나리오 → Red → Green → 화면 연결과 Play 확인 → 완료 조건 검증 → Refactor → 커밋.

이 Skill을 부른 것이 사람이 모든 단계와 이슈별 커밋을 부른 것이다. 중간에 묻지 않는다.

## 지켜야 할 것

- **이 세션은 `Assets/` 아래 C# 파일을 읽지 않고 고치지 않는다.** 코드는 서브에이전트만 본다. 이 세션은 서브에이전트가 돌려준 JSON, `git` 출력, 테스트 결과만 본다.
- 서브에이전트는 `Agent` 도구로 띄운다. **한 번에 하나만** 띄우고, 결과(hand-back)를 받아 JSON을 해석한 뒤에야 다음 단계를 시작한다. 나란히 띄우지 않는다.
- 완료 조건 검증은 `ac-verifier` 에이전트로 한다. Green을 한 서브에이전트를 이어 쓰지 않는다.
- Fable 모델은 쓰지 않는다. 서브에이전트는 씬, 프리팹, 에셋(`.asset`)을 만들거나 고치지 않는다. 그 일은 4단계에서 이 세션이 한다.
- 사용자의 파일은 건드리지도 커밋하지도 않는다(아래 「제외 목록」).

제외 목록(커밋하지 않은 채 있어도 되는 것):

- `Assets/06_Font/LilitaOne SDF.asset`
- `Assets/06_Font/ONE-Mobile-POP SDF.asset`
- `Assets/Plugins/Demigiant/DOTween/Editor/DOTweenUpgradeManager.*`
- `ProjectSettings/ProjectSettings.asset`

## 자율 모드 (모든 서브에이전트 요청 끝에 그대로 붙인다)

```
자율 모드다.
- Skill 문서의 「승인받기」「묻고 멈춘다」 자리는 스스로 통과한다. 커밋은 하지 않는다.
- 묻지 마라. 모호하면 STOP, 추측 금지. STOP이면 "result":"STOP"과 "reason"을 채운다.
- 출력은 아래 모양의 JSON 한 블록만 쓴다. 그 밖의 글은 쓰지 않는다. 키를 바꾸지 않는다.
- unity 명령에는 --project-path "<프로젝트 루트>"를 붙인다. 다른 프로젝트의 Editor는 건드리지 않는다. Play를 시작하지 않는다.
- Assets/06_Font, Assets/Plugins, ProjectSettings의 변경은 사용자의 것이다. 건드리지 않는다.
```

하위 Skill과 에이전트에는 늘 기능 이름과 이슈 번호를 함께 넘긴다. 단계별 요청에는 프로젝트 루트, 기능 이름, 이슈 번호, 읽고 따를 Skill 파일 경로(`.claude/skills/{이름}/SKILL.md`), 아래의 JSON 예시를 함께 적는다.

## 0. 사전 점검 (이슈마다)

1. `docs/features/{기능}/issues.md`에 그 이슈와 완료 조건이 있다.
2. `git status --porcelain --untracked-files=all`에 제외 목록 밖의 변경이 없다.
3. `unity status`에서 이 프로젝트의 Editor가 `ready`이고 Play 중이 아니다.
4. `docs/features/{기능}/issue-{N}.md`가 아직 없다.

하나라도 아니면 STOP이다.

## 1. 시나리오 (general-purpose)

`test-scenarios`를 따라 `issue-{N}.md`를 만든다. 더할 규칙:

- 지금 코드로 이미 통과할 시나리오는 줄 끝에 `(이미 동작)`을 붙인다.
- EditMode 완료 조건이 없는 이슈는 시그니처와 「Play로 확인」만 적고 `editmodeConditions`를 0으로 돌려준다.

```json
{"step":"scenarios","result":"OK","issue":2,"file":"docs/features/attendance/issue-2.md","editmodeConditions":7,"scenarios":18,"alreadyWorking":2,"reason":""}
```

STOP: `editmodeConditions`가 1 이상인데 `scenarios`가 5보다 적다.

`editmodeConditions`가 0이면 Red, Green, Refactor를 건너뛰고 4단계(화면 연결)로 간다.

## 2. Red (general-purpose, model: sonnet)

`tdd-red`를 따른다. 더할 규칙:

- 시그니처의 「기존 변경」에 있는 새 멤버는 기존 파일에 `throw new NotImplementedException();` stub으로 더한다.
- 실패 이유를 셋으로 센다. `notImplemented`(구현이 없어서), `behaviorMissing`(있는 코드가 아직 그 일을 하지 않아서), `other`(컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert). 앞의 둘은 정상이다.
- 처음부터 통과하는 테스트는 `(이미 동작)` 시나리오만 허락한다.

```json
{"step":"red","result":"OK","newTests":18,"failed":16,"notImplemented":14,"behaviorMissing":2,"other":0,"passedFromStart":2,"unmarkedPass":0,"existingFailed":0,"reason":""}
```

STOP: `other`, `unmarkedPass`, `existingFailed` 가운데 하나라도 1 이상이다.

Red가 끝나면 테스트 파일의 지문을 남긴다.

```bash
git ls-files -co --exclude-standard "Assets/01_Script/Tests/*.cs" | while read -r f; do echo "$(git hash-object "$f") $f"; done
```

`failed`가 0이면 Green을 건너뛴다.

## 3. Green (general-purpose, model: sonnet, 최대 3번)

`tdd-green`을 따른다. 더할 규칙:

- 시그니처에 있는 선언은 `2.UseCase`, `3.Manager`, UI, 인게임까지 테스트가 없어도 구현한다. 씬, 프리팹, 에셋은 만들지 않는다.
- 통과한 시나리오는 `[x]`로 바꾼다(이미 동작하던 것 포함).

```json
{"step":"green","result":"OK","total":89,"passed":89,"failed":0,"formatPassed":true,"changedFiles":["Assets/..."],"reason":""}
```

끝날 때마다 지문을 다시 구해 비교한다. 서브에이전트의 말이 아니라 지문으로 판단한다.

- 지문이 다르면 STOP(테스트를 고쳤다).
- `failed`가 1 이상이거나 `formatPassed`가 false면 실패 이유를 넣어 새 서브에이전트로 다시 한다. 3번 실패하면 STOP.

## 4. 화면 연결과 Play 확인 (이 세션)

1. 이슈의 「Editor 작업」과 시그니처의 Editor 연결을 한다(에셋 생성, 씬 오브젝트, 인스펙터 참조). Play 중이 아닐 때 하고 씬을 저장한 뒤, `git diff --numstat`으로 뜻밖의 변경이 없는지 본다.
2. Play에서 「Play로 확인」 완료 조건을 하나씩 확인한다. 값은 eval로 읽고, Game 화면을 `docs/features/{기능}/play/issue-{N}-*.png`로 남긴다. 에디터에서 볼 수 없는 조건은 그렇게 적는다.
3. 테스트 계정과 바꾼 설정(`runInBackground`)을 되돌리고 Play를 끝낸다. 사용자의 저장값은 지우지 않는다.

STOP: Play 조건이 어긋나거나 Console에 이 기능의 오류가 있다. 조건과 본 값을 적는다. 이 세션이 C# 파일을 직접 고치지 않는다.

## 5. 완료 조건 검증 (ac-verifier)

`ac-verifier`에 기능 이름, 이슈 번호, 테스트 결과를 넘기고 보고 대신 JSON만 받는다.

```json
{"step":"verify","result":"OK","editmode":{"ok":7,"partial":0,"missing":0},"play":[{"condition":"ClaimButton을 누르면 골드 100","state":"no_code_needs_wiring","howToCheck":"..."}],"reason":""}
```

`play[].state`는 `code_present`(코드 있음), `no_code_needs_wiring`(코드 없음, 화면 연결 필요), `editor_wiring`(Editor 연결에 달림) 셋 가운데 하나다.

STOP: `editmode.partial`이나 `editmode.missing`이 1 이상이다. Play 조건에 코드가 없는 것은 STOP이 아니다.

## 6. Refactor (general-purpose, model: sonnet)

`tdd-refactor`를 따른다. 더할 규칙: 고칠 목록은 스스로 승인하되 위험이 낮고 새 파일이 필요 없는 것만 고친다.

```json
{"step":"refactor","result":"OK","fixed":1,"givenUp":0,"total":89,"passed":89,"formatPassed":true,"notes":[],"reason":""}
```

STOP: 끝났을 때 테스트가 깨져 있거나 통과 수가 Green보다 적다. 지문이 다르다.

`fixed`가 1 이상이면 4단계의 Play 확인을 한 번 더 한다.

## 7. 커밋 (이 세션)

1. 테스트를 직접 한 번 더 돌려 실패가 없는지 본다.

```bash
unity recompile --no-banner --project-path "$PWD"
unity command test run --mode editor --caller plugin --skill unity-cli --project-path "$PWD" --json
```

2. `git status --porcelain --untracked-files=all`에서 제외 목록을 뺀 경로를 **하나씩 적어** `git add -- <경로>` 한다. `git add -A`, `git add .`는 쓰지 않는다. 새 파일과 새 폴더의 `.meta`를 빠뜨리지 않는다.
3. `feat: {issues.md 제목의 기능 이름} 이슈 N <이슈 제목>`(예: `feat: 피버 이슈 1 …`) 꼴(코드가 없으면 `docs:`)로 커밋한다. push하지 않는다.
4. `git status`에 제외 목록만 남았는지 본다.

## 다시 하기

- Green만 최대 3번이다.
- 다른 단계는 JSON 모양이 틀리면 1번 다시 하고, 또 틀리면 STOP이다.

## STOP

- `issue-{N}.md` 끝에 `## 자율 루프 STOP` 절을 더해 단계, 이유, 남은 변경 파일을 적는다(파일이 없으면 만든다).
- 되돌리거나 커밋하지 않고 끝낸다. 테스트를 고쳐 통과시키지 않는다. 사람에게 묻지 않는다.
- 범위로 불렀으면 남은 이슈를 시작하지 않는다.

## 진행과 끝

- 단계마다 한 줄만 쓴다. `[이슈 2][Red] OK`, `[이슈 2][Green] STOP(3번 실패)`.
- 끝날 때 이슈마다 단계별 결과 표와 커밋 해시를 남긴다.
- 이 세션이 Play에서 확인한 조건, 확인하지 못한 조건, 사람이 직접 볼 것을 나눠 남긴다.
