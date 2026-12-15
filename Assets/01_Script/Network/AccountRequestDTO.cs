using System;

// 서버의 /auth/register·/auth/login에 보내는 계정 JSON. 필드 이름이 JSON 키가 되므로 서버(Pydantic)의 email·password와 똑같이 소문자로 쓴다.
[Serializable]
public class AccountRequestDTO
{
    public string email;
    public string password;

    public AccountRequestDTO(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}
