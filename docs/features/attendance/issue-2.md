# 이슈 #2 오늘 출석 보상 받기

| 항목 | 내용 |
| --- | --- |
| 상태 | 구현됨(Green) |
| 기준 문서 | [issues.md](issues.md), [prd.md](prd.md), [spec.md](spec.md) |
| 앞 이슈 | [issue-1.md](issue-1.md) |

이 이슈의 코드는 #4까지 이미 구현되어 있다. 시그니처는 지금 선언에서 #2에 필요한 멤버만 골랐고, 다음 칸 이어받기(#3)와 새 바퀴(#4) 규칙은 적지 않았다. 승인 때 정한 것:

- `Attendance.GetSlotState`는 `slotIndex`가 0~6 밖이면 `ArgumentOutOfRangeException`을 던진다(기존(변경)). 지금은 음수를 넣으면 `Claimed`를 돌려주는 구멍이 있다.
- `PlayerPrefsAttendanceRepository` 생성자의 `email`과 `Save`의 `attendance`가 null이면 `ArgumentNullException`을 던진다(기존(변경)).

## 1. 시그니처

### 파일

| 파일 | 종류 | 상태 | 하는 일 |
| --- | --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | class | 기존(변경) | 받은 칸 수와 마지막 수령 날짜로 수령 규칙을 계산. `GetSlotState`의 범위 검사만 바뀜 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | interface | 기존(그대로) | 출석 기록 저장 약속 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | class | 기존(변경) | 계정별 PlayerPrefs 저장. null 인자 검사만 바뀜 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceClaimResult.cs` | class | 기존(그대로) | 수령 결과 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceClaimFailReason.cs` | enum | 기존(그대로) | 실패 이유(AlreadyClaimed, NotLoaded) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceService.cs` | interface | 기존(그대로) | 이 이슈에서 `ClaimAsync`를 씀 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/LocalAttendanceService.cs` | class | 기존(그대로) | 저장소에서 불러와 판정하고, 기록을 먼저 저장한 뒤 결과를 돌려줌 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | `SingletonBehaviour<AttendanceManager>` | 기존(그대로) | `ClaimAsync`로 서비스에 수령을 맡기고 스냅샷을 알림 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | class | 기존(그대로) | 성공하면 `CurrencyManager.Add`로 보상을 줌 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 기존(그대로) | 수령 버튼, 체크 튕김, 안내 문구 |

### 선언

```csharp
// 받은 칸 수와 마지막 수령 날짜로 출석 규칙을 계산하는 엔티티.
public class Attendance
{
    public const int DaysPerCycle = 7;
    public int ClaimedCount { get; }
    public DateTime? LastClaimDate { get; }
    public int NextSlotIndex { get; }

    public Attendance(int claimedCount, DateTime? lastClaimDate);
    public bool CanClaim(DateTime now);
    public AttendanceSlotState GetSlotState(int slotIndex, DateTime now);
    public bool TryClaim(DateTime now);
}

// 출석 기록을 저장하고 불러오는 약속.
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}

// 출석 기록을 PlayerPrefs에 저장하고 불러오는 구현. 키 앞에 이메일을 붙여 계정마다 따로 저장한다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);
    public void Save(Attendance attendance);
    public Attendance Load();
}

// 출석 보상 수령의 결과.
public class AttendanceClaimResult
{
    public bool IsSuccess { get; }
    public AttendanceClaimFailReason? FailReason { get; }
    public Currency Reward { get; }
    public AttendanceSnapshot Snapshot { get; }

    public static AttendanceClaimResult Success(Currency reward, AttendanceSnapshot snapshot);
    public static AttendanceClaimResult Fail(AttendanceClaimFailReason reason, AttendanceSnapshot snapshot);
}

// 아래를 이 이슈에서 쓴다.
Awaitable<AttendanceClaimResult> IAttendanceService.ClaimAsync();
Awaitable<AttendanceClaimResult> LocalAttendanceService.ClaimAsync();
Awaitable<AttendanceClaimResult> AttendanceManager.ClaimAsync();
bool ClaimAttendanceUseCase.CanExecute();
Awaitable<AttendanceClaimResult> ClaimAttendanceUseCase.ExecuteAsync();
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Attendance` 생성자 | 받은 칸 수가 음수면 `ArgumentOutOfRangeException` |
| `Attendance.TryClaim` | 오늘 이미 받았으면 바꾸지 않고 `false` |
| `Attendance.GetSlotState` | **(변경)** `slotIndex`가 0~6 밖이면 `ArgumentOutOfRangeException` |
| `PlayerPrefsAttendanceRepository` 생성자 | **(변경)** `email`이 null이면 `ArgumentNullException` |
| `PlayerPrefsAttendanceRepository.Save` | **(변경)** `attendance`가 null이면 `ArgumentNullException` |
| `PlayerPrefsAttendanceRepository.Load` | 날짜가 깨졌으면 기록 없음, 칸 수가 음수면 0으로 불러옴(예외 없음) |
| `LocalAttendanceService.ClaimAsync` | 같은 날 다시 받으면 `Fail(AlreadyClaimed)`, 저장하지 않음 |
| `AttendanceManager.ClaimAsync` | 서비스가 없으면 `Fail(NotLoaded)` |
| `ClaimAttendanceUseCase.ExecuteAsync` | 스냅샷이 없으면 `Fail(NotLoaded)`, 실패하면 재화를 주지 않음 |

