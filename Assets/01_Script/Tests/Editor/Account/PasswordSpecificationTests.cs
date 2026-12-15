using NUnit.Framework;

public class PasswordSpecificationTests
{
    [Test]
    public void 영문과_숫자가_있는_8자는_통과한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy1234");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_7자는_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 최소 길이보다 한 글자 짧은 7자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy123");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문과_숫자가_있는_30자는_통과한다()
    {
        // 준비: 명세를 만들고 영문 29자와 숫자 1자로 30자 비밀번호를 만든다.
        PasswordSpecification spec = new PasswordSpecification();
        string password = new string('a', 29) + "1";

        // 실행: 최대 길이인 30자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_31자는_통과하지_못한다()
    {
        // 준비: 명세를 만들고 영문 30자와 숫자 1자로 31자 비밀번호를 만든다.
        PasswordSpecification spec = new PasswordSpecification();
        string password = new string('a', 30) + "1";

        // 실행: 최대 길이보다 한 글자 긴 31자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문만_있으면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 숫자가 없는 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("abcdefgh");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 숫자만_있으면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 영문이 없는 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("12345678");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void null이면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: null을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 예외 없이 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy(string.Empty);

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }
}
