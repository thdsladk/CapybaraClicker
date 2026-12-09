using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 화면 누름을 받아 누른 자리의 카피바라를 때리는 클래스
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 이번 프레임에 누름이 끝나지 않았으면 넘긴다.
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // UI 위에서 누른 것이면 카피바라까지 닿지 않게 넘긴다. 터치는 손가락 번호로 확인한다.
        int pointerId = pointer is Touchscreen touchscreen ? touchscreen.primaryTouch.touchId.ReadValue() : -1;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId))
        {
            return;
        }

        // 누른 화면 좌표로 클릭을 처리한다.
        HandleClick(pointer.position.ReadValue());
    }

    private void HandleClick(Vector2 screenPosition)
    {
        // 화면 좌표를 월드 좌표로 바꾼다.
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리에 있는 콜라이더를 찾는다.
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Capybara가 붙어 있으면 누른 자리에서 클릭 파워만큼 손으로 때린다.
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }
}
