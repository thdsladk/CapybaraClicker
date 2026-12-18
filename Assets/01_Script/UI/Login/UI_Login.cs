using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면(UI_Login 프리팹)의 입력 칸, 안내 글, 로그인 버튼을 다루는 UI 클래스. 글자를 치는 동안 명세로 틀린 곳을 알리고 버튼을 켜고 끄며, 로그인에 성공하면 로딩 화면을 보이며 GameScene을 연다.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 씬 불러오기의 진행률은 0.9에서 멈추고 활성화되면 끝나므로, 0.9를 100%로 본다.
    private const float LoadProgressMax = 0.9f;

    // 플레이어 데이터를 불러오는 최대 시도 횟수와, 실패한 뒤 다시 시도하기까지 쉬는 시간(초).
    private const int MaxDataLoadAttempts = 3;
    private const float DataLoadRetryDelay = 1f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private UI_RestartPopup _restartPopup;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

    // 로그인 요청을 기다리거나 GameScene을 불러오는 중이면 true. 그동안 버튼을 다시 누르지 못하게 한다.
    private bool _isLoading;

    private void Start()
    {
        // 로그인 버튼에 처리 함수를 건다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 입력 칸의 글자가 바뀔 때마다 다시 확인하도록 건다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 처음에는 안내 글을 비우고 버튼을 끈다.
        RefreshInput();
    }

    private void OnDestroy()
    {
        // 먼저 사라진 칸이 있으면 뗄 곳이 없으니 남은 칸에서만 건 처리 함수를 뗀다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        if (_emailInput != null)
        {
            _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        }

        if (_passwordInput != null)
        {
            _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 글자가 바뀌었으니 안내 글과 버튼을 다시 정한다.
        RefreshInput();
    }

    private void RefreshInput()
    {
        // 아직 아무것도 치지 않은 칸은 틀렸다고 알리지 않는다. 이메일이 틀렸으면 그 안내문을 먼저 보인다.
        string message = string.Empty;
        if (_emailInput.text.Length > 0 && !_emailSpecification.IsSatisfiedBy(_emailInput.text))
        {
            message = _emailSpecification.ErrorMessage;
        }
        else if (_passwordInput.text.Length > 0 && !_passwordSpecification.IsSatisfiedBy(_passwordInput.text))
        {
            message = _passwordSpecification.ErrorMessage;
        }

        _messageText.text = message;

        // 요청하거나 불러오는 동안에는 글자도 고치지 못하게 한다.
        _emailInput.interactable = !_isLoading;
        _passwordInput.interactable = !_isLoading;

        // 불러오는 중이 아니고 두 칸이 모두 맞을 때만 버튼을 켠다. 켜고 끄는 일은 UseCase가 정한다.
        _loginButton.interactable =
            !_isLoading && _logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text);
    }

    private async void OnLoginButtonClicked()
    {
        // 요청·불러오기 중이거나 두 칸이 명세를 지키지 않으면 처리하지 않는다.
        if (_isLoading || !_logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text))
        {
            return;
        }

        // 요청하는 동안 버튼과 입력 칸을 잠근다.
        _isLoading = true;
        RefreshInput();

        // 두 칸의 글자를 UseCase에 넘기고 끝날 때까지 기다린다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 기다리는 동안 화면이 사라졌으면 그릴 곳이 없다.
        if (this == null) return;

        // 실패하면 잠금을 풀고, 이유를 안내 글에 한국어로 적고 멈춘다.
        if (!result.IsSuccess)
        {
            _isLoading = false;
            RefreshInput();
            _messageText.text = result.FailReason switch
            {
                AuthFailReason.EmailAlreadyExists => "이미 가입된 이메일입니다.",
                AuthFailReason.AccountNotFound => "가입되지 않은 계정입니다.",
                AuthFailReason.WrongPassword => "비밀번호가 맞지 않습니다.",
                AuthFailReason.ServerUnreachable => "서버에 연결할 수 없습니다.\n잠시 뒤 다시 시도해 주세요.",
                _ => "로그인에 실패했습니다."
            };
            return;
        }

        // 성공하면 Console에 로그인한 이메일을 남긴다.
        Debug.Log($"로그인 성공! {AccountManager.Instance.Email}");

        // 플레이어 데이터를 불러온다. 잠깐 끊긴 경우를 넘기도록 실패하면 쉬었다가 정해진 횟수까지 다시 시도한다.
        bool isDataLoaded = false;
        for (int attempt = 1; attempt <= MaxDataLoadAttempts && !isDataLoaded; attempt++)
        {
            // 두 번째 시도부터는 잠깐 쉬고 시작한다.
            if (attempt > 1) await UniTask.Delay(TimeSpan.FromSeconds(DataLoadRetryDelay));
            if (this == null) return;

            _messageText.text = $"데이터를 불러오는 중... ({attempt}/{MaxDataLoadAttempts})";
            try
            {
                await PlayerDataManager.Instance.LoadAsync();
                isDataLoaded = true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"플레이어 데이터를 불러오지 못했습니다 ({attempt}/{MaxDataLoadAttempts}): {exception.Message}");
            }

            // 기다리는 동안 화면이 사라졌으면 그릴 곳이 없다.
            if (this == null) return;
        }

        // 끝내 불러오지 못했으면 재시작을 안내한다. 빈 데이터로 게임을 시작하면 서버의 기록을 덮어쓰므로 씬을 열지 않는다.
        if (!isDataLoaded)
        {
            _messageText.text = string.Empty;
            _restartPopup.Open("데이터를 불러오지 못했습니다.\n게임을 다시 시작해 주세요.");
            return;
        }

        // 로딩 화면을 보이며 GameScene을 불러온다.
        LoadGameSceneAsync().Forget();
    }

    private async UniTaskVoid LoadGameSceneAsync()
    {
        // 로그인 화면을 끄고 로딩 화면을 켠 뒤 진행률을 0으로 맞춘다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        _progressSlider.value = 0f;
        _progressText.text = "0%";

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 슬라이더와 글자로 보인다.
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / LoadProgressMax);
            _progressSlider.value = progress;
            _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";

            // 다음 프레임까지 기다린다. 이 화면이 사라지면 기다림을 끊어 사라진 UI를 건드리지 않는다.
            await UniTask.Yield(PlayerLoopTiming.Update, destroyCancellationToken);
        }
    }
}