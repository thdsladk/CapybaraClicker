---
paths:
  - "Assets/01_Script/Ingame/**"
  - "Assets/01_Script/UI/**"
---

# 인게임 구조

스크립트는 Assets/01_Script 아래 Core(공통), Ingame(게임 흐름), Outgame(재화·계정·출석·업그레이드 데이터), UI(화면 표시)로 나눈다.

| 폴더 | 클래스 | 하는 일 |
| --- | --- | --- |
| Core/Singleton | SingletonBehaviour<T> | 씬에 하나만 두는 매니저의 부모. 초기화는 Awake 대신 OnAwake를 재정의한다. |
| Core/Number | NumberExtension | double을 1.50K, 2.30M처럼 줄여 적는 ToFormattedString |
| Ingame/Game | GameManager | ClickPower·AutoPower를 가진 싱글톤 |
| Outgame/Currency | Currency, CurrencyManager, CurrencyType | Currency는 종류와 금액을 묶은 값 객체다. CurrencyManager는 골드·젬 잔액(Currency)을 가진 싱글톤으로, Add·TrySpend로 바꾸고 Get으로 읽는다. 잔액이 바뀌면 OnCurrencyChanged(Currency)로 알린다. |
| Ingame/Click | Clicker, AutoClicker, ClickInfo | 누름과 오리 공격을 받아 Capybara.Hit을 부른다. ClickInfo는 대미지·맞은 자리·ClickType(Manual, Auto)을 묶은 readonly struct다. |
| Ingame/Capybara | Capybara | 맞으면 골드를 더하고 FeedbackContainer로 연출을 재생한다. |
| Ingame/Feedback | IFeedback, FeedbackContainer, *Feedback | 맞는 순간의 연출. 하나에 한 클래스다. |
| Ingame/DamageFloater | DamageFloater | 대미지 숫자 하나의 튀어나오기·오르기·흐려지기 연출 |
| UI/Currency | UI_Currency | 상단 골드·젬 칸. CurrencyManager.OnCurrencyChanged를 구독한다. |

한 번 맞을 때의 흐름:

1. 손: Clicker가 Pointer.current의 누름이 끝난 프레임에, UI 위의 누름(EventSystem.IsPointerOverGameObject)이면 넘기고, 아니면 화면 좌표를 월드 좌표로 바꾸고 Physics2D.OverlapPoint로 Capybara를 찾아 `Hit(ClickPower, 누른 자리, ClickType.Manual)`을 부른다.
2. 오리: AutoClicker(Duck에 붙음)가 `_interval`마다 `Hit(AutoPower, 카피바라 위치, ClickType.Auto)`를 부른다.
3. Capybara.Hit이 `CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage))`를 부르고 ClickInfo를 만들어 `FeedbackContainer.Play`에 넘긴다.
4. FeedbackContainer는 Awake에서 자기와 자식의 IFeedback을 모두 모아 두었다가 차례로 Play한다.
5. CurrencyManager가 OnCurrencyChanged를 보내면 UI_Currency가 골드 칸을 고친다.

GameScene의 Capybara에 붙은 피드백:

| 오브젝트 | 피드백 | 연출 | 손만 |
| --- | --- | --- | --- |
| Capybara | CameraShakeFeedback | 메인 카메라 흔들기 | 예 |
| Capybara/Visual | FlashFeedback | Sprite 색 반짝임 | |
| Capybara/Visual | ScaleFeedback | DOPunchScale 움찔 | |
| Capybara/Visual | FurPluckFeedback | 털 뽑힘 파티클(FurPluckEffect) | 예 |
| Capybara/Visual | DamageFloaterFeedback | 대미지 숫자(DamageFloater) | |
| Capybara/Sound | SoundFeedback | 피치를 흔든 타격음 | |

지킬 것:

- 새 연출은 IFeedback을 구현한 컴포넌트로 만들어 Capybara나 그 자식에 붙인다. Capybara.Hit은 고치지 않는다. 절차는 add-feedback 스킬을 따른다.
- 손으로 누를 때만 나올 연출은 Play 첫 줄에서 `clickInfo.ClickType != ClickType.Manual`이면 return한다.
- Tween은 DOTween으로 만들고, 다시 재생하기 전에 이전 Tween을 DOKill·Kill로 끊는다.
- 자주 생기는 이펙트와 대미지 숫자는 LeanPool.Spawn으로 꺼내고 LeanPool.Despawn으로 돌려준다. Instantiate·Destroy를 쓰지 않는다. 풀(FurPluckPool, DamageFloaterPool)은 --- Game --- 아래에 있다.
- 재화를 바꿀 때는 CurrencyManager의 메서드(Add, TrySpend)를 거친다. 그래야 OnCurrencyChanged가 나간다.
