public class BirthdaySelectRoleEvent : PlayerCommonLogData
{
	public int i_role_id;

	public bool b_if_selected_role;

	public int i_birthday_count;

	public int i_trigger_type;

	public int bird_round_id;

	public override string event_id { get; set; } = "1062";
}
