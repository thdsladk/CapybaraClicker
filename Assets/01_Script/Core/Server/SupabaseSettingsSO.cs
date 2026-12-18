using UnityEngine;

// Supabase 프로젝트에 접속할 주소와 공개 키를 담는 설정 에셋. Inspector에서 채우고 코드에서는 읽기만 한다.
[CreateAssetMenu(fileName = "SupabaseSettings", menuName = "CapybaraClicker/Supabase Settings")]
public class SupabaseSettingsSO : ScriptableObject
{
    // 프로젝트 주소(예: https://xxxx.supabase.co).
    [SerializeField] private string _url;

    // 공개 키(publishable key). RLS가 막아 주므로 클라이언트에 넣어도 된다. secret 키는 넣지 않는다.
    [SerializeField] private string _publishableKey;

    public string Url => _url;
    public string PublishableKey => _publishableKey;
}
