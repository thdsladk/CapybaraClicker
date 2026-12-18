using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 재화와 업그레이드 저장소를 한 곳에서 들고 있는 싱글톤. 씬이 바뀌어도 남는다. 바뀐 데이터를 자동으로 저장하고, 끝내 저장하지 못하면 OnSaveFailed로 알린다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 게임을 끌 때 저장을 기다리는 최대 시간(초).
    private const float QuitSaveTimeout = 5f;

    // 재화와 업그레이드를 함께 맡는 저장소와, 저장할 때를 정하는 자동 저장. 데이터를 불러오기 전에는 null이다.
    private PlayerDataRepository _repository;
    private PlayerDataAutoSaver _autoSaver;

    // 끄기 전 저장을 시작했는지, 저장이 끝나 이제 꺼도 되는지.
    private bool _isQuitSaving;
    private bool _canQuit;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 재시도까지 모두 실패해 데이터를 저장하지 못했음을 알린다.
    public event Action OnSaveFailed;

    protected override void OnAwake()
    {
        base.OnAwake();

        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        Application.wantsToQuit += OnWantsToQuit;
    }

    private void OnDisable()
    {
        Application.wantsToQuit -= OnWantsToQuit;
    }

    private void Update()
    {
        // 게임이 멈춰도 저장 시간은 흐르게 한다.
        _autoSaver?.Tick(Time.unscaledDeltaTime);
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 홈으로 나가거나 앱을 내리면 남은 변경을 바로 저장한다.
        if (!isPaused || _autoSaver == null) return;

        _autoSaver.FlushAsync().Forget();
    }

    public async UniTask LoadAsync()
    {
        // 로그인한 방식과 같은 곳에 저장하는 저장소를 만든다.
        AccountManager account = AccountManager.Instance;
        PlayerDataRepository repository = account.BackendType switch
        {
            BackendType.Local => new LocalPlayerDataRepository(account.Email),
            BackendType.Supabase => new SupabasePlayerDataRepository(),
            BackendType.Server => new ServerPlayerDataRepository(account.AccessToken),
            _ => throw new InvalidOperationException($"알 수 없는 BackendType입니다: {account.BackendType}")
        };

        // 불러온다. 실패하면 예외가 나가 아래는 실행되지 않는다.
        await repository.LoadAsync();

        // 불러온 뒤부터 바뀌는 값을 자동으로 저장한다.
        _repository = repository;
        _autoSaver = new PlayerDataAutoSaver(repository.SaveAsync);
        _repository.OnChanged += _autoSaver.MarkChanged;
        _autoSaver.OnSaveFailed += () => OnSaveFailed?.Invoke();
    }

    // 저장을 멈추고 들고 있던 데이터를 버린다. 로그인 화면으로 돌아가 처음부터 다시 불러올 때 쓴다.
    public void Unload()
    {
        _autoSaver?.Stop();
        _autoSaver = null;
        _repository = null;
    }

    private bool OnWantsToQuit()
    {
        // 저장할 것이 없거나 저장을 마쳤으면 바로 끈다.
        if (_canQuit || _autoSaver == null || !_autoSaver.HasUnsavedChanges) return true;

        // 끄기를 미루고 저장부터 한다.
        if (!_isQuitSaving)
        {
            _isQuitSaving = true;
            QuitAfterSaveAsync().Forget();
        }

        return false;
    }

    private async UniTaskVoid QuitAfterSaveAsync()
    {
        // 저장이 끝나거나 최대 시간이 지날 때까지 기다린 뒤 다시 끈다.
        await UniTask.WhenAny(_autoSaver.FlushAsync(),
            UniTask.Delay(TimeSpan.FromSeconds(QuitSaveTimeout), ignoreTimeScale: true));
        _canQuit = true;
        Application.Quit();
    }
}