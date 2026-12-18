// 가입이나 로그인이 실패한 이유.

public enum AuthFailReason
{
    // 이미 가입된 이메일이다.
    EmailAlreadyExists,

    // 가입되지 않은 계정이다.
    AccountNotFound,

    // 비밀번호가 맞지 않는다.
    WrongPassword,

    // 서버에 연결할 수 없다(서버가 꺼짐, 인터넷이 끊김, 시간 초과).
    ServerUnreachable
}