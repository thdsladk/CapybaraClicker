using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 attendance_rewards 테이블 한 행. 출석 한 칸의 보상(일차, 재화 종류, 수량)이다.
[Table("attendance_rewards")]
public class AttendanceRewardRow : BaseModel
{
    [PrimaryKey("day", true)]
    public long Day { get; set; }

    [Column("type")]
    public string Type { get; set; }

    [Column("amount")]
    public long Amount { get; set; }

    // 서버가 보낸 보상과 같은 DTO로 바꿔, 같은 검사(AttendanceRewardTable.ToCurrencies)를 거치게 한다.
    public AttendanceRewardDTO ToDTO()
    {
        return new AttendanceRewardDTO { day = (int)Day, type = Type, amount = (int)Amount };
    }
}
