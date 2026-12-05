public class DirectTrainOpenModuleLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_id;

	public int i_quest_id;

	public int i_if_finish;

	public int i_unlock;

	public override string event_id { get; set; } = "1112";
}
