# 출석 체크 이슈 분해

[prd.md](prd.md)를 수직 슬라이스로 나눈 이슈 목록이다. 이슈마다 데이터·서비스·Manager·UI·씬을 함께 만들어, 하나만 끝내도 화면에서 보여 줄 동작이 생긴다. 뒤 이슈는 앞 이슈의 결과 위에 쌓는다.

| 순서 | 이슈 | 화면에서 보이는 것 | 관련 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열어 7칸 보상 보기 | 출석 버튼으로 창이 열리고 칸마다 보상이 보인다 | US-1, ADR-4·5·8 |
| 2 | 오늘 출석 보상 받기 | 1일차를 받아 젬이 늘고 체크가 찍히며, 같은 날 다시 못 받는다 | US-2·3·4·7, ADR-3·4·5·6·7 |
| 3 | 다음 날 이어서 받기 | 날이 바뀌면 다음 칸을 받고, 빠진 날이 있어도 이어진다 | US-5, ADR-1·2·3·9 |
| 4 | 7일차를 받고 새 바퀴 시작 | 7칸이 모두 체크되고, 다음 날 1일차부터 다시 받는다 | US-6, ADR-1 |

## 표기

- **[EditMode]**: EditMode 테스트로 확인한다. 괄호 안은 그 조건을 확인하는 테스트 이름이다.
- **Play로 확인**: 씬·UI·입력·실제 저장이 얽혀 EditMode 테스트로 확인할 수 없는 것이다. GameScene은 로그인 계정이 있어야 하므로 LoginScene에서 로그인한 뒤 확인한다.
- 날짜가 바뀌는 확인은 Windows 날짜를 바꾸거나, PlayerPrefs의 `이메일_Attendance_ClaimedCount`·`이메일_Attendance_LastClaimDate` 값을 고쳐 준비한다.

---

## #1 출석 창을 열어 7칸 보상 보기

### 설명

HUD의 출석 버튼(AttendanceButton)을 누르면 출석 창(UI_AttendancePopup)이 열리고, 1~7일차 칸에 받을 보상의 종류·수량이 보인다. 닫기 버튼으로 닫는다. 이 이슈에서는 아직 보상을 받지 못하므로 모든 칸이 기본 모습이고 수령 버튼은 꺼져 있다.

만들 것:

- 보상 기획 값: `AttendanceReward`, `AttendanceRewardTableSO`, `Assets/07_Data/AttendanceRewardTable.asset`(젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30)
- 판정 결과: `AttendanceSlotState`, `AttendanceSnapshot`(칸 상태 7개, 보상 7개, 받을 수 있는지, 다음 칸)
- 서비스: `IAttendanceService.LoadAsync`(Awaitable), `LocalAttendanceService.LoadAsync` — 이 이슈에서는 모든 칸 Locked, 받을 수 없음
- `AttendanceManager`: 테이블 확인(없거나 7개가 아니면 예외), 로그인 계정으로 서비스 생성, `RefreshAsync`, `OnAttendanceChanged(AttendanceSnapshot)`
- `UI_AttendancePopup`: `Open`·`Close`, 스냅샷으로 칸 그리기(Day, Amount, Coin 그림)
- 씬: AttendanceManager를 `--- Manager ---` 아래에, 출석 창을 HUD의 마지막 자식으로 두고 꺼 둔다. AttendanceButton의 OnClick에 `UI_AttendancePopup.Open`을 건다.

### 완료 조건

**[EditMode]**

- Given 보상 7개(젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30)로 만든 서비스가 있고, When 상태를 불러오면, Then 스냅샷의 보상은 넘긴 순서 그대로 7개다. (`LocalAttendanceServiceTests.불러온_스냅샷의_보상은_넘긴_순서와_같다`)
- Given 보상이 1개뿐이고, When 서비스를 만들면, Then `ArgumentException`이 난다. (`LocalAttendanceServiceTests.보상이_일곱_개가_아니면_만들_수_없다`)
- Given 칸 상태나 보상이 7개가 아니고, When `AttendanceSnapshot`을 만들면, Then `ArgumentException`이 난다. (`AttendanceSnapshotTests.칸_상태나_보상이_일곱_개가_아니면_만들_수_없다`)

