// 출석 한 칸의 보상이 지키는 약속. SO의 기획 값(AttendanceReward)과 서버가 보낸 값(AttendanceRewardDTO)이 함께 따른다.
public interface IAttendanceRewardData
{
    // 보상을 재화로 바꾼다. 종류나 수량이 잘못되었으면 ArgumentException 계열 예외를 던진다.
    Currency ToCurrency();
}
