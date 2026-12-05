public class SubPackageOutOfSpaceLogEvent : CommonLogData
{
	public string s_suit_name = "";

	public int i_resource_type;

	public bool b_if_storage_alert;

	public int i_required_space;

	public int i_remaining_space;

	public int i_role_id;

	public override string event_id { get; set; } = "1707";
}
