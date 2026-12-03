
using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올린다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    [Header("그림")]
    [SerializeField] private Transform _visual;




    private Vector3 _originalScale;

    private void Awake()
    {
        // 피드백은 SpriteRenderer가 있는 자식 Visual에 붙어 있으므로 자식까지 찾는다.
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        GameManager.Instance.AddGold(damage);

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play();
        }

        // 3. Sound

        // 4. Camera

        // 5. Damage 

        // 6. Fever


    }
}
