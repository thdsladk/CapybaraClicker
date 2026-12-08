# 출석 체크 PRD

| 항목 | 내용 |
| --- | --- |
| 상태 | 초안 |
| 기준 문서 | [spec.md](spec.md), [spec-original.md](spec-original.md) |
| 구현 위치 | Assets/01_Script/Outgame/Attendance, Assets/01_Script/UI/Attendance |

## 1. 개요

### 배경

카피바라 클리커에서 젬을 얻는 곳은 출석 하나다. 상점·결제·광고는 범위에 없다. 젬은 황금 카피바라(UpgradeType.AllPercent) 업그레이드에 쓰이므로, 출석은 매일 접속할 이유이면서 황금 카피바라의 성장 속도를 정하는 장치다.

### 목표

- 하루에 한 번 접속하면 보상을 받는다.
- 7일이 한 바퀴이고, 한 바퀴에 젬 80개와 골드 500을 준다.
- 1일차에 황금 카피바라 Lv1을 살 수 있고, 한 바퀴를 돌면 Lv3까지 오른다.

### 기능 요약

- HUD의 출석 버튼(AttendanceButton)으로 출석 창(UI_AttendancePopup)을 연다.
- 출석 창에는 1~7일차 칸과 칸마다 받을 보상이 보인다.
- 오늘 받을 칸에서 보상 수령을 누르면 보상을 받고, 받은 칸에는 체크가 표시된다.
- 빠진 날이 있어도 다음 칸을 받는 누적 출석이다.

| 칸 | 1일차 | 2일차 | 3일차 | 4일차 | 5일차 | 6일차 | 7일차 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 젬 10 | 젬 10 | 골드 500 | 젬 10 | 젬 10 | 젬 10 | 젬 30 |

## 2. 사용자 스토리

| ID | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, HUD의 출석 버튼을 눌러 출석 창을 열고 싶다. 이번 바퀴에서 받을 보상을 한눈에 보기 위해서다. | 창에 1~7일차 칸과 칸마다 보상 종류·수량이 보인다. |
| US-2 | 플레이어로서, 오늘 받을 칸이 어디인지 알고 싶다. 무엇을 눌러야 하는지 헷갈리지 않기 위해서다. | 오늘 받을 칸만 강조되고, 받은 칸에는 체크가, 나머지 칸은 기본 모습이 보인다. |
| US-3 | 플레이어로서, 보상 수령 버튼을 눌러 오늘 보상을 받고 싶다. 젬을 모아 황금 카피바라를 올리기 위해서다. | 누르면 보상이 골드·젬 잔액에 더해지고, 그 칸에 체크가 표시된다. |
| US-4 | 플레이어로서, 오늘 이미 받았다는 것을 알고 싶다. 같은 날 다시 받을 수 없다는 것을 알기 위해서다. | 받은 뒤에는 수령 버튼이 꺼지고 "내일 다시 받을 수 있어요." 안내가 보인다. |
| US-5 | 플레이어로서, 며칠 빠져도 출석이 처음으로 돌아가지 않기를 바란다. 결석했다고 손해 보지 않기 위해서다. | 3일차까지 받고 며칠 뒤 들어오면 4일차를 받는다. |
| US-6 | 플레이어로서, 7일차를 받은 다음 날 새 바퀴를 시작하고 싶다. 출석 보상을 계속 받기 위해서다. | 7일차를 받은 날은 7칸이 모두 체크되어 보이고, 다음 날 체크가 지워지며 1일차를 받을 수 있다. |
| US-7 | 플레이어로서, 내 출석 기록이 계정마다 따로 남기를 바란다. 다른 계정으로 로그인해도 기록이 섞이지 않기 위해서다. | 계정을 바꿔 로그인하면 그 계정의 출석 기록이 보인다. |

## 3. 기술 결정

### ADR-1. 출석 진행 방식: 누적 출석

- **Context**: 스펙에는 "하루 한 번, 7일이 한 바퀴"만 있고 결석했을 때의 처리가 없다. 캐주얼 클리커이고 젬을 얻는 곳이 출석뿐이라, 결석에 대한 벌이 크면 황금 카피바라 성장이 끊긴다.
- **Decision**: 빠진 날과 관계없이 다음 칸을 받는다. 진행은 받은 칸 수(`ClaimedCount`) 하나로 나타내고, 다음 칸은 `ClaimedCount % 7`이다. 7일차를 받은 날은 7칸이 모두 체크된 채로 보이고, 다음 날 1일차부터 다시 받는다.
- **Alternatives**:
  - 연속 출석(하루라도 빠지면 1일차로): 매일 접속할 동기는 강하지만, 날짜 차이 계산과 초기화 규칙이 늘고 7일차 보상에 닿기 어렵다.
  - 7일 뒤 종료: 신규 유저 이벤트에 맞지만 "한 바퀴"라는 스펙과 맞지 않고 젬 공급이 끊긴다.
