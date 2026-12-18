using NUnit.Framework;

public class ServerResponseTests
{
    [Test]
    public void 상태_코드가_0이면_서버에_닿지_못한_것이다()
    {
        // 준비 · 실행: UnityWebRequest는 연결하지 못하면 상태 코드 0을 준다.
        ServerResponse response = new ServerResponse(0, null);

        // 확인
        Assert.That(response.IsUnreachable, Is.True);
        Assert.That(response.IsSuccess, Is.False);
    }

    [TestCase(200)]
    [TestCase(400)]
    [TestCase(401)]
    [TestCase(500)]
    public void 서버가_상태_코드로_답했으면_닿은_것이다(long statusCode)
    {
        // 준비 · 실행
        ServerResponse response = new ServerResponse(statusCode, "{}");

        // 확인
        Assert.That(response.IsUnreachable, Is.False);
    }
}
