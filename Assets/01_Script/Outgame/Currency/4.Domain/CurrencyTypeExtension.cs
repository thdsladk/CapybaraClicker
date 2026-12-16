// 재화 종류의 성격을 알려 주는 확장 메서드 모음.
public static class CurrencyTypeExtension
{
    // 특별한 조건에서만 얻는 귀한 재화(하드 커런시)인지 알려 준다. 하드 커런시는 바뀌면 바로 저장한다.
    public static bool IsHardCurrency(this CurrencyType type)
    {
        // 지금은 젬만 하드 커런시다. 새 하드 커런시가 생기면 여기에 더한다.
        return type == CurrencyType.Gem;
    }
}
