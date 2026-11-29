public class CiacconaEnterMainViewLogEvent : PlayerCommonLogData
{
	public int i_trigger_type;

	public override string event_id { get; set; } = "156003";

	public CiacconaEnterMainViewLogEvent(int triggerType)
	{
		i_trigger_type = triggerType;
	}
}
