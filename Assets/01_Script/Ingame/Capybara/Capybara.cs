using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올린다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    [Header("그림")]
    [SerializeField] private Transform _visual;

    private Vector3 _originalScale;

    private void Awake()
    {
        // 같은 오브젝트에 붙은 피드백 컨테이너를 찾아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 이번 타격의 정보를 묶어 맞는 연출을 모두 재생한다.
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.Play(clickInfo);

        // 3. Sound

        // 4. Camera

        // 5. Damage 

        // 6. Fever
    }
}