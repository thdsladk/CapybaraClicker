# 이슈 #1 출석 창을 열어 7칸 보상 보기

| 항목 | 내용 |
| --- | --- |
| 상태 | 구현됨(Green) |
| 기준 문서 | [issues.md](issues.md), [prd.md](prd.md), [spec.md](spec.md) |
| 앞 이슈 | 없음 |

이 이슈의 코드는 #2~#4까지 이미 구현되어 있다. 시그니처는 지금 선언에서 #1에 필요한 멤버만 골랐고, #2 이후 멤버(`ClaimAsync`, 수령 버튼 처리)는 적지 않았다. 승인 때 정한 두 가지:

- issues.md #1의 "LoadAsync는 모든 칸 Locked"는 #2에서 사라지는 중간 상태라 시나리오로 만들지 않는다.
- `AttendanceSnapshot`·`LocalAttendanceService` 생성자에서 null 인자는 `Upgrade`처럼 `ArgumentNullException`을 던지도록 바꾼다(기존(변경)).

## 1. 시그니처

### 파일

| 파일 | 종류 | 상태 | 하는 일 |
| --- | --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | `[Serializable]` class | 기존(그대로) | 한 칸의 보상 기획 값 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | ScriptableObject | 기존(그대로) | 7칸 보상 테이블 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSlotState.cs` | enum | 기존(그대로) | 칸 상태 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSnapshot.cs` | class | 기존(변경) | 판정이 끝난 불변 상태. null 인자 예외만 바뀜 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceService.cs` | interface | 기존(그대로) | 출석 서비스 약속. #1에서는 `LoadAsync`만 씀 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/LocalAttendanceService.cs` | class | 기존(변경) | 기기 시각으로 판정하는 서비스. null 인자 예외만 바뀜 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | `SingletonBehaviour<AttendanceManager>` | 기존(그대로) | 테이블 확인, 서비스 생성, 스냅샷 보관과 알림 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 기존(그대로) | 창 열기·닫기, 스냅샷으로 칸 그리기 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 에셋 | 기존(그대로) | 젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30 |

### AttendanceReward

```csharp
// 출석 한 칸의 보상 기획 값. 재화 종류와 수량을 가진다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public Currency ToCurrency();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `ToCurrency` | `_type`이 정의되지 않은 종류이면 `ArgumentOutOfRangeException` |
| `ToCurrency` | `_amount`가 음수·NaN·무한대이면 `ArgumentOutOfRangeException`(Currency 생성자가 던짐) |

테스트 경로: 직렬화 필드만 있으므로 `UpgradeTests.CreateSpec`처럼 `JsonUtility.FromJson<AttendanceReward>`로 만든다.
패턴과 다른 점: `UpgradeSpec`은 값마다 읽기 전용 프로퍼티가 있지만, 이 타입은 `ToCurrency()` 하나만 내준다. 쓰는 쪽이 필요로 하는 것이 종류와 수량을 묶은 `Currency`뿐이고, 검증도 `Currency` 생성자에 맡기기 때문이다.

### AttendanceRewardTableSO

```csharp
// 출석 7칸의 보상(AttendanceReward) 목록을 담는 테이블 에셋. Inspector에서 채우고 코드에서는 읽기만 한다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards;

    public IReadOnlyList<AttendanceReward> Rewards { get; }
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Rewards` | 없음. 개수 검사는 `AttendanceManager.OnAwake`가 한다(`UpgradeSpecTableSO`와 같음) |

테스트 경로: 에셋의 7개 값은 Play로 확인한다.

### AttendanceSlotState

```csharp
// 출석 창 한 칸의 상태.
public enum AttendanceSlotState
{
    Claimed,
    Ready,
    Locked,
}
```

### AttendanceSnapshot

```csharp
// 출석 서비스가 판정을 마친 뒤 돌려주는 읽기 전용 출석 상태. 화면은 이 값만 보고 그린다.
public class AttendanceSnapshot
{
    public AttendanceSnapshot(IReadOnlyList<AttendanceSlotState> slotStates, IReadOnlyList<Currency> rewards, bool canClaim, int nextSlotIndex);

