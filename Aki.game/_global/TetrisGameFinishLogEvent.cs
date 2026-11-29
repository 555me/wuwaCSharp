public class TetrisGameFinishLogEvent : PlayerCommonLogData
{
	public int i_config_id;

	public int i_result_type;

	public int i_score;

	public override string event_id { get; set; } = "1853";
}
