public interface ICurrencyRepository
{
    void Save(CurrencyType type, double balance);
    double Load(CurrencyType type);
}