using UnityEngine;

// 일정 간격 마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        // 씬에서 카피바라를 한 번 찾아 담아 둔다. 오리와 카피바라는 다른 오브젝트다.
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 매 프레임 자동 공격을 시도한다.
        TryAttack(Time.deltaTime);
    }

    // 흐른 시간을 쌓고, 간격이 차면 카피바라를 때린다.
    private void TryAttack(float deltaTime)
    {
        // 때릴 카피바라가 없으면 멈춘다.
        if (_capybara == null)
        {
            return;
        }

        // 시간을 쌓고 간격이 차지 않았으면 기다린다.
        _elapsed += deltaTime;
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 0으로 돌리고 카피바라 위치에서 자동 파워만큼 때린다.
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