테스트 경로:

- `Attendance`는 날짜를 인자로 넘겨 만든다.
- `LocalAttendanceService`는 메모리 가짜 저장소와 `() => 고정 시각` 시계를 넣어 만들고, `GetAwaiter().GetResult()`로 읽는다.
- PlayerPrefs 저장소는 테스트용 이메일 키를 쓰고 끝나면 지운다.
- `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_AttendancePopup`은 싱글톤과 화면에 묶여 있어 Play로 확인한다.

### 테스트 파일

| 테스트 파일 | 대상 타입 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | Attendance | 기존에 더함 |
| `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` | PlayerPrefsAttendanceRepository | 기존에 더함 |
| `Assets/01_Script/Tests/Editor/Attendance/LocalAttendanceServiceTests.cs` | LocalAttendanceService | 기존에 더함 |

## 2. 테스트 시나리오

줄 끝의 화살표는 그 시나리오를 확인하는 기존 테스트다. 「더함」은 아직 테스트가 없어 다음 단계(tdd-red)에서 쓸 것이다.

### 정상
- [x] [정상] Attendance.TryClaim — 기록이 없을 때 받으면 true를 돌려주고 받은 칸 수가 1, 마지막 수령 날짜가 오늘이 된다 → `AttendanceTests.기록이_없을_때_받으면_true를_돌려주고_받은_칸_수가_1_마지막_수령_날짜가_오늘이_된다` (이미 구현된 동작이라 처음부터 통과)
- [x] [정상] Attendance.CanClaim — 한 번도 받지 않았으면 받을 수 있다 → `AttendanceTests.한_번도_받지_않았으면_받을_수_있다` (기존)
- [x] [정상] LocalAttendanceService.LoadAsync — 기록이 없는 저장소로 불러오면 받을 수 있고 0번 칸은 Ready, 1번 칸은 Locked다 → `LocalAttendanceServiceTests.처음_불러오면_일일차가_받을_칸이다` (기존)
- [x] [정상] LocalAttendanceService.ClaimAsync — 기록이 없을 때 받으면 젬 10을 돌려주고 받은 칸 수 1과 오늘 날짜가 저장된다 → `LocalAttendanceServiceTests.받으면_그_칸의_보상을_돌려주고_저장한다` (기존)
- [x] [정상] LocalAttendanceService.ClaimAsync — 오늘 1일차를 받은 뒤의 스냅샷은 0번 칸 Claimed, 1번 칸 Locked이고 받을 수 없다 → `LocalAttendanceServiceTests.받은_뒤의_상태는_첫_칸이_체크되고_더_받을_수_없다` (기존)
- [x] [정상] PlayerPrefsAttendanceRepository.Load — 받은 칸 수 3과 날짜를 저장한 뒤 같은 이메일로 불러오면 같은 값이다 → `PlayerPrefsAttendanceRepositoryTests.저장한_기록을_같은_이메일로_불러오면_같은_값이다` (기존)
- [x] [정상] PlayerPrefsAttendanceRepository.Save — 15시 30분이 붙은 날짜를 마지막 수령 날짜로 저장하면 PlayerPrefs의 `이메일_Attendance_LastClaimDate`는 `"2026-12-08"`이다 → `PlayerPrefsAttendanceRepositoryTests.시각이_있는_날짜를_저장하면_PlayerPrefs의_날짜는_yyyy_MM_dd_형식이다` (이미 구현된 동작이라 처음부터 통과)