**Play로 확인**

- Given 로그인해 GameScene에 들어왔고, When AttendanceButton을 누르면, Then 출석 창이 HUD 위에 화면 전체로 열린다.
- Given 출석 창이 열렸고, When 칸을 보면, Then 1일차는 "1일차 / +10 젬"과 젬 그림, 3일차는 "3일차 / +500 골드"와 골드 그림, 7일차는 "+30 젬"이 보인다.
- Given 출석 창이 열렸고, When CloseButton을 누르면, Then 창이 닫히고, 다시 AttendanceButton을 누르면 또 열린다.
- Given 보상 테이블의 칸을 6개로 줄였고, When Play를 시작하면, Then AttendanceManager가 "보상이 7개 있어야 합니다" 예외를 Console에 낸다.
- Given 1080×2400 세로 화면에서, When 창을 열면, Then 칸·버튼·글자가 잘리거나 겹치지 않는다.

---

## #2 오늘 출석 보상 받기

### 설명

처음 출석하는 계정은 1일차 칸이 강조되고, 보상 수령을 누르면 젬 10이 잔액에 더해지고 그 칸에 체크가 찍힌다. 받은 뒤에는 수령 버튼이 꺼지고 "내일 다시 받을 수 있어요."가 보인다. 같은 날에는 앱을 다시 켜도 다시 받을 수 없고, 기록은 계정마다 따로 남는다. #1의 창과 스냅샷 위에 판정·수령·저장을 더한다.

만들 것:

- 규칙: `Attendance`(받은 칸 수, 마지막 수령 날짜, `CanClaim`, `GetSlotState`, `TryClaim`) — 수령 조건은 `오늘 > 마지막 수령 날짜`
- 저장: `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`(키 앞에 이메일, 날짜는 `yyyy-MM-dd`, 깨진 값만 기본값으로: 날짜가 깨지면 기록 없음, 칸 수가 음수면 0)
- 서비스: `LocalAttendanceService`가 저장소에서 불러와 칸 상태를 판정, `ClaimAsync`로 기록을 먼저 저장하고 받은 보상과 받은 뒤 스냅샷을 돌려줌
- 결과: `AttendanceClaimResult`, `AttendanceClaimFailReason`(AlreadyClaimed, NotLoaded)
- `AttendanceManager.ClaimAsync`, `ClaimAttendanceUseCase.ExecuteAsync`(성공하면 `CurrencyManager.Add`)
- `UI_AttendancePopup`: Highlight·Check 켜고 끄기, 수령 버튼(요청 중 잠금), Label·MessageText 문구, 받은 칸 체크 튕김(DOPunchScale)

### 완료 조건

**[EditMode]**

