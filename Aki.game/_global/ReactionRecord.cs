public class ReactionRecord
{
	public int role_id;

	public int reaction;

	public int trigger_count;

	public int damage;

	public ReactionRecord(int roleId, int reactionNumber)
	{
		role_id = roleId;
		reaction = reactionNumber;
	}
}
