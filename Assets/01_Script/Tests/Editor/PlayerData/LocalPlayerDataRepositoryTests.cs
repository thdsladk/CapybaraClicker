using NUnit.Framework;
using UnityEngine;

public class LocalPlayerDataRepositoryTests
{
    // 실제 계정과 겹치지 않는 테스트용 이메일.
    private const string Email = "localrepotest@capy.test";
    private const string OtherEmail = "localrepotest2@capy.test";

    [SetUp]
    [TearDown]
    public void DeleteSavedData()
    {
        PlayerPrefs.DeleteKey(Email + "_PlayerData");
        PlayerPrefs.DeleteKey(OtherEmail + "_PlayerData");
    }

    [Test]
    public void 저장한_재화와_레벨을_새_저장소가_그대로_불러온다()
    {
        // 준비: 재화와 레벨을 넣고 저장한다.
        var repository = new LocalPlayerDataRepository(Email);
        repository.Save(new Currency(CurrencyType.Gold, 123.5));
        repository.SaveLevel(UpgradeType.ClickFlat, 2);
        repository.SaveAsync().GetAwaiter().GetResult();

        // 실행: 게임을 다시 켠 것처럼 새 저장소로 불러온다.
        var reloaded = new LocalPlayerDataRepository(Email);
        reloaded.LoadAsync().GetAwaiter().GetResult();

        // 확인: 저장한 값이 그대로다.
        Assert.That(reloaded.Load(CurrencyType.Gold).Amount, Is.EqualTo(123.5));
        Assert.That(reloaded.LoadLevel(UpgradeType.ClickFlat), Is.EqualTo(2));
    }

    [Test]
    public void 다른_계정의_데이터는_불러오지_않는다()
    {
        // 준비: 한 계정에 골드를 저장한다.
        var repository = new LocalPlayerDataRepository(Email);
        repository.Save(new Currency(CurrencyType.Gold, 100));
        repository.SaveAsync().GetAwaiter().GetResult();

        // 실행: 저장한 적 없는 다른 계정으로 불러온다.
        var other = new LocalPlayerDataRepository(OtherEmail);
        other.LoadAsync().GetAwaiter().GetResult();

        // 확인: 0에서 시작한다.
        Assert.That(other.Load(CurrencyType.Gold).Amount, Is.EqualTo(0));
    }
}
