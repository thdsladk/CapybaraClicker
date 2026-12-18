using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Supabase.Postgrest.Responses;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드의 창구가 되는 싱글톤. 기획 값은 로그인한 방식(Supabase·게임 서버)의 API로 받은 DTO를 쓰고, 로컬이거나 받지 못하면 SO의 값을 쓴다. 테이블의 줄마다 저장된 레벨로 Upgrade를 만들고, 레벨이 오르면 저장한 뒤 OnUpgradeChanged로 알린다. 업그레이드 효과로 클릭 파워와 자동 파워를 계산한다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    // 게임 서버의 업그레이드 기획 값 경로.
    private const string SpecTablePath = "/tables/upgrade_specs";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private Dictionary<UpgradeType, Upgrade> _upgrades;

    // PlayerDataManager가 관리하는 통합 저장소. 로그인하지 않았으면 null이다.
    private IUpgradeRepository _repository;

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

        // 로그인한 이메일이 있으면 PlayerDataManager의 통합 저장소를 쓰고, 없으면 경고하고 LoginScene을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (email != null)
        {
            _repository = PlayerDataManager.Instance.UpgradeRepository;
        }
        else
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");
        }

        // SO의 기획 값으로 먼저 만든다.
        _upgrades = CreateUpgrades(_specTable.Specs);

        // 로그인했으면 그 방식의 API로 기획 값을 받아 바꾼다.
        if (AccountManager.Instance != null && AccountManager.Instance.Email != null)
        {
            LoadRemoteSpecsAsync().Forget();
        }
    }

    // 기획 값 줄마다 저장된 레벨로 Upgrade를 만든다. 다섯 종류가 한 번씩 있지 않으면 InvalidOperationException을 던진다.
    private Dictionary<UpgradeType, Upgrade> CreateUpgrades(IEnumerable<UpgradeSpec> specs)
    {
        // 줄마다 Upgrade를 만들고, 겹친 종류를 모은다.
        Dictionary<UpgradeType, Upgrade> upgrades = new Dictionary<UpgradeType, Upgrade>();
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in specs)
        {
            if (upgrades.ContainsKey(spec.Type))
            {
                duplicated.Add(spec.Type);
                continue;
            }

            // 최대 레벨이 나중에 낮아졌어도 시작할 수 있게 불러온 레벨을 0~MaxLevel로 자른다. 저장소가 없으면 0레벨로 시작한다.
            int level = _repository != null ? Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, spec.MaxLevel) : 0;
            upgrades.Add(spec.Type, new Upgrade(spec, level));
        }

        // 테이블에 없는 종류를 모은다.
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 빠졌거나 겹쳤는지 알린다.
        if (duplicated.Count > 0 || missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 기획 값에 종류가 한 번씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }

        return upgrades;
    }

    private async UniTaskVoid LoadRemoteSpecsAsync()
    {
        // 1. API로 기획 값 DTO를 받아 Upgrade를 다시 만든다. 로컬이거나 받지 못하거나 값이 잘못되면 SO의 값을 그대로 쓴다.
        Dictionary<UpgradeType, Upgrade> upgrades;
        try
        {
            List<UpgradeSpecDTO> specs = await LoadSpecDTOsAsync();
            if (specs == null || this == null) return;

            upgrades = CreateUpgrades(specs.Select(spec => spec.ToSpec()));
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"업그레이드 기획 값을 받지 못해 SO의 값을 씁니다: {exception.Message}");
            return;
        }

        // 2. 바꾸고, 화면이 새 기획 값으로 다시 그리도록 종류마다 알린다.
        _upgrades = upgrades;
        foreach (Upgrade upgrade in _upgrades.Values)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    // 로그인한 방식에 맞는 API에서 기획 값 DTO 목록을 받는다. 로컬이면 받을 곳이 없어 null을 돌려준다. 받지 못하면 예외를 던진다.
    private static async UniTask<List<UpgradeSpecDTO>> LoadSpecDTOsAsync()
    {
        AccountManager account = AccountManager.Instance;
        switch (account.BackendType)
        {
            case BackendType.Supabase:
                // Supabase가 테이블마다 만들어 주는 API로 upgrade_specs를 읽는다.
                ModeledResponse<UpgradeSpecRow> rows = await SupabaseManager.Instance.Client.From<UpgradeSpecRow>().Get();
                return rows.Models.Select(row => row.ToDTO()).ToList();

            case BackendType.Server:
                // FastAPI가 upgrade_specs를 읽어 보내는 JSON을 받는다. 서버는 로그인한 사용자의 토큰으로 테이블을 읽는다.
                ServerResponse response = await ServerApi.GetAsync(SpecTablePath, account.AccessToken);
                if (!response.IsSuccess)
                {
                    throw new Exception($"게임 서버 응답 코드 {response.StatusCode}");
                }

                return JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body)?.upgrade_specs;

            default:
                return null;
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

        // 오른 레벨을 저장하고 구독자에게 알린다. 저장소가 없으면 저장하지 않는다.
        _repository?.SaveLevel(type, upgrade.Level);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
