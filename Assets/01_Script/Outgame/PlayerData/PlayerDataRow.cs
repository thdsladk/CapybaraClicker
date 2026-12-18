using System.Text.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 player_data 테이블 한 행. 플레이어마다 한 행이 있고, data 칸에 플레이어 데이터가 JSON으로 들어 있다.
[Table("player_data")]
public class PlayerDataRow : BaseModel
{
    // 두 번째 값 true: 키를 DB가 만들지 않으므로 저장할 때 함께 보낸다.
    [PrimaryKey("user_id", true)]
    public string UserId { get; set; }

    [Column("data")]
    public JsonElement Data { get; set; }
}
