using Cysharp.Threading.Tasks;
using UnityEngine;

// 재화와 업그레이드 저장소를 한 곳에서 들고 있는 싱글톤. 씬이 바뀌어도 남는다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 재화와 업그레이드를 함께 맡는 저장소.
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        base.OnAwake();

        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

    }

    public async UniTask LoadAsync()
    {
        // 저장소를 만든다.
        _repository = new PlayerDataRepository();
        await _repository.LoadAsync();
    }
}