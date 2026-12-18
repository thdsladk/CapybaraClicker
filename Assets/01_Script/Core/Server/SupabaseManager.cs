using Supabase;
using UnityEngine;

// Supabase Client를 하나만 만들어 들고 있는 싱글톤. 인증과 데이터 저장소가 같은 로그인 세션을 쓰게 한다.
public class SupabaseManager : SingletonBehaviour<SupabaseManager>
{
    [SerializeField] private SupabaseSettingsSO _settings;

    public Client Client { get; private set; }

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 로그인 세션이 남도록 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 설정 에셋의 주소와 공개 키로 Client를 만든다.
        Client = new Client(_settings.Url, _settings.PublishableKey);
    }
}
