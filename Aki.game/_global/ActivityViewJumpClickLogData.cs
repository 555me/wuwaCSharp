public class ActivityViewJumpClickLogData : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_activity_type;

	public int i_unlock;

	public int i_scene;

	public override string event_id { get; set; } = "1021";
}
