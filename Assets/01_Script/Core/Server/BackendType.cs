// 로그인과 플레이어 데이터 저장을 어디에서 할지 정하는 종류. AccountManager의 Inspector에서 고르고, PlayerDataManager도 같은 값을 따른다.
public enum BackendType
{
    // 기기의 PlayerPrefs에 계정과 데이터를 둔다. 서버가 필요 없다.
    Local,

    // 게임 서버를 거치지 않고 Supabase(BaaS)에 바로 붙는다(2tier). LoginScene에 SupabaseManager가 있어야 한다.
    Supabase,

    // 직접 만든 파이썬 게임 서버를 거쳐 Supabase에 붙는다(3tier). 게임 서버가 켜져 있어야 한다.
    Server
}
