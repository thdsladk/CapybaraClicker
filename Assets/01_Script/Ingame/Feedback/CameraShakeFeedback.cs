using DG.Tweening;
using UnityEngine;

// 카피바라를 손으로 눌렀을 때만 메인 카메라를 흔드는 피드백.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.15f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 한 번 찾고, 없으면 조용히 넘기지 않고 알린다.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: Camera.main을 찾지 못했습니다. Main Camera의 태그가 MainCamera인지 확인하세요.", this);
            return;
        }

        // 흔들 대상과 되돌아갈 기준 위치를 저장해 둔다.
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 손으로 누른 타격이 아니면 흔들지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 이전 흔들기를 끊고 기준 위치로 되돌린다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 기준 위치에서 카메라를 흔들고, 끝나면 기준 위치로 돌아오게 한다.
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness, false, true)
            .OnComplete(() => _cameraTransform.localPosition = _originalPosition);
    }
}
