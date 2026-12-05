public class UiInteractRouletteLogEvent : PlayerCommonLogData
{
	public int i_old_count;

	public int i_new_count;

	public int i_inst_id;

	public double i_cost_time;

	public long i_skill_id;

	public override string event_id { get; set; } = "1808";
}
