public class InstRoleStateRecord : RoleStateRecord
{
	public int i_inst_id;

	public string s_fight_id = "";

	public override string event_id { get; set; } = "102804";

	public InstRoleStateRecord(int roleId, int inst_id, string fight_id)
		: base(roleId)
	{
		i_inst_id = inst_id;
		s_fight_id = fight_id;
	}
}