    public IReadOnlyList<AttendanceSlotState> SlotStates { get; }
    public IReadOnlyList<Currency> Rewards { get; }
    public bool CanClaim { get; }
    public int NextSlotIndex { get; }
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | `slotStates`나 `rewards`가 null이면 `ArgumentNullException` **(변경)** |
| 생성자 | `slotStates`나 `rewards`의 개수가 7이 아니면 `ArgumentException` |
| 생성자 | `nextSlotIndex`가 0~6 밖이면 `ArgumentOutOfRangeException` |

테스트 경로: 배열을 넘겨 바로 만든다.
패턴: `IReadOnlyUpgrade`의 역할(UI에는 읽기만 내준다)을 불변 클래스로 맡는다.

### IAttendanceService

```csharp
// 출석 상태를 판정하고 보상 수령을 기록하는 출석 서비스의 약속.
public interface IAttendanceService
{
    Awaitable<AttendanceSnapshot> LoadAsync();
    // ClaimAsync는 #2에서 쓴다.
}
```

### LocalAttendanceService

```csharp
// 기기 시각으로 출석을 판정하고 저장소에 기록하는 IAttendanceService 구현.
public class LocalAttendanceService : IAttendanceService
{
    public LocalAttendanceService(IAttendanceRepository repository, IReadOnlyList<Currency> rewards, Func<DateTime> now);

    public Awaitable<AttendanceSnapshot> LoadAsync();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | `repository`나 `now`가 null이면 `ArgumentNullException` |
| 생성자 | `rewards`가 null이면 `ArgumentNullException` **(변경)** |
| 생성자 | `rewards`의 개수가 7이 아니면 `ArgumentException` |
| `LoadAsync` | 실패하지 않는다. 바로 끝난 `Awaitable`을 돌려준다 |

테스트 경로: 메모리 가짜 저장소와 `() => 고정 시각` 람다를 넣어 만들고, `LoadAsync().GetAwaiter().GetResult()`로 읽는다.

### AttendanceManager

```csharp
// 출석의 창구가 되는 싱글톤. 판정과 기록은 출석 서비스에 맡기고 스냅샷을 들고 있다가 바뀌면 알린다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    public AttendanceSnapshot Snapshot { get; }
    public event Action<AttendanceSnapshot> OnAttendanceChanged;

