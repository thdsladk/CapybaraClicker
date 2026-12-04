// 재화 잔액을 저장하고 불러오는 약속.
public interface ICurrencyRepository
{
    void Save(Currency balance);
    Currency Load(CurrencyType type);
}
