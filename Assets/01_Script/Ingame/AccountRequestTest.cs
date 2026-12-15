using System;
using UnityEngine;

// 회원가입·로그인 요청 때 서버에 보내는 계정 데이터. 필드 이름이 JSON 키가 되므로 서버(Pydantic)의 email·password와 똑같이 소문자로 쓴다.
[Serializable]
public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}

// 서버의 /auth/register에 계정 데이터를 POST로 보내고 응답을 Console에 찍어 보는 연습 스크립트
public class AccountRequestTest : MonoBehaviour
{
    private async void Start()
    {
        // 1. 계정 데이터를 JSON으로 바꾼다. 예: {"email":"a@a.com","password":"jj12341234"}
        AccountRequest requestData = new AccountRequest("a@a.com", "jj12341234");
        string data = JsonUtility.ToJson(requestData);

        // 2. 회원가입 요청을 보내고 응답을 기다린다.
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        // 3. 성공이면 본문을, 실패면 상태 코드와 서버가 알려 준 이유를 찍는다.
        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
            return;
        }

        Debug.Log($"{response.StatusCode} {response.Body}");
    }
}