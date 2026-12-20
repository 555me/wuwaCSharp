public class MechaMusicPlayLogEvent : PlayerCommonLogData
{
	public int i_item_id;

	public int i_album_id;

	public override string event_id { get; set; } = "1873";
}
