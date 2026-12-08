# 이슈 3. 하루씩 이어 받고 7일 한 바퀴 돌기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 3, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

새 파일 없음, 기존 변경 없음.

이 이슈의 규칙은 앞 이슈의 `Attendance.CanClaim`, `GetClaimableDay`, `TryClaim`, `GetCheckedCount`(7칸이고 오늘 안 받았으면 0)와 `AttendanceRewardTableSO.GetReward`에 이미 있다. 새 선언이 없으므로 새로 「실패하는 경우」도 없다.

## 테스트 시나리오

테스트 자리 (`Assets/01_Script/Tests/Editor/Attendance/`):

- `AttendanceTests.cs` (수령, 날짜 경계, 한 바퀴)
- `AttendanceRewardTableTests.cs` (오늘 칸의 보상)

날짜는 테스트 안에서 고정한 값을 쓴다.

### 정상

- [x] [정상] `Attendance.TryClaim` — 1칸이고 마지막 수령이 어제일 때 오늘 수령하면 `ClaimedCount`는 2다 (이미 동작)
- [x] [정상] `Attendance.GetClaimableDay` — 2칸이고 마지막 수령이 사흘 전이면 오늘 3을 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 6칸이고 마지막 수령이 어제일 때 오늘 수령하면 `ClaimedCount`는 7이다 (이미 동작)
- [x] [정상] `Attendance.GetCheckedCount` — 6칸이고 마지막 수령이 어제일 때 오늘 수령한 뒤에는 오늘 7을 돌려준다 (이미 동작)
- [x] [정상] `Attendance.CanClaim` — 6칸이고 마지막 수령이 어제일 때 오늘 수령한 뒤에는 오늘 `false`를 돌려준다 (이미 동작)
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 2칸·어제 수령의 `GetClaimableDay`(오늘)로 읽으면 젬 5다 (이미 동작)

### 경계

- [x] [경계] `Attendance.CanClaim` — 어느 날 00:00:00에 수령한 뒤 그날 23:59:59로 물으면 `false`를 돌려준다 (이미 동작)
- [x] [경계] `Attendance.CanClaim` — 어느 날 00:00:00에 수령한 뒤 다음 날 00:00:00으로 물으면 `true`를 돌려준다 (이미 동작)
- [x] [경계] `Attendance.GetCheckedCount` — 7칸이고 마지막 수령이 어제이면 오늘 0을 돌려준다 (이미 동작)
- [x] [경계] `Attendance.GetClaimableDay` — 7칸이고 마지막 수령이 어제이면 오늘 1을 돌려준다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — 7칸이고 마지막 수령이 어제일 때 오늘 수령하면 `ClaimedCount`는 1이다 (이미 동작)

### 예외

없다.

### EditMode 시나리오를 만들지 않는 것

- `ClaimButton` 연결: `UI_AttendancePopup`에 아직 없다. 화면 변경은 뒤에 따로 연결하고, 수령이 든 Play 확인은 그 뒤에 한다.

## Play로 확인 (시나리오 아님)

날짜를 바꾼 뒤에는 창을 닫았다 다시 연다.

- Given 오늘 1일차 수령, When 날짜를 하루 뒤로 바꾼다, Then 1일차는 체크, 2일차는 `Highlight`, 버튼 활성이다.
- Given 2칸을 받음, When 이틀 뒤로 바꾸고 수령한다, Then 3일차가 체크되고 젬이 5 늘며 골드 100은 지급되지 않는다.
- Given 6칸을 받음, When 다음 날 수령한다, Then 젬이 100 늘고 7칸 모두 체크, 버튼 비활성이다.
- Given 7일차를 받은 날, When 하루 뒤로 바꾼다, Then 체크가 모두 비고 1일차가 오늘 칸이다. 수령하면 골드 100이 늘고 1일차만 체크된다.
- Given 수령을 마침, When 날짜를 과거로 돌린다, Then 받을 수 있다(막지 않는다).

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 1칸을 어제 받고 오늘 수령 → 2칸 | 정상의 1칸 `TryClaim` |
| 2칸을 사흘 전에 받음 → 오늘 칸 3 | 정상의 `GetClaimableDay` |
| 00:00 수령 → 그날 23:59:59는 받을 수 없고, 다음 날 00:00:00은 받을 수 있다 | 경계의 `CanClaim` 두 줄 |
| 6칸을 어제 받고 오늘 수령 → 7칸, 체크 7, 받을 수 없다 | 정상의 「6칸이고」 세 줄 |
| 7칸을 어제 받음 → 체크 0, 오늘 칸 1, 수령하면 1칸 | 경계의 「7칸이고」 세 줄 |
| 2칸·어제의 오늘 칸 보상 → 젬 5 | 정상의 `GetReward` |

완료 조건 밖에서 더한 것: 없다.