### 경계
- [x] [경계] Attendance.TryClaim — 오늘 한 번 받은 뒤 같은 날 23시 59분에 다시 받으면 false를 돌려주고 받은 칸 수는 1 그대로다 → `AttendanceTests.같은_날에는_두_번_받을_수_없다` (기존)
- [x] [경계] LocalAttendanceService.ClaimAsync — 오늘 1일차를 받은 뒤 같은 날 23시 59분에 다시 받으면 AlreadyClaimed로 실패한다 → `LocalAttendanceServiceTests.같은_날_23시_59분에_다시_받으면_AlreadyClaimed로_실패한다` (이미 구현된 동작이라 처음부터 통과. 기존 서비스 테스트는 같은 시각에 다시 받는다)
- [x] [경계] Attendance.GetSlotState — 칸 번호가 0이면 예외 없이 상태를 돌려준다 → `AttendanceTests.칸_번호가_0이면_예외_없이_상태를_돌려준다` (이미 구현된 동작이라 처음부터 통과)
- [x] [경계] Attendance.GetSlotState — 칸 번호가 6이면 예외 없이 상태를 돌려준다 → `AttendanceTests.칸_번호가_6이면_예외_없이_상태를_돌려준다` (이미 구현된 동작이라 처음부터 통과)
- [x] [경계] LocalAttendanceService.ClaimAsync — 받은 칸 수 2에 어제 날짜의 기록이 있으면 오늘 받을 때 골드 500(3일차 보상)을 돌려준다 → `LocalAttendanceServiceTests.받은_칸_수_2에_어제_날짜의_기록이_있으면_오늘_받을_때_골드_500을_돌려준다` (이미 구현된 동작이라 처음부터 통과)

### 예외
- [x] [예외] Attendance 생성자 — 받은 칸 수가 음수면 ArgumentOutOfRangeException을 던진다 → `AttendanceTests.받은_칸_수가_음수면_만들_수_없다` (기존)
- [x] [예외] Attendance.GetSlotState — 칸 번호가 음수면 ArgumentOutOfRangeException을 던진다 → `AttendanceTests.칸_번호가_음수면_ArgumentOutOfRangeException을_던진다`
- [x] [예외] Attendance.GetSlotState — 칸 번호가 7이면 ArgumentOutOfRangeException을 던진다 → `AttendanceTests.칸_번호가_7이면_ArgumentOutOfRangeException을_던진다`
- [x] [예외] LocalAttendanceService.ClaimAsync — 같은 날 두 번째 수령은 AlreadyClaimed로 실패하고 다시 저장하지 않는다 → `LocalAttendanceServiceTests.같은_날_두_번째_수령은_실패하고_저장하지_않는다` (기존)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 날짜 문자열이 깨져 있으면 마지막 수령 날짜 없음으로 불러온다 → `PlayerPrefsAttendanceRepositoryTests.깨진_값이면_기록_없음으로_시작한다` (기존, 칸 수와 날짜를 한 테스트에서 함께 확인)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 받은 칸 수가 음수로 저장되어 있으면 0으로 불러온다 → `PlayerPrefsAttendanceRepositoryTests.깨진_값이면_기록_없음으로_시작한다` (기존, 위와 같은 테스트)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 이메일 A로 저장하고 이메일 B로 불러오면 기록이 없다 → `PlayerPrefsAttendanceRepositoryTests.다른_이메일의_기록은_불러오지_않는다` (기존)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 날짜는 정상이고 받은 칸 수만 음수로 저장되어 있으면 받은 칸 수 0, 날짜는 그대로 불러온다 → `PlayerPrefsAttendanceRepositoryTests.칸_수만_음수로_저장되어_있으면_칸_수_0_날짜는_그대로_불러온다` (이미 구현된 동작이라 처음부터 통과)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 받은 칸 수는 3이고 날짜만 깨져 있으면 받은 칸 수 3은 유지하고 마지막 수령 날짜는 없다 → `PlayerPrefsAttendanceRepositoryTests.날짜만_깨져_있으면_받은_칸_수는_유지하고_마지막_수령_날짜는_없다` (이미 구현된 동작이라 처음부터 통과)
- [x] [예외] PlayerPrefsAttendanceRepository.Load — 저장된 날짜가 빈 문자열이면 기록 없음으로 불러온다 → `PlayerPrefsAttendanceRepositoryTests.저장된_날짜가_빈_문자열이면_기록_없음으로_불러온다` (이미 구현된 동작이라 처음부터 통과)
- [x] [예외] PlayerPrefsAttendanceRepository 생성자 — 이메일이 null이면 ArgumentNullException을 던진다 → `PlayerPrefsAttendanceRepositoryTests.이메일이_null이면_ArgumentNullException을_던진다`
- [x] [예외] PlayerPrefsAttendanceRepository.Save — 출석 기록이 null이면 ArgumentNullException을 던진다 → `PlayerPrefsAttendanceRepositoryTests.출석_기록이_null이면_ArgumentNullException을_던진다`

