using System.Collections.Generic;
using UnityEngine;

// 업그레이드 5종의 기획 값을 모아 둔 표. Assets/07_Data의 UpgradeTable 에셋으로 쓴다.
[CreateAssetMenu(fileName = "UpgradeTable", menuName = "CapybaraClicker/Upgrade Table")]
public class UpgradeTable : ScriptableObject
{
    [SerializeField] private List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}