    protected override void OnAwake();
    public Awaitable RefreshAsync();
    // ClaimAsync는 #2에서 쓴다.
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnAwake` | `_rewardTable`이 없으면 `InvalidOperationException` |
| `OnAwake` | 보상이 7개가 아니면 `InvalidOperationException` |
| `OnAwake` | 로그인하지 않았으면 경고하고 LoginScene을 연다. 서비스를 만들지 않는다 |
| `RefreshAsync` | 서비스가 없으면 아무것도 하지 않는다(`Snapshot`은 null 그대로, 이벤트 없음) |

테스트 경로: MonoBehaviour 싱글톤이고 `AccountManager`에 묶여 있어 Play로만 확인한다.

### UI_AttendancePopup

```csharp
// 출석 창을 그리는 UI 클래스. AttendanceManager의 스냅샷으로 칸마다 보상과 상태를 보인다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Transform[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    public void Open();
    public void Close();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 그리기 | `Snapshot`이 null이면 칸을 그리지 않고 수령 버튼만 끈다 |

테스트 경로: UI라 Play로만 확인한다.

### 테스트 파일

| 테스트 파일 | 대상 타입 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTests.cs` | AttendanceReward | 새로 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceSnapshotTests.cs` | AttendanceSnapshot | 기존에 더함 |
| `Assets/01_Script/Tests/Editor/Attendance/LocalAttendanceServiceTests.cs` | LocalAttendanceService | 기존에 더함 |

## 2. 테스트 시나리오

줄 끝의 화살표는 그 시나리오를 확인하는 테스트다. `[x]`는 테스트가 통과함, `[ ]`와 「Red」는 지금 실패함을 뜻한다. 「(기존)」은 이 이슈 전부터 있던 테스트에 이은 것이다.

### 정상
- [x] [정상] LocalAttendanceService.LoadAsync — 보상 7개(젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30)를 넘겨 만들고 불러오면 스냅샷의 보상이 같은 순서 7개다 → `LocalAttendanceServiceTests.불러온_스냅샷의_보상은_넘긴_순서와_같다` (기존)
- [x] [정상] LocalAttendanceService.LoadAsync — 기록이 없는 저장소로 만들고 불러오면 스냅샷의 칸 상태가 7개다 → `LocalAttendanceServiceTests.기록이_없는_저장소로_만들고_불러오면_스냅샷의_칸_상태가_7개다`
- [x] [정상] AttendanceSnapshot 생성자 — 칸 상태 7개, 보상 7개, 받을 수 있음, 다음 칸 0을 넘기면 넘긴 값을 그대로 내준다 → `AttendanceSnapshotTests.칸_상태_7개_보상_7개_받을_수_있음_다음_칸_0을_넘기면_넘긴_값을_그대로_내준다`
- [x] [정상] AttendanceReward.ToCurrency — 종류가 Gem이고 수량이 10이면 젬 10을 돌려준다 → `AttendanceRewardTests.종류가_Gem이고_수량이_10이면_젬_10을_돌려준다`

### 경계
- [x] [경계] AttendanceSnapshot 생성자 — 다음 칸이 마지막 칸인 6이면 만들어진다 → `AttendanceSnapshotTests.다음_칸이_마지막_칸인_6이면_만들어진다`
- [x] [경계] AttendanceReward.ToCurrency — 수량이 0이면 0인 재화를 돌려준다 → `AttendanceRewardTests.수량이_0이면_0인_재화를_돌려준다`

### 예외
- [x] [예외] AttendanceSnapshot 생성자 — 칸 상태가 null이면 ArgumentNullException을 던진다 → `AttendanceSnapshotTests.칸_상태가_null이면_ArgumentNullException을_던진다`
- [x] [예외] AttendanceSnapshot 생성자 — 보상이 null이면 ArgumentNullException을 던진다 → `AttendanceSnapshotTests.보상이_null이면_ArgumentNullException을_던진다`
- [x] [예외] AttendanceSnapshot 생성자 — 칸 상태가 6개면 ArgumentException을 던진다 → `AttendanceSnapshotTests.칸_상태나_보상이_일곱_개가_아니면_만들_수_없다` (기존)
- [x] [예외] AttendanceSnapshot 생성자 — 보상이 6개면 ArgumentException을 던진다 → `AttendanceSnapshotTests.칸_상태나_보상이_일곱_개가_아니면_만들_수_없다` (기존)
- [x] [예외] AttendanceSnapshot 생성자 — 다음 칸이 음수면 ArgumentOutOfRangeException을 던진다 → `AttendanceSnapshotTests.다음_칸이_음수면_ArgumentOutOfRangeException을_던진다`
- [x] [예외] AttendanceSnapshot 생성자 — 다음 칸이 7이면 ArgumentOutOfRangeException을 던진다 → `AttendanceSnapshotTests.다음_칸이_7이면_ArgumentOutOfRangeException을_던진다`
- [x] [예외] LocalAttendanceService 생성자 — 보상이 1개면 ArgumentException을 던진다 → `LocalAttendanceServiceTests.보상이_일곱_개가_아니면_만들_수_없다` (기존)
- [x] [예외] LocalAttendanceService 생성자 — 보상이 null이면 ArgumentNullException을 던진다 → `LocalAttendanceServiceTests.보상이_null이면_ArgumentNullException을_던진다`
- [x] [예외] LocalAttendanceService 생성자 — 저장소가 null이면 ArgumentNullException을 던진다 → `LocalAttendanceServiceTests.저장소가_null이면_ArgumentNullException을_던진다`
- [x] [예외] LocalAttendanceService 생성자 — 시계가 null이면 ArgumentNullException을 던진다 → `LocalAttendanceServiceTests.시계가_null이면_ArgumentNullException을_던진다`
- [x] [예외] AttendanceReward.ToCurrency — 수량이 음수면 ArgumentOutOfRangeException을 던진다 → `AttendanceRewardTests.수량이_음수면_ArgumentOutOfRangeException을_던진다`
- [x] [예외] AttendanceReward.ToCurrency — 종류가 정의되지 않은 Count면 ArgumentOutOfRangeException을 던진다 → `AttendanceRewardTests.종류가_정의되지_않은_Count면_ArgumentOutOfRangeException을_던진다`

## 3. 완료 조건 대조

| 완료 조건 ([EditMode]) | 시나리오 | 비고 |
| --- | --- | --- |
| Given 보상 7개(젬 10·젬 10·골드 500·젬 10·젬 10·젬 10·젬 30)로 만든 서비스가 있고, When 상태를 불러오면, Then 스냅샷의 보상은 넘긴 순서 그대로 7개다. | [정상] LocalAttendanceService.LoadAsync — 보상 7개를 넘겨 만들고 불러오면 스냅샷의 보상이 같은 순서 7개다 | 기존 테스트: `LocalAttendanceServiceTests.불러온_스냅샷의_보상은_넘긴_순서와_같다` |
| Given 보상이 1개뿐이고, When 서비스를 만들면, Then `ArgumentException`이 난다. | [예외] LocalAttendanceService 생성자 — 보상이 1개면 ArgumentException을 던진다 | 기존 테스트: `LocalAttendanceServiceTests.보상이_일곱_개가_아니면_만들_수_없다` |
| Given 칸 상태나 보상이 7개가 아니고, When `AttendanceSnapshot`을 만들면, Then `ArgumentException`이 난다. | [예외] AttendanceSnapshot 생성자 — 칸 상태가 6개면 ArgumentException을 던진다 / 보상이 6개면 ArgumentException을 던진다 | 기존 테스트: `AttendanceSnapshotTests.칸_상태나_보상이_일곱_개가_아니면_만들_수_없다`(두 시나리오를 한 테스트에서 확인) |

시나리오가 없는 완료 조건은 없다(더함 0개).

완료 조건 밖 시나리오:
- [정상] LocalAttendanceService.LoadAsync — 기록이 없는 저장소로 만들고 불러오면 스냅샷의 칸 상태가 7개다
- [정상] AttendanceSnapshot 생성자 — 칸 상태 7개, 보상 7개, 받을 수 있음, 다음 칸 0을 넘기면 넘긴 값을 그대로 내준다
- [정상] AttendanceReward.ToCurrency — 종류가 Gem이고 수량이 10이면 젬 10을 돌려준다
- [경계] AttendanceSnapshot 생성자 — 다음 칸이 마지막 칸인 6이면 만들어진다
- [경계] AttendanceReward.ToCurrency — 수량이 0이면 0인 재화를 돌려준다
- [예외] AttendanceSnapshot 생성자 — 칸 상태가 null이면 / 보상이 null이면 ArgumentNullException을 던진다
- [예외] AttendanceSnapshot 생성자 — 다음 칸이 음수면 / 7이면 ArgumentOutOfRangeException을 던진다
- [예외] LocalAttendanceService 생성자 — 보상이 null이면 / 저장소가 null이면 / 시계가 null이면 ArgumentNullException을 던진다
- [예외] AttendanceReward.ToCurrency — 수량이 음수면 / 종류가 정의되지 않은 Count면 ArgumentOutOfRangeException을 던진다

## 4. Play로 확인

issues.md #1에서 옮김:

- [ ] Given 로그인해 GameScene에 들어왔고, When AttendanceButton을 누르면, Then 출석 창이 HUD 위에 화면 전체로 열린다.
- [ ] Given 출석 창이 열렸고, When 칸을 보면, Then 1일차는 "1일차 / +10 젬"과 젬 그림, 3일차는 "3일차 / +500 골드"와 골드 그림, 7일차는 "+30 젬"이 보인다.
- [ ] Given 출석 창이 열렸고, When CloseButton을 누르면, Then 창이 닫히고, 다시 AttendanceButton을 누르면 또 열린다.
- [ ] Given 보상 테이블의 칸을 6개로 줄였고, When Play를 시작하면, Then AttendanceManager가 "보상이 7개 있어야 합니다" 예외를 Console에 낸다.
- [ ] Given 1080×2400 세로 화면에서, When 창을 열면, Then 칸·버튼·글자가 잘리거나 겹치지 않는다.

시그니처의 실패 표에서 EditMode로 확인할 수 없는 것:

- [ ] Given AttendanceManager에 보상 테이블을 연결하지 않았고, When Play를 시작하면, Then "AttendanceRewardTableSO가 연결되지 않았습니다" 예외를 Console에 낸다.
- [ ] Given 로그인하지 않고 GameScene에서 Play를 시작했고, When AttendanceManager가 깨어나면, Then 경고를 남기고 LoginScene을 연다.
- [ ] Given 스냅샷을 아직 받지 못했고, When 출석 창이 열리면, Then 수령 버튼이 꺼져 있다.
