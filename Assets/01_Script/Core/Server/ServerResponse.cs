// 서버가 돌려준 응답 하나. 상태 코드와 본문(JSON 글자)을 담는다. 연결하지 못했으면 상태 코드는 0이다.
public class ServerResponse
{
    public long StatusCode { get; }
    public string Body { get; }

    // 200번대 상태 코드면 성공이다.
    public bool IsSuccess => 200 <= StatusCode && StatusCode < 300;

    // 서버에 닿지 못했다(서버가 꺼짐, 주소가 틀림, 시간 초과). 서버가 400·500으로 답한 실패와 구별한다.
    public bool IsUnreachable => StatusCode == 0;

    public ServerResponse(long statusCode, string body)
    {
        StatusCode = statusCode;
        Body = body;
    }
}
