using System;
using Aki.Config;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonData
{
	private readonly int ShareId;

	private readonly int LimitChallengeTimes;

	private readonly EInstanceCostType CostTypeInternal;

	private int ChallengedTimesInternal;

	public int ChallengedTimes
	{
		get
		{
			return ChallengedTimesInternal;
		}
		set
		{
			ChallengedTimesInternal = value;
		}
	}

	public EInstanceCostType CostType => CostTypeInternal;

	public int LimitChallengedTimes => LimitChallengeTimes;

	public int LeftChallengedTimes
	{
		get
		{
			int num = LimitChallengedTimes - ChallengedTimesInternal;
			if (num < 0)
			{
				return 0;
			}
			return num;
		}
	}

	public bool CanRepeatChallenge => LimitChallengedTimes <= 0;

	public bool CanChallenge
	{
		get
		{
			if (CanRepeatChallenge)
			{
				return true;
			}
			if (CostTypeInternal == EInstanceCostType.ComeTimeNotReward || CostTypeInternal == EInstanceCostType.RewardTimeNotReward)
			{
				return true;
			}
			return ChallengedTimes < LimitChallengedTimes;
		}
	}

	public bool CanReward
	{
		get
		{
			if (CanRepeatChallenge)
			{
				return true;
			}
			if (CostTypeInternal == EInstanceCostType.ComeTimeNotComing || CostTypeInternal == EInstanceCostType.RewardTimeNotComing)
			{
				return true;
			}
			if (CostTypeInternal == EInstanceCostType.ComeTimeNotReward)
			{
				return ChallengedTimes <= LimitChallengedTimes;
			}
			return ChallengedTimes < LimitChallengedTimes;
		}
	}

	public InstanceDungeonData(int shareId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ShareId = shareId;
		Nullable countConfig = InstanceDungeonConfig.Instance.GetCountConfig(ShareId);
		int limitChallengeTimes;
		InstanceEnterControl valueOrDefault;
		if (!countConfig.HasValue)
		{
			limitChallengeTimes = 0;
		}
		else
		{
			valueOrDefault = countConfig.GetValueOrDefault();
			limitChallengeTimes = valueOrDefault.EnterCount;
		}
		LimitChallengeTimes = limitChallengeTimes;
		int costTypeInternal;
		if (!countConfig.HasValue)
		{
			costTypeInternal = 0;
		}
		else
		{
			valueOrDefault = countConfig.GetValueOrDefault();
			costTypeInternal = valueOrDefault.EnterCountConsumeType;
		}
		CostTypeInternal = (EInstanceCostType)costTypeInternal;
	}
}
