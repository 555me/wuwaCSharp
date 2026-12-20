using System;
using System.Collections.Generic;
using Aki.Config;

public class InfluenceInstance
{
	public readonly int Id;

	private int RewardIndexInternal;

	private EInfluenceRelation RelationInternal;

	public EInfluenceRelation Relation => RelationInternal;

	public int RewardIndex => RewardIndexInternal;

	public void SetRelation(EInfluenceRelation relation)
	{
		RelationInternal = relation;
	}

	public InfluenceInstance(int id, int rewardIndex, int relation)
	{
		Id = id;
		RewardIndexInternal = rewardIndex;
		RelationInternal = (EInfluenceRelation)relation;
	}

	public void SetReceiveReward(int rewardIndex)
	{
		RewardIndexInternal = rewardIndex;
	}

	public (bool IsReceived, IntPair Reward) GetCanReceiveReward()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(Id);
		if (influenceConfig.HasValue)
		{
			Influence value = influenceConfig.Value;
			IntPair[] array = value.ReputationReward();
			int num = RewardIndex + 1;
			if (num >= 0 && num < array.Length)
			{
				return (IsReceived: false, Reward: array[num]);
			}
			if (num == array.Length && RewardIndex >= 0)
			{
				return (IsReceived: true, Reward: array[RewardIndex]);
			}
		}
		return (IsReceived: false, Reward: default);
	}

	public List<IntPair> GetReward()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(Id);
		if (influenceConfig.HasValue)
		{
			List<IntPair> list = new List<IntPair>();
			Influence value = influenceConfig.Value;
			IntPair[] array = value.ReputationReward();
			foreach (IntPair item in array)
			{
				list.Add(item);
			}
			return list;
		}
		return new List<IntPair>();
	}
}
