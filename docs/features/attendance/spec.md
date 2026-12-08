# 출석 체크 기능 정의서

원본 요구 사항은 [spec-original.md](spec-original.md)에 있고, 이 문서는 질의응답으로 정한 내용을 더해 구현 기준으로 삼는다.

## 기능 개요

하루에 한 번 출석하면 보상을 받는다. 7일이 한 바퀴다. 출석 보상은 게임에서 젬을 얻는 유일한 길이며, 젬으로 황금 카피바라(UpgradeType.AllPercent)를 올린다.

## 기능 요구 사항

- HUD의 출석 버튼(AttendanceButton)을 누르면 출석 창(UI_AttendancePopup)이 열린다.
- 출석 창에는 1일차부터 7일차까지의 칸과 칸마다 받을 보상이 보인다.
- 오늘 받을 칸에서 보상 수령(ClaimButton)을 누르면 보상을 받는다.
- 보상을 받은 칸에는 체크가 표시된다.
- 보상은 골드나 젬이다.
- 하루에 한 번만 받을 수 있다.

## 출석 규칙

| 항목 | 규칙 |
| --- | --- |
| 진행 방식 | 누적 출석. 빠진 날이 있어도 다음 칸을 받는다. 결석해도 1일차로 돌아가지 않는다. |
| 하루 기준 | 기기 현지 시각 자정(`DateTime.Now.Date`)에 날이 바뀐다. |
| 수령 조건 | `오늘 > 마지막 수령 날짜`일 때만 받는다. 기록이 없으면 받을 수 있다. |
| 한 바퀴 | 7일차를 받은 날은 7칸이 모두 체크된 채로 보인다. 다음 날 체크를 모두 지우고 1일차부터 다시 받는다. |
| 오늘 받을 칸 | `받은 칸 수 % 7`번째 칸(0부터 셈). |

## 보상

기획 값은 `Assets/07_Data/AttendanceRewardTable.asset`(AttendanceRewardTableSO)에 두고 인스펙터에서 고친다. 칸마다 CurrencyType과 수량을 가진다.

| 칸 | 1일차 | 2일차 | 3일차 | 4일차 | 5일차 | 6일차 | 7일차 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 젬 10 | 젬 10 | 골드 500 | 젬 10 | 젬 10 | 젬 10 | 젬 30 |

한 바퀴에 젬 80개를 받는다. 황금 카피바라는 기본 10젬, 레벨마다 1.5배, 최대 10레벨이므로 1일차에 Lv1을 살 수 있고, 한 바퀴를 돌면 Lv3, 약 14주면 만렙이다.

| 올릴 레벨 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 비용(젬) | 10 | 15 | 22.5 | 33.8 | 50.6 | 75.9 | 113.9 | 170.9 | 256.3 | 384.4 |
| 누적(젬) | 10 | 25 | 47.5 | 81.3 | 131.9 | 207.8 | 321.7 | 492.6 | 748.9 | 1133.3 |

업그레이드 테이블과 업그레이드 코드는 고치지 않는다. 황금 카피바라는 이미 젬으로 사도록 되어 있다.

## 저장

- IAttendanceRepository와 PlayerPrefsAttendanceRepository로 저장한다. Currency·Upgrade처럼 키 앞에 이메일을 붙여 계정마다 따로 둔다.
- 저장 값은 두 개다.
  - 받은 칸 수(int, 누적)
  - 마지막 수령 날짜(`yyyy-MM-dd` 문자열)
- 저장할 때마다 `PlayerPrefs.Save()`로 바로 디스크에 쓴다.
- 저장소는 LocalAttendanceService가 쓴다. 서버 저장·판정으로 바꿀 때는 출석 서비스 구현체만 바꾼다(아래 구조).

## 구조

판정과 기록은 출석 서비스(IAttendanceService)가 맡고, Manager는 서비스가 돌려준 스냅샷을 들고 알리기만 한다. 결정 배경은 [prd.md](prd.md)의 ADR-4·ADR-5에 있다.

`Assets/01_Script/Outgame/Attendance` 아래에 Upgrade와 같은 번호 폴더로 둔다.

