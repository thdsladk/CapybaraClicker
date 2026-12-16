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

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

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

        // 불러오는 중이 아니고 두 칸이 모두 맞을 때만 버튼을 켠다. 켜고 끄는 일은 UseCase가 정한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text);
    }

    private async void OnLoginButtonClicked()
    {
        // 요청·불러오기 중이거나 두 칸이 명세를 지키지 않으면 처리하지 않는다.
        if (_isLoading || !_logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text))
        {
            return;
        }

        // 요청하는 동안 버튼을 잠근다.
        _isLoading = true;
        _loginButton.interactable = false;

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
                _ => "로그인에 실패했습니다."
            };
            return;
        }

        // 성공하면 안내 글과 Console에 로그인한 이메일을 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        try
        {
            await PlayerDataManager.Instance.LoadAsync();
            // 로딩 화면을 보이며 게임 씬을 불러온다.
            LoadGameSceneAsync().Forget();
        }
        catch (Exception e)
        {
            // Todo. 여러 문제로 데이터 불러오기에 실패한다면???
            // 1. 3번 정도 재시도 한다.
            // 2. 그래도 실패하면 안내 팝업과 함께 
        }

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