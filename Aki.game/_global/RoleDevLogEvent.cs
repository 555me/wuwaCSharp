public class RoleDevLogEvent : PlayerCommonLogData
{
	public int i_role_id;

	public int i_role_type;

	public int i_main_page;

	public int i_sub_page;

	public int i_type;

	public int i_status;

	public int i_core;

	public override string event_id { get; set; } = "1807";
}