- **Consequences**: 저장할 값이 받은 칸 수와 마지막 수령 날짜 두 개뿐이라 단순하다. 돌아온 유저도 손해가 없다. 대신 연속 접속을 끌어내는 힘은 약하다.

### ADR-2. 하루의 기준: 기기 현지 시각 자정

- **Context**: "하루 한 번"을 판정하려면 날이 바뀌는 순간을 정해야 한다. 지금은 서버가 없고 모든 저장이 기기(PlayerPrefs)에 있다.
- **Decision**: 기기 현지 시각의 날짜(`DateTime.Now.Date`)가 바뀌면 새 날이다. 시각은 `LocalAttendanceService`에 `Func<DateTime>`으로 넘겨, 서비스 밖에서 `DateTime.Now`를 읽지 않는다.
- **Alternatives**:
  - UTC 자정: 모든 유저가 같은 순간에 날이 바뀌지만, 한국에서는 오전 9시에 초기화되어 체감과 어긋난다.
  - 특정 시각 초기화(예: 오전 5시): 모바일 게임에서 흔하지만 초기화 시각을 기획 값으로 두어야 하고 계산이 늘어난다.
- **Consequences**: 유저가 느끼는 "오늘"과 맞는다. 테스트는 람다로 날짜를 바꿔 확인한다. 기기 시각을 앞당기면 미리 받을 수 있으며, 이는 서버 판정(ADR-4)으로 넘어가야 막을 수 있다.

### ADR-3. 수령 조건과 시간 되돌리기 처리

- **Context**: 기기 시각을 판정 기준으로 쓰면, 유저가 시각을 바꿔 하루에 여러 번 받으려 할 수 있다.
- **Decision**: 받을 수 있는 조건을 `오늘 > 마지막 수령 날짜` 하나로 둔다. 기록이 없으면 받을 수 있다. 시각을 되돌려 오늘이 마지막 수령 날짜보다 과거가 되면 이미 받은 것으로 보며, 저장된 기록은 지우지 않는다.
- **Alternatives**:
  - `오늘 != 마지막 수령 날짜`: 시각을 앞뒤로 바꾸면 하루에 여러 번 받을 수 있어 "하루 한 번"이 쉽게 깨진다.
  - 시각 역행을 감지해 기록 초기화: 벌을 줄 수 있지만, 시간대 이동처럼 정상적인 경우에도 기록을 잃는다.
- **Consequences**: 조건 하나로 "같은 날 두 번"과 "시각 되돌리기"를 함께 막는다. 시각을 앞당기는 것은 막지 못한다(Out of Scope).

### ADR-4. 출석 구조: 출석 서비스가 판정 (IAttendanceService)

- **Context**: CLAUDE.md의 범위에 게임 서버 저장이 있어, 나중에 서버가 날짜를 판정하게 될 가능성이 높다. 처음 구현(Currency·Upgrade와 같은 엔티티 + Manager 구조)에서는 Manager가 `DateTime.Now`를 세 곳에서 읽어 판정했다. 그래서 서버 판정으로 바꾸려면 Manager·저장소·UseCase를 모두 고쳐야 했고, Manager가 MonoBehaviour라 EditMode 테스트도 어려웠다.
- **Decision**: 판정과 기록을 `IAttendanceService` 하나에 맡긴다. 지금은 `LocalAttendanceService`(기기 시각 + 저장소)를 쓴다. 서비스는 판정이 끝난 불변 `AttendanceSnapshot`과 수령 결과 `AttendanceClaimResult`를 돌려준다. `AttendanceManager`는 스냅샷을 들고 `OnAttendanceChanged(AttendanceSnapshot)`로 알리기만 한다. 출석 규칙은 그대로 `Attendance` 엔티티에 두고 서비스 안에서 쓴다.
- **Alternatives**:
  - 엔티티 + Manager가 시계를 직접 읽음(A안, 처음 구현): Currency·Upgrade와 가장 같지만, 서버 판정으로 바꿀 때 고칠 곳이 가장 많다.
  - A안 + 시계 추상화(B안): 서버 시각을 쓰는 데까지는 시계 교체로 끝나지만, 서버가 판정하게 되면 A안처럼 크게 고쳐야 한다.
