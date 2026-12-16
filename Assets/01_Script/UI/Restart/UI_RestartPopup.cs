using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 데이터를 불러오거나 저장하지 못했을 때 재시작을 안내하는 팝업(UI_RestartPopup 프리팹). 재시작을 누르면 로그아웃하고 LoginScene부터 다시 시작한다.
public class UI_RestartPopup : MonoBehaviour
{
    private const string LoginSceneName = "LoginScene";
    private const string SaveFailedMessage = "데이터를 저장하지 못했습니다.\n게임을 다시 시작해 주세요.";

    // 켜고 끄는 부분. 이벤트를 계속 받도록 이 스크립트가 붙은 루트는 켜 둔다.
    [SerializeField] private GameObject _panel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _restartButton;

    private void Start()
    {
        _restartButton.onClick.AddListener(OnRestartButtonClicked);

        // 로그인하지 않고 씬을 열었으면 저장할 데이터도 없다.
        if (PlayerDataManager.Instance == null) return;

        PlayerDataManager.Instance.OnSaveFailed += OnSaveFailed;
    }

    private void OnDestroy()
    {
        if (_restartButton != null) _restartButton.onClick.RemoveListener(OnRestartButtonClicked);

        // 종료 중에 PlayerDataManager가 먼저 사라졌으면 해제할 곳이 없다.
        if (PlayerDataManager.Instance == null) return;

        PlayerDataManager.Instance.OnSaveFailed -= OnSaveFailed;
    }

    public void Open(string message)
    {
        // 저장되지 않는 플레이가 이어지지 않도록 게임을 멈추고 창을 띄운다.
        Time.timeScale = 0f;
        _messageText.text = message;
        _panel.SetActive(true);
    }

    private void OnSaveFailed()
    {
        Open(SaveFailedMessage);
    }

    private void OnRestartButtonClicked()
    {
        // 멈춘 시간을 되돌리고, 들고 있던 데이터와 로그인을 비운 뒤 처음부터 다시 시작한다.
        Time.timeScale = 1f;
        PlayerDataManager.Instance.Unload();
        AccountManager.Instance.LogOut();
        SceneManager.LoadScene(LoginSceneName);
    }
}
