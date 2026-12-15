using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 숫자 두 개를 파이썬 서버의 calculate API로 보내 사칙연산 결과를 화면에 보여 주는 계산기 UI
public class UI_Calculate : MonoBehaviour
{
    // 서버의 계산 API 경로.
    private const string CalculatePath = "/calculate";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Awake()
    {
        // 버튼마다 서버 주소의 연산 이름을 묶어 둔다.
        _addButton.onClick.AddListener(() => Calculate("add"));
        _subButton.onClick.AddListener(() => Calculate("sub"));
        _mulButton.onClick.AddListener(() => Calculate("mul"));
        _divButton.onClick.AddListener(() => Calculate("div"));
    }

    private void OnDestroy()
    {
        // 묶어 둔 버튼 이벤트를 푼다.
        _addButton.onClick.RemoveAllListeners();
        _subButton.onClick.RemoveAllListeners();
        _mulButton.onClick.RemoveAllListeners();
        _divButton.onClick.RemoveAllListeners();
    }

    private void Calculate(string operation)
    {
        // 서버는 정수만 받으므로 두 칸이 모두 정수인지 먼저 확인한다.
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "정수를 입력하세요";
            return;
        }

        // 0으로 나누면 서버가 오류를 내므로 보내기 전에 막는다.
        if (operation == "div" && number2 == 0)
        {
            _resultText.text = "0으로 나눌 수 없습니다";
            return;
        }

        // 서버에 계산을 요청한다.
        RequestCalculate(operation, number1, number2);
    }

    private async void RequestCalculate(string operation, int number1, int number2)
    {
        // 1. 연산 이름과 두 숫자로 경로를 만들어 서버에 보낸다. 예: /calculate/sub?number1=1&number2=1
        _resultText.text = "계산 중...";
        ServerResponse response = await ServerApi.GetAsync($"{CalculatePath}/{operation}?number1={number1}&number2={number2}");

        // 기다리는 동안 이 UI가 사라졌으면 화면에 적용하지 않는다.
        if (this == null) return;

        // 2. 실패하면 실패했다고 보여 준다. 이유는 ServerApi가 Console에 남긴다.
        if (!response.IsSuccess)
        {
            _resultText.text = "서버 연결 실패";
            return;
        }

        // 3. 응답 ["result: 9"]에서 콜론 뒤의 숫자만 꺼내 보여 준다.
        int colonIndex = response.Body.IndexOf(':');
        _resultText.text = response.Body.Substring(colonIndex + 1).Trim(' ', '"', ']', '}');
    }
}
