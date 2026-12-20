using System.Runtime.CompilerServices;
using Aki.Protocol;

public sealed class DiceGameEntryContext
{
	public int ActivityId { get; init; }

	public int NpcId { get; init; }

	public int InstanceId { get; init; }

	public int DungeonGroupId { get; init; }

	public DiceGameChallengeType ChallengeType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int RankLevel { get; init; }

	public int NpcRankLevel { get; init; }

	public int BetAmount { get; init; }

	public int LoadoutIndex { get; init; }

	public DiceGameLoadoutSnapshot? SelfLoadout { get; init; }

	public DiceGameLoadoutSnapshot? NpcLoadout { get; init; }

	public long RewardPool { get; init; }

	public int WeatherId { get; init; }

	public int CostItemId { get; init; }

	public bool IsBoss { get; init; }

	public bool IsFirstClear { get; init; }
}