- Given 출석 기록이 없고, When 상태를 불러오면, Then 받을 수 있고 0번 칸은 Ready, 1번 칸은 Locked다. (`LocalAttendanceServiceTests.처음_불러오면_일일차가_받을_칸이다`, `AttendanceTests.한_번도_받지_않았으면_받을_수_있다`)
- Given 출석 기록이 없고, When 보상을 받으면, Then 젬 10을 돌려주고 받은 칸 수 1과 오늘 날짜가 저장된다. (`LocalAttendanceServiceTests.받으면_그_칸의_보상을_돌려주고_저장한다`)
- Given 오늘 1일차를 받았고, When 상태를 보면, Then 0번 칸은 Claimed, 1번 칸은 Locked이고 받을 수 없다. (`LocalAttendanceServiceTests.받은_뒤의_상태는_첫_칸이_체크되고_더_받을_수_없다`)
- Given 오늘 1일차를 받았고, When 같은 날 23시 59분에 다시 받으면, Then AlreadyClaimed로 실패하고 다시 저장하지 않는다. (`LocalAttendanceServiceTests.같은_날_두_번째_수령은_실패하고_저장하지_않는다`, `AttendanceTests.같은_날에는_두_번_받을_수_없다`)
- Given 받은 칸 수가 음수이고, When `Attendance`를 만들면, Then `ArgumentOutOfRangeException`이 난다. (`AttendanceTests.받은_칸_수가_음수면_만들_수_없다`)
- Given PlayerPrefs 저장소에 받은 칸 수 3과 날짜를 저장했고, When 같은 이메일로 불러오면, Then 같은 값이 나온다. (`PlayerPrefsAttendanceRepositoryTests.저장한_기록을_같은_이메일로_불러오면_같은_값이다`, 테스트용 이메일 키를 쓰고 끝나면 지운다)
- Given 날짜 문자열이 깨져 있거나 받은 칸 수가 음수로 저장되어 있고, When 불러오면, Then 깨진 값만 기본값으로 시작한다. 날짜가 깨졌으면 마지막 수령 날짜 없음, 받은 칸 수가 음수면 0이고, 깨지지 않은 값은 그대로다. (`PlayerPrefsAttendanceRepositoryTests.깨진_값이면_기록_없음으로_시작한다`, `칸_수만_음수로_저장되어_있으면_칸_수_0_날짜는_그대로_불러온다`, `날짜만_깨져_있으면_받은_칸_수는_유지하고_마지막_수령_날짜는_없다`, `저장된_날짜가_빈_문자열이면_기록_없음으로_불러온다`)
- Given 이메일 A로 저장했고, When 이메일 B로 불러오면, Then 기록이 없다. (`PlayerPrefsAttendanceRepositoryTests.다른_이메일의_기록은_불러오지_않는다`)

**Play로 확인**

- Given 처음 출석하는 계정으로 로그인했고, When 출석 창을 열면, Then 1일차 칸만 강조되고 수령 버튼에 "보상 수령", 안내에 "오늘 출석 보상을 받으세요."가 보인다.
- Given 1일차가 강조되어 있고, When 보상 수령을 누르면, Then HUD의 젬이 10 늘고, 1일차 칸에 체크가 튕기며 나타나고, 버튼이 꺼지며 "수령 완료"와 "내일 다시 받을 수 있어요."가 보인다.
- Given 1일차를 받아 젬이 10 있고, When 업그레이드 패널을 보면, Then 황금 카피바라(10젬)의 구매 버튼이 켜져 있고 사면 Lv1이 된다.
- Given 1일차가 강조되어 있고, When 보상 수령을 빠르게 여러 번 누르면, Then 젬은 10만 늘어난다.
- Given 오늘 받았고, When Play를 멈췄다가 다시 로그인해 창을 열면, Then 1일차 체크가 남아 있고 수령 버튼은 꺼져 있다.
- Given 계정 A로 오늘 받았고, When 처음 쓰는 계정 B로 로그인해 창을 열면, Then 1일차가 강조되고 받을 수 있다.

---

## #3 다음 날 이어서 받기

### 설명

날이 바뀌면(기기 현지 시각 자정) 다음 칸이 강조되고 그 칸의 보상을 받는다. 며칠 빠져도 처음으로 돌아가지 않고 다음 칸을 받는다(누적 출석). 기기 시각을 되돌려 마지막 수령 날짜보다 과거가 되면 받을 수 없다. #2의 수령 위에 여러 날에 걸친 진행을 더한다.

만들 것:

- `Attendance`: 다음 칸 `ClaimedCount % 7`, 받은 칸 수 앞의 칸은 Claimed·다음 칸은 Ready(받을 수 있을 때)·나머지는 Locked
- 수령 조건 `오늘 > 마지막 수령 날짜`가 하루 이상 지난 경우와 시각을 되돌린 경우에도 맞게 동작
- 화면 갱신: 창을 열 때 들고 있던 스냅샷으로 먼저 그리고 서비스에서 다시 받아 그림. 수령할 때는 서비스가 지금 시각으로 다시 판정(창을 연 채 날이 바뀐 경우)

### 완료 조건

**[EditMode]**

