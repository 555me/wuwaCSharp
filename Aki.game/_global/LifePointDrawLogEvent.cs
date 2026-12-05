public class LifePointDrawLogEvent : PlayerCommonLogData
{
	public int i_config_id;

	public int i_group_entity_id;

	public string s_type_name = "";

	public int i_result;

	public int i_try_count;

	public override string event_id { get; set; } = "1704";
}