## 3. 완료 조건 대조

| 완료 조건 ([EditMode]) | 시나리오 | 비고 |
| --- | --- | --- |
| Given 출석 기록이 없고, When 상태를 불러오면, Then 받을 수 있고 0번 칸은 Ready, 1번 칸은 Locked다. | [정상] LocalAttendanceService.LoadAsync — 기록이 없는 저장소로 불러오면 … / [정상] Attendance.CanClaim — 한 번도 받지 않았으면 받을 수 있다 | 기존 테스트: `LocalAttendanceServiceTests.처음_불러오면_일일차가_받을_칸이다`, `AttendanceTests.한_번도_받지_않았으면_받을_수_있다` |
| Given 출석 기록이 없고, When 보상을 받으면, Then 젬 10을 돌려주고 받은 칸 수 1과 오늘 날짜가 저장된다. | [정상] LocalAttendanceService.ClaimAsync — 기록이 없을 때 받으면 젬 10을 돌려주고 … | 기존 테스트: `LocalAttendanceServiceTests.받으면_그_칸의_보상을_돌려주고_저장한다` |
| Given 오늘 1일차를 받았고, When 상태를 보면, Then 0번 칸은 Claimed, 1번 칸은 Locked이고 받을 수 없다. | [정상] LocalAttendanceService.ClaimAsync — 오늘 1일차를 받은 뒤의 스냅샷은 … | 기존 테스트: `LocalAttendanceServiceTests.받은_뒤의_상태는_첫_칸이_체크되고_더_받을_수_없다` |
| Given 오늘 1일차를 받았고, When 같은 날 23시 59분에 다시 받으면, Then AlreadyClaimed로 실패하고 다시 저장하지 않는다. | [경계] LocalAttendanceService.ClaimAsync — … 같은 날 23시 59분에 다시 받으면 AlreadyClaimed로 실패한다 / [예외] LocalAttendanceService.ClaimAsync — 같은 날 두 번째 수령은 … 다시 저장하지 않는다 / [경계] Attendance.TryClaim — … 23시 59분에 다시 받으면 false | 기존 테스트: `LocalAttendanceServiceTests.같은_날_두_번째_수령은_실패하고_저장하지_않는다`(같은 시각), `AttendanceTests.같은_날에는_두_번_받을_수_없다`(23시 59분). 서비스의 23시 59분은 더함 |
| Given 받은 칸 수가 음수이고, When `Attendance`를 만들면, Then `ArgumentOutOfRangeException`이 난다. | [예외] Attendance 생성자 — 받은 칸 수가 음수면 … | 기존 테스트: `AttendanceTests.받은_칸_수가_음수면_만들_수_없다` |
| Given PlayerPrefs 저장소에 받은 칸 수 3과 날짜를 저장했고, When 같은 이메일로 불러오면, Then 같은 값이 나온다. | [정상] PlayerPrefsAttendanceRepository.Load — 받은 칸 수 3과 날짜를 저장한 뒤 … | 기존 테스트: `PlayerPrefsAttendanceRepositoryTests.저장한_기록을_같은_이메일로_불러오면_같은_값이다` |
| Given 날짜 문자열이 깨져 있거나 받은 칸 수가 음수로 저장되어 있고, When 불러오면, Then 기록 없음·받은 칸 수 0으로 시작한다. | [예외] PlayerPrefsAttendanceRepository.Load — 날짜 문자열이 깨져 있으면 … / 받은 칸 수가 음수로 저장되어 있으면 … | 기존 테스트: `PlayerPrefsAttendanceRepositoryTests.깨진_값이면_기록_없음으로_시작한다` |
| Given 이메일 A로 저장했고, When 이메일 B로 불러오면, Then 기록이 없다. | [예외] PlayerPrefsAttendanceRepository.Load — 이메일 A로 저장하고 이메일 B로 불러오면 … | 기존 테스트: `PlayerPrefsAttendanceRepositoryTests.다른_이메일의_기록은_불러오지_않는다` |

