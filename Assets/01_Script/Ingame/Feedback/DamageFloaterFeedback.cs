using Lean.Pool;
using UnityEngine;

// 맞은 자리에서 조금 비껴난 곳에 대미지 숫자(DamageFloater)를 띄우는 피드백.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (월드 단위)")]
    [SerializeField] private float _offsetX = 0.4f;
    [SerializeField] private float _offsetY = 0.2f;

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹 칸이 비어 있으면 조용히 넘기지 않고 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: Damage Floater Prefab 칸이 비어 있습니다. Assets/02_Prefab/Ingame/DamageFloater를 넣으세요.", this);
            return;
        }

        // 맞은 자리에 가로·세로로 랜덤한 오프셋을 더한다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        ClickInfo floaterInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 풀에서 대미지 숫자를 꺼내 띄운다. 연출이 끝나면 DamageFloater가 스스로 풀에 돌려준다.
        DamageFloater floater = LeanPool.Spawn(_damageFloaterPrefab);
        floater.Show(floaterInfo);
    }
}
