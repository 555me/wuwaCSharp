public class InstReactionLogRecord : ReactionLogRecord
{
	public int i_inst_id;

	public string s_fight_id = "";

	public override string event_id { get; set; } = "102807";

	public InstReactionLogRecord(int inst_id, string fight_id)
	{
		i_inst_id = inst_id;
		s_fight_id = fight_id;
	}
}
