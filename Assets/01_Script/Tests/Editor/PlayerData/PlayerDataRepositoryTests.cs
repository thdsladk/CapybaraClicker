using Cysharp.Threading.Tasks;
using NUnit.Framework;

public class PlayerDataRepositoryTests
{
    private PlayerDataRepository _repository;
    private PlayerDataAutoSaver _autoSaver;

    // 저장한 횟수와, 저장하는 순간 저장소에 들어 있던 업그레이드 레벨.
    private int _saveCount;
    private int _savedLevel;

    [SetUp]
    public void SetUp()
    {
        // PlayerDataManager처럼 저장소의 변경을 자동 저장에 잇는다. 서버에는 보내지 않는다.
        _saveCount = 0;
        _savedLevel = 0;
        _repository = new ServerPlayerDataRepository();
        _autoSaver = new PlayerDataAutoSaver(() =>
        {
            _saveCount++;
            _savedLevel = _repository.LoadLevel(UpgradeType.ClickFlat);
            return UniTask.FromResult(true);
        });
        _repository.OnChanged += _autoSaver.MarkChanged;
    }

    [Test]
    public void 젬으로_구매하면_오른_레벨까지_한_번에_바로_저장한다()
    {
        // 준비: 구매처럼 같은 프레임에 젬을 빼고 레벨을 올린다.
        _repository.Save(new Currency(CurrencyType.Gem, 90));
        _repository.SaveLevel(UpgradeType.ClickFlat, 1);

        // 실행: 한 프레임만 보낸다.
        _autoSaver.Tick(0.016f);

        // 확인: 기다리지 않고 한 번 저장하며, 오른 레벨이 함께 담긴다.
        Assert.That(_saveCount, Is.EqualTo(1));
        Assert.That(_savedLevel, Is.EqualTo(1));
    }

    [Test]
    public void 골드로_구매하면_골드처럼_3초_뒤에_저장한다()
    {
        // 준비: 구매처럼 같은 프레임에 골드를 빼고 레벨을 올린다.
        _repository.Save(new Currency(CurrencyType.Gold, 90));
        _repository.SaveLevel(UpgradeType.ClickFlat, 1);

        // 실행 · 확인: 바로 저장하지 않는다.
        _autoSaver.Tick(2.9f);
        Assert.That(_saveCount, Is.EqualTo(0));

        // 실행 · 확인: 3초가 지나면 오른 레벨과 함께 저장한다.
        _autoSaver.Tick(0.2f);
        Assert.That(_saveCount, Is.EqualTo(1));
        Assert.That(_savedLevel, Is.EqualTo(1));
    }
}
