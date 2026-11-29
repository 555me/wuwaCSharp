public class WuWaGoGameplayFinishEvent : PlayerCommonLogData
{
	public int i_level_play_id;

	public int i_result_type;

	public int savepoint_count;

	public int back_count;

	public int reset_count;

	public int tip_count;

	public override string event_id { get; set; } = "1929";
}