- Given 어제 1일차를 받았고, When 오늘 0시에 판정하면, Then 받을 수 있다. (`AttendanceTests.자정이_지나면_다시_받을_수_있다`)
- Given 오늘 1일차를 받았고, When 다음 날 받으면, Then 2일차 보상을 받고 받은 칸 수가 2가 된다. (`LocalAttendanceServiceTests.다음_날에는_이일차_보상을_받는다`)
- Given 2일차까지 받고 어제 마지막으로 받았고, When 오늘 칸 상태를 보면, Then 0·1번은 Claimed, 2번은 Ready, 3번부터는 Locked다. (`AttendanceTests.오늘_받을_칸만_Ready다`)
- Given 오늘 3일차를 받았고, When 칸 상태를 보면, Then 2번은 Claimed, 3번은 Locked다. (`AttendanceTests.오늘_받은_뒤에는_다음_칸이_잠긴다`)
- Given 3일차까지 받고 열흘 동안 들어오지 않았고, When 오늘 받으면, Then 4일차를 받아 받은 칸 수가 4가 된다. (`AttendanceTests.여러_날_빠져도_다음_칸을_받는다`)
- Given 오늘 받았고, When 기기 시각을 사흘 전으로 되돌려 판정하면, Then 받을 수 없다. (`AttendanceTests.시간을_되돌려_과거가_되면_받을_수_없다`)

**Play로 확인**

- Given 어제 1일차를 받은 계정이고, When 출석 창을 열면, Then 1일차는 체크, 2일차는 강조되고, 받으면 젬이 10 는다.
- Given 2일차까지 받은 계정이고 다음 날이 되었고, When 3일차를 받으면, Then 골드가 500 는다.
- Given 3일차까지 받고 며칠 뒤에 들어왔고, When 출석 창을 열면, Then 4일차가 강조된다.
- Given 오늘 받은 계정이고, When 기기 날짜를 하루 전으로 되돌려 창을 다시 열면, Then 수령 버튼이 꺼져 있다.
- Given 받지 않은 채 출석 창을 열어 두었고, When 기기 날짜가 다음 날로 바뀐 뒤 수령을 누르면, Then 지금 날짜로 판정해 받고, 결과에 맞게 칸이 다시 그려진다.

---

## #4 7일차를 받고 새 바퀴 시작

### 설명

7일차(젬 30)를 받은 날에는 7칸이 모두 체크된 채로 보이고, 다음 날 체크가 모두 지워지며 1일차부터 다시 받는다. #3의 여러 날 진행 위에 한 바퀴의 끝과 순환을 더한다.

만들 것:

- `Attendance.GetSlotState`: 이번 바퀴에서 받은 칸 수가 0이고 받은 적이 있으며 오늘 받을 수 없으면, 7칸 모두 Claimed
- `UI_AttendancePopup`: 방금 받은 칸을 `(다음 칸 + 6) % 7`로 구해 7일차(Slot7)의 체크도 튕기게 함

### 완료 조건

**[EditMode]**

- Given 오늘 7일차를 받았고, When 칸 상태를 보면, Then 0~6번이 모두 Claimed다. (`AttendanceTests.칠일차를_받은_날에는_일곱_칸이_모두_체크된다`)
- Given 어제 7일차를 받았고, When 오늘 칸 상태를 보면, Then 다음 칸은 0번이고 0번만 Ready, 나머지는 Locked다. (`AttendanceTests.칠일차를_받은_다음_날에는_일일차부터_다시_받는다`)
- Given 어제 6일차까지 받은 기록이 있고, When 오늘 받으면, Then 젬 30을 받고 다음 칸은 0번이 된다. (`LocalAttendanceServiceTests.저장된_기록으로_시작하면_이어서_받는다`)

**Play로 확인**

- Given 6일차까지 받은 계정이고 다음 날이 되었고, When 7일차를 받으면, Then 젬이 30 늘고 7일차 칸의 체크가 튕기며, 7칸이 모두 체크된다.
- Given 7일차를 받은 다음 날이고, When 출석 창을 열면, Then 체크가 모두 지워지고 1일차가 강조되며, 받으면 젬이 10 는다.
- Given 한 바퀴(1~7일차)를 모두 받아 젬 80을 모았고, When 황금 카피바라를 살 수 있는 만큼 사면, Then Lv3까지 오른다(10 + 15 + 22.5젬).
