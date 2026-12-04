using Lean.Pool;
using UnityEngine;

// 카피바라를 손으로 누른 자리에 털이 뽑혀 튀는 파티클 이펙트를 띄우는 피드백.
public class FurPluckFeedback : MonoBehaviour, IFeedback
{
    [Header("털 뽑힘 이펙트 프리팹")]
    [SerializeField] private ParticleSystem _furPluckPrefab;

    [Header("방향")]
    [SerializeField] private float _maxTiltAngle = 25f;

    public void Play(ClickInfo clickInfo)
    {
        // 손으로 누른 타격이 아니면 띄우지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 프리팹 칸이 비어 있으면 조용히 넘기지 않고 알린다.
        if (_furPluckPrefab == null)
        {
            Debug.LogError("FurPluckFeedback: Fur Pluck Prefab 칸이 비어 있습니다. Assets/02_Prefab/Ingame/FurPluckEffect를 넣으세요.", this);
            return;
        }

        // 누른 자리에 띄우고, 매번 튀는 방향이 조금씩 다르게 살짝 기울인다.
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _furPluckPrefab.transform.position.z);
        Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(-_maxTiltAngle, _maxTiltAngle));

        // 풀에서 이펙트를 꺼내 처음부터 다시 재생한다.
        ParticleSystem effect = LeanPool.Spawn(_furPluckPrefab, position, rotation);
        effect.Play(true);

        // 마지막 입자가 사라질 즈음 풀에 돌려준다.
        ParticleSystem.MainModule main = effect.main;
        LeanPool.Despawn(effect, main.duration + main.startLifetime.constantMax);
    }
}
