public class FurnitureDesignLogEvent : PlayerCommonLogData
{
	public int i_area_id;

	public int i_slot_id;

	public int i_sub_slot_index;

	public int i_new_furniture_id;

	public int i_old_furniture_id;

	public int i_type;

	public int i_if_finish;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1835";
}
