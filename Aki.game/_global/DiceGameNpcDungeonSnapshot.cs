using System.Runtime.CompilerServices;
using Aki.Protocol;

public class DiceGameNpcDungeonSnapshot
{
	public int Id { get; }

	public DiceGameChallengeType ChallengeType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int RankLevel { get; }

	public DiceGameChallengeStatus ChallengeStatus
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public long RewardPool { get; }

	public bool HasCost { get; }

	public int CostCurrency { get; }

	public DiceGameLoadoutSnapshot? Loadout { get; }

	public DiceGameNpcDungeonSnapshot(DiceGameNpcDungeonInfo dungeonInfo)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Id = dungeonInfo.Id;
		ChallengeType = dungeonInfo.ChallengeType;
		RankLevel = dungeonInfo.RankLevel;
		ChallengeStatus = dungeonInfo.ChallengeStatus;
		RewardPool = dungeonInfo.RewardPool;
		HasCost = dungeonInfo.HasCost;
		CostCurrency = dungeonInfo.CostCurrency;
		Loadout = ((dungeonInfo.Loadout == null) ? null : new DiceGameLoadoutSnapshot(dungeonInfo.Loadout));
	}
}
