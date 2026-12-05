public class HoldingHandsRelation : NpcRelation
{
	public string? Key;

	public CharacterHoldingHandsComponent? Leader;

	public EHandType LeaderHandType = EHandType.Right;

	public CharacterHoldingHandsComponent? Follower;

	public EHandType FollowerHandType;

	public override ENpcRelationType RelationType => ENpcRelationType.HoldingHands;

	public bool IsValid()
	{
		if (Leader == null || !((EntityComponent)Leader).Valid)
		{
			return false;
		}
		if (Follower == null || !((EntityComponent)Follower).Valid)
		{
			return false;
		}
		return true;
	}
}
