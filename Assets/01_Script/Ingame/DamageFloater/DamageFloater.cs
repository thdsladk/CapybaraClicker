using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 띄워 튀어나왔다가 위로 오르며 사라지게 하는 클래스.
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("손 클릭 (Manual)")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격 (Auto)")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartRatio = 0.3f;

    [Header("오르기와 흐려지기")]
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    public void Show(ClickInfo clickInfo)
    {
        // 맞은 자리로 옮기고 대미지를 줄여 적은 숫자로 쓴다.
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();

        // 손 클릭과 오리 공격에 맞는 색과 목표 크기를 고른다. 색을 새로 넣으면 지난번에 흐려진 알파도 되돌아온다.
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        _damageText.color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 목표 크기의 일부에서 시작한다.
        transform.localScale = Vector3.one * (targetScale * _popStartRatio);

        // 튀어나오기, 오르기, 흐려지기를 한 Sequence로 묶는다.
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, _riseDuration - _fadeStartTime));

        // 연출이 끝나면 풀에 돌려준다.
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }

    private void OnDisable()
    {
        // 연출이 끝나기 전에 꺼지면(풀 반납·씬 종료) 남은 Tween을 끊는다.
        _sequence?.Kill();
    }
}
