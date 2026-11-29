public class ShareEvent : PlayerCommonLogData
{
	public int i_share_channel;

	public int i_share_result;

	public int i_share_scene;

	public int i_extra_choose;

	public override string event_id { get; set; } = "1053";
}
