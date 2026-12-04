using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드의 창구가 되는 싱글톤. 테이블의 줄마다 저장된 레벨로 Upgrade를 만들고, 레벨이 오르면 저장한 뒤 OnUpgradeChanged로 알린다. 업그레이드 효과로 클릭 파워와 자동 파워를 계산한다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    private readonly IUpgradeRepository _repository = new PlayerPrefsUpgradeRepository();

    // 레벨이 바뀐 업그레이드를 알린다.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 손으로 때리는 힘. 귤 간식은 더하고, 온천 힐링과 황금 카피바라는 퍼센트로 곱한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 오리가 때리는 힘. 오리 친구는 더하고, 카피바라 모자와 황금 카피바라는 퍼센트로 곱한다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void OnAwake()
    {
        // 테이블이 연결되지 않았으면 만들 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 테이블의 줄마다 저장된 레벨로 Upgrade를 만들고, 겹친 종류를 모은다.
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (_upgrades.ContainsKey(spec.Type))
            {
                duplicated.Add(spec.Type);
                continue;
            }

            // 최대 레벨이 나중에 낮아졌어도 시작할 수 있게 불러온 레벨을 0~MaxLevel로 자른다.
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }

        // 테이블에 없는 종류를 모은다.
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 빠졌거나 겹쳤는지 알린다.
        if (duplicated.Count > 0 || missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"UpgradeSpecTable에 업그레이드 종류가 한 번씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }
    }

    // 밖에는 읽기 전용으로만 내준다.
    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않고 실패로 돌려준다.
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장하고 구독자에게 알린다.
        _repository.SaveLevel(type, upgrade.Level);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