- **Consequences**: 서버 판정으로 바꿀 때 `ServerAttendanceService`를 만들고 `AttendanceManager.OnAwake`의 생성 한 줄만 고치면 된다. `LocalAttendanceService`가 일반 C# 클래스라 가짜 저장소와 시계로 판정·저장·보상을 EditMode에서 함께 테스트한다. 대신 클래스가 늘고(스냅샷, 결과, 실패 이유, 서비스), Currency·Upgrade와 구조가 다르다. 같은 패턴인 Account(`IAuthService`/`LocalAuthService`)를 따른다.

### ADR-5. 서비스 인터페이스: Awaitable 비동기

- **Context**: 서버 호출은 비동기다. 인터페이스를 동기로 두면, 서버로 바꿀 때 인터페이스와 그것을 부르는 UseCase·UI를 함께 고쳐야 해서 ADR-4의 이점이 줄어든다.
- **Decision**: `IAttendanceService`의 `LoadAsync`·`ClaimAsync`가 `Awaitable<T>`를 돌려준다. `LocalAttendanceService`는 `AwaitableCompletionSource`로 바로 끝난 값을 돌려준다. Manager·UseCase도 `Awaitable`로 잇고, UI는 요청하는 동안 수령 버튼을 잠근다.
- **Alternatives**:
  - 동기 인터페이스: 지금 코드가 가장 단순하지만, 서버로 바꿀 때 인터페이스·UseCase·UI를 다시 고쳐야 한다.
  - `Task<T>`: 익숙하지만 Unity 6의 `Awaitable`보다 할당이 많고, 메인 스레드로 돌아오는 처리를 따로 챙겨야 한다.
- **Consequences**: 서버로 바꿔도 UseCase·UI는 그대로다. 지금도 UI에 요청 중 잠금(`_isClaiming`)과, 기다리는 동안 창이 사라졌는지 확인하는 코드가 필요하다. 테스트는 바로 끝난 값을 `GetAwaiter().GetResult()`로 동기적으로 읽는다.

### ADR-6. 저장소: 계정별 PlayerPrefs

- **Context**: 로그인 계정마다 출석 기록이 따로 있어야 한다. Currency·Upgrade는 이미 키 앞에 이메일을 붙여 PlayerPrefs에 저장한다.
- **Decision**: `IAttendanceRepository`와 `PlayerPrefsAttendanceRepository`로 저장한다. 키는 `이메일_Attendance_ClaimedCount`, `이메일_Attendance_LastClaimDate`이고, 날짜는 `yyyy-MM-dd` 문자열이다. 저장할 때마다 `PlayerPrefs.Save()`로 바로 디스크에 쓴다. 저장소는 `LocalAttendanceService`에 넘겨 쓴다.
- **Alternatives**:
  - 기기 전체 공용 PlayerPrefs: 단순하지만 계정을 바꾸면 기록이 섞인다.
  - 게임 서버 저장: 범위에는 있지만 서버 코드가 아직 없다. ADR-4의 서비스 교체로 나중에 옮긴다.
- **Consequences**: 계정을 바꿔도 기록이 섞이지 않는다. 날짜 문자열이 깨져 있으면 받은 적 없는 것으로, 칸 수가 음수면 0으로 불러온다. 기기 저장이라 앱을 지우면 기록도 사라진다.

### ADR-7. 수령 순서: 출석 기록 저장 후 재화 지급

- **Context**: 수령은 출석 기록 저장과 재화 지급 두 단계다. 그 사이에 앱이 꺼지면 둘 중 하나만 남는다.
- **Decision**: 서비스가 출석 기록을 먼저 저장해 결과를 돌려준 뒤, `ClaimAttendanceUseCase`가 결과의 보상으로 `CurrencyManager.Add`를 부른다. 서비스는 재화를 주지 않는다.
- **Alternatives**:
  - 재화 먼저 지급: 그 사이에 꺼지면 같은 날 다시 받을 수 있어 중복 지급이 생긴다.
  - 둘을 하나로 묶어 저장: 출석과 재화가 다른 저장소를 쓰고 있어, 이를 위해 저장 구조를 바꿔야 한다.
- **Consequences**: 중복 지급은 생기지 않는다. 그 사이에 꺼지면 보상 하나를 잃을 수 있지만, 두 저장이 모두 바로 디스크에 쓰므로 그 틈은 아주 짧다. 서버가 재화까지 관리하게 되면 이 순서를 다시 정한다.

### ADR-8. 보상 기획 값: ScriptableObject 테이블

