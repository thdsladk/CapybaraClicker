using NUnit.Framework;

public class CurrencyTypeExtensionTests
{
    [Test]
    public void 젬은_하드_커런시다()
    {
        // 준비 · 실행 · 확인: 젬은 바로 저장할 재화다.
        Assert.That(CurrencyType.Gem.IsHardCurrency(), Is.True);
    }

    [Test]
    public void 골드는_하드_커런시가_아니다()
    {
        // 준비 · 실행 · 확인: 골드는 모아서 저장할 재화다.
        Assert.That(CurrencyType.Gold.IsHardCurrency(), Is.False);
    }
}