| 폴더 | 클래스 | 하는 일 |
| --- | --- | --- |
| 2.UseCase | ClaimAttendanceUseCase | ExecuteAsync로 Manager에 수령을 맡기고, 성공하면 결과의 보상을 CurrencyManager.Add로 준다. |
| 3.Manager | AttendanceManager | 로그인 계정의 LocalAttendanceService를 만들고, 받은 AttendanceSnapshot을 들고 있다. RefreshAsync·ClaimAsync로 스냅샷을 바꾸면 OnAttendanceChanged(AttendanceSnapshot)로 알린다. 판정하지 않고 UI를 모른다. |
| 4.Domain | Attendance | 받은 칸 수와 마지막 수령 날짜로 수령 가능 여부·칸 상태를 계산하는 규칙 |
| 4.Domain | AttendanceSnapshot | 판정이 끝난 불변 상태. 칸 상태 7개, 보상 7개, 오늘 받을 수 있는지, 다음 칸 |
| 4.Domain | AttendanceClaimResult, AttendanceClaimFailReason | 수령 결과(성공 여부, 실패 이유 AlreadyClaimed·NotLoaded, 받은 보상, 받은 뒤 스냅샷) |
| 4.Domain | IAttendanceService | `Awaitable<AttendanceSnapshot> LoadAsync()`, `Awaitable<AttendanceClaimResult> ClaimAsync()` |
| 4.Domain | AttendanceReward, AttendanceRewardTableSO, IAttendanceRepository, AttendanceSlotState | 보상 기획 값, 7칸 보상 테이블, 저장 약속, 칸 상태 |
| 5.Repository | LocalAttendanceService | 저장소·보상·시계(`Func<DateTime>`)를 받아 기기 시각으로 판정하고 기록한다. 재화는 주지 않는다. |
| 5.Repository | PlayerPrefsAttendanceRepository | 계정별 PlayerPrefs 저장 |
| UI/Attendance | UI_AttendancePopup | 스냅샷만 보고 칸을 그리고, 수령 요청 중에는 버튼을 잠근다. |

서버가 판정하게 되면 ServerAttendanceService를 만들고 AttendanceManager.OnAwake의 서비스 생성 한 줄만 바꾼다. 인터페이스가 비동기라 UseCase·UI는 그대로다.

테스트: Attendance는 날짜를 인자로, LocalAttendanceService는 가짜 저장소와 시계를 넣어 EditMode에서 확인한다.

## 화면 흐름

1. HUD의 AttendanceButton으로만 창을 연다. 게임 시작 때 자동으로 열지 않는다.
2. 창을 열 때 들고 있던 스냅샷으로 먼저 그리고, 서비스에서 지금 시점의 스냅샷을 다시 받아 그린다.
3. ClaimButton을 누르면 요청하는 동안 버튼을 잠그고, 서비스가 지금 시각으로 다시 판정해 수령한다.
4. 수령하면 그 칸의 Check가 켜지며 DOPunchScale로 튕긴다.
5. 창은 열어 둔 채 ClaimButton을 비활성으로 바꾸고 Label을 "수령 완료", MessageText를 "내일 다시 받을 수 있어요."로 바꾼다.
6. CloseButton으로 창을 닫는다.

칸 상태별 표시(Slot1~Slot7의 자식):

| 상태 | 켜는 자식 |
| --- | --- |
| 받은 칸 | Check(안에 DoneCover, CheckIcon) |
| 오늘 받을 칸 | Highlight(안에 ReadyBg 또는 ReadyGlow, Sparkle) |
| 아직 못 받는 칸 | 모두 끔 |

칸마다 Day에 "N일차\n+수량 골드|젬", Amount에 수량, Coin에 보상 종류 그림(UI_ic_gold, UI_ic_gem)을 보인다. Slot7의 FxRays·FxGlow·FxSparkle과 루트의 Confetti는 늘 켜져 있는 장식이라 코드에서 건드리지 않는다.

씬 배치: 출석 창은 HUD의 마지막 자식으로 두어 HUD의 CanvasScaler를 따르고, 처음에는 꺼 둔다. AttendanceButton의 OnClick에 UI_AttendancePopup.Open을 건다.

## 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 같은 날 두 번 누름 | 수령 조건(`오늘 > 마지막 수령 날짜`)에 걸려 받지 못한다. |
| 기기 시간을 되돌림 | 오늘이 마지막 수령 날짜보다 과거면 이미 받은 것으로 본다. 실제 날짜가 마지막 수령 날을 넘어야 다시 받는다. 저장된 기록은 지우지 않는다. |
| 기기 시간을 앞당김 | 로컬 시간 기준이라 막지 않는다. |
| 여러 날 결석 | 누적 출석이므로 다음 칸을 받는다. |
| 창을 연 채 자정이 지남 | 실시간으로 감시하지 않는다. 버튼을 누르면 서비스가 지금 시각으로 다시 판정하고, 결과 스냅샷으로 다시 그린다. 오늘 받은 뒤라면 창을 다시 열어야 버튼이 켜진다. |
| 수령 버튼 연타 | 요청 중에는 버튼을 잠그고 두 번째 누름을 무시한다. |
| 수령 중 앱 종료 | 서비스가 출석 기록을 먼저 저장하고, 그 뒤 UseCase가 재화를 준다. 그 사이에 꺼지면 보상 하나를 잃을 수 있지만 중복 지급은 생기지 않는다. |
| 계정 전환 | 계정마다 따로 저장하므로 다른 계정의 출석과 섞이지 않는다. |
| 로그인하지 않음 | 다른 Manager처럼 경고하고 LoginScene을 연다. 서비스를 만들지 않으므로 스냅샷이 없고, 수령하면 NotLoaded로 실패한다. |

## 만들지 않는 것

- 게임 시작 때 출석 창 자동 열기
- HUD 버튼의 알림 배지
- 연속 출석 보너스, 7일 이후 추가 보상
- 서버 시간 확인