- **Context**: 7칸의 보상(젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30)은 밸런스에 따라 바뀐다. 프로젝트 규칙상 기획 값은 `Assets/07_Data`에 두고, 업그레이드도 `UpgradeSpecTableSO`를 쓴다.
- **Decision**: `AttendanceRewardTableSO`(`Assets/07_Data/AttendanceRewardTable.asset`)에 칸마다 `CurrencyType`과 수량을 둔다. `AttendanceManager`가 테이블을 `Currency` 목록으로 바꿔 서비스에 넘기고, 서비스는 보상을 스냅샷에 담아 돌려준다. 테이블이 없거나 7개가 아니면 시작할 때 예외를 낸다.
- **Alternatives**:
  - 코드 상수: 가장 빠르지만 값을 바꿀 때마다 코드를 고쳐야 하고 프로젝트 규칙과 맞지 않는다.
  - 서버에서 받기: 서버가 생기면 가능하다. 보상이 스냅샷에 들어 있으므로 화면은 고치지 않아도 된다.
- **Consequences**: 인스펙터에서 코드 수정 없이 밸런스를 바꾼다. 화면은 테이블이 아닌 스냅샷의 보상을 보므로, 보상의 출처가 바뀌어도 UI는 그대로다.

### ADR-9. 화면 갱신 시점: 창을 열 때와 수령할 때

- **Context**: 출석 창을 연 채 자정이 지나면 화면의 상태가 실제와 달라질 수 있다.
- **Decision**: 창을 열 때 들고 있던 스냅샷으로 먼저 그리고, 서비스에서 지금 시점의 스냅샷을 다시 받아 그린다. 수령할 때는 서비스가 지금 시각으로 다시 판정하고, 결과 스냅샷으로 다시 그린다. 창이 열려 있는 동안에는 날짜를 감시하지 않는다.
- **Alternatives**:
  - Update·코루틴으로 자정 감시: 자정 순간에 화면이 바뀌지만, 드문 상황을 위해 코드가 늘어난다.
- **Consequences**: 판정은 언제나 서비스가 지금 시각으로 하므로 잘못 받는 일은 없다. 오늘 받은 뒤 창을 연 채 자정이 지나면, 창을 다시 열어야 수령 버튼이 켜진다.

## 4. Out of Scope

- 게임 시작 때 출석 창 자동 열기
- HUD 출석 버튼의 알림 배지(RedDot)
- 연속 출석 보너스, 7일 이후 추가 보상
- 서버 시간 확인과 게임 서버 저장
- 시간을 앞당겨 미리 받는 것 막기(로컬 시간 기준의 한계)
- 상점·결제·광고 등 출석 밖에서 젬을 얻는 경로
- 출석 창 실시간 자정 감시(창을 연 채 날이 바뀌어도 자동으로 다시 그리지 않음)

## 5. 용어 정의

| 용어 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 출석 | Attendance, AttendanceManager | 하루에 한 번 출석 보상을 받는 기능과 그 기록 |
| 칸 | Slot1~Slot7, slotIndex | 출석 창의 1~7일차 자리. 코드에서는 0부터 센다. |
| 한 바퀴 | Attendance.DaysPerCycle | 1일차부터 7일차까지 7칸. 다 받으면 다음 날 1일차로 돌아간다. |
| 누적 출석 | ClaimedCount | 빠진 날과 관계없이 받은 칸 수만큼 진행하는 방식 |
| 받은 칸 수 | ClaimedCount | 처음부터 지금까지 받은 칸의 수. 바퀴가 돌아도 줄지 않는다. |
| 다음 칸 | NextSlotIndex | 다음에 받을 칸. `받은 칸 수 % 7` |
| 마지막 수령 날짜 | LastClaimDate | 마지막으로 보상을 받은 날짜(`yyyy-MM-dd`) |
| 칸 상태 | AttendanceSlotState | Claimed(받은 칸), Ready(오늘 받을 칸), Locked(아직 못 받는 칸) |
| 보상 | AttendanceReward | 한 칸의 재화 종류(CurrencyType)와 수량 |
| 보상 테이블 | AttendanceRewardTableSO | 7칸의 보상을 담은 기획 값 에셋(Assets/07_Data/AttendanceRewardTable.asset) |
| 수령 | ClaimAttendanceUseCase, TryClaim | 오늘 칸의 보상을 받는 일 |
| 출석 창 | UI_AttendancePopup | 출석 칸과 수령 버튼을 보이는 팝업 |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem | 게임 재화. 젬은 출석으로만 얻는다. |
| 황금 카피바라 | UpgradeType.AllPercent | 젬으로 사는 업그레이드. 모든 대미지를 퍼센트로 올린다. |