시나리오가 없는 완료 조건은 없다. 완료 조건을 확인하려고 더한 시나리오는 1개다(서비스의 23시 59분).

ac-verifier 검증(Green 뒤)에서 완료 조건 2와 7이 부분 충족이었다. 조건 2는 1일차·2일차 보상이 같아 칸 번호를 구별하지 못했고, 조건 7은 두 값을 한꺼번에 깨뜨려 한쪽만 깨진 경우를 확인하지 못했다. 사람이 고른 5개를 더했다. 날짜만 깨졌을 때 받은 칸 수는 지금 구현대로 유지한다(이미 받은 출석을 잃지 않기 위해).

| 완료 조건 | 더한 시나리오 |
| --- | --- |
| 2. 처음 받으면 그 칸의 보상을 돌려준다 | [경계] 받은 칸 수 2의 기록으로 받으면 골드 500 |
| 6. 저장하고 같은 이메일로 불러오면 같은 값 | [정상] 저장한 날짜는 yyyy-MM-dd 형식 |
| 7. 깨진 값이면 기록 없음·0 | [예외] 칸 수만 음수 / 날짜만 깨짐 / 날짜가 빈 문자열 |

완료 조건 밖 시나리오:
- [정상] Attendance.TryClaim — 기록이 없을 때 받으면 true를 돌려주고 받은 칸 수가 1, 마지막 수령 날짜가 오늘이 된다
- [경계] Attendance.GetSlotState — 칸 번호가 0이면 / 6이면 예외 없이 상태를 돌려준다
- [예외] Attendance.GetSlotState — 칸 번호가 음수면 / 7이면 ArgumentOutOfRangeException을 던진다
- [예외] PlayerPrefsAttendanceRepository 생성자 — 이메일이 null이면 ArgumentNullException을 던진다
- [예외] PlayerPrefsAttendanceRepository.Save — 출석 기록이 null이면 ArgumentNullException을 던진다

## 4. Play로 확인

issues.md #2에서 옮김:

- [ ] Given 처음 출석하는 계정으로 로그인했고, When 출석 창을 열면, Then 1일차 칸만 강조되고 수령 버튼에 "보상 수령", 안내에 "오늘 출석 보상을 받으세요."가 보인다.
- [ ] Given 1일차가 강조되어 있고, When 보상 수령을 누르면, Then HUD의 젬이 10 늘고, 1일차 칸에 체크가 튕기며 나타나고, 버튼이 꺼지며 "수령 완료"와 "내일 다시 받을 수 있어요."가 보인다.
- [ ] Given 1일차를 받아 젬이 10 있고, When 업그레이드 패널을 보면, Then 황금 카피바라(10젬)의 구매 버튼이 켜져 있고 사면 Lv1이 된다.
- [ ] Given 1일차가 강조되어 있고, When 보상 수령을 빠르게 여러 번 누르면, Then 젬은 10만 늘어난다.
- [ ] Given 오늘 받았고, When Play를 멈췄다가 다시 로그인해 창을 열면, Then 1일차 체크가 남아 있고 수령 버튼은 꺼져 있다.
- [ ] Given 계정 A로 오늘 받았고, When 처음 쓰는 계정 B로 로그인해 창을 열면, Then 1일차가 강조되고 받을 수 있다.

시그니처의 실패 표에서 화면으로 닿지 않는 것(스냅샷이나 서비스가 없을 때의 `AttendanceManager.ClaimAsync`·`ClaimAttendanceUseCase.ExecuteAsync`의 `NotLoaded`)은 수령 버튼으로 일으킬 수 없다. Play 항목으로 만들지 않고 5단계 ac-verifier가 코드를 읽어 확인한다.
