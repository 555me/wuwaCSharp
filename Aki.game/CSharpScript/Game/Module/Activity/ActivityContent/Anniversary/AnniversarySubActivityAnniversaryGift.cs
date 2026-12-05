using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityAnniversaryGift : AnniversarySubActivityDataBase
{
	private ActivityTimePointRewardData? ActivityDataCache;

	public ActivityTimePointRewardData? ActivityData
	{
		get
		{
			if (ActivityDataCache == null)
			{
				ActivityDataCache = GetActivityData() as ActivityTimePointRewardData;
			}
			return ActivityDataCache;
		}
	}

	public AnniversarySubActivityAnniversaryGift(int id)
		: base(id)
	{
	}

	public override (int, int) GetCurrentProgress()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		IReadOnlyList<TimePointRewardActivity> timePointRewardListByActivityId = ActivityTimePointRewardConfig.Instance.GetTimePointRewardListByActivityId(ActivityId);
		IntPair value;
		if (timePointRewardListByActivityId != null)
		{
			foreach (TimePointRewardActivity item in timePointRewardListByActivityId)
			{
				TimePointRewardActivity current = item;
				for (int i = 0; i < current.RewardsLength; i++)
				{
					Nullable val = current.Rewards(i);
					if (val.HasValue)
					{
						value = val.Value;
						if (value.Item1 == 74)
						{
							int num3 = num;
							value = val.Value;
							num = num3 + value.Item2;
						}
					}
				}
			}
		}
		List<TimePointRewardData> list = (GetActivityData() as ActivityTimePointRewardData)?.GetRewardDataList();
		if (list != null)
		{
			foreach (TimePointRewardData item2 in list)
			{
				Nullable timePointRewardById = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(item2.Id);
				if (!timePointRewardById.HasValue)
				{
					continue;
				}
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					TimePointRewardActivity value2 = timePointRewardById.Value;
					if (num5 >= value2.RewardsLength)
					{
						break;
					}
					value2 = timePointRewardById.Value;
					Nullable val2 = value2.Rewards(num4);
					if (val2.HasValue)
					{
						value = val2.Value;
						if (value.Item1 == 74 && item2.RewardState == ETimePointRewardState.UnlockAndClaimed)
						{
							int num6 = num2;
							value = val2.Value;
							num2 = num6 + value.Item2;
						}
					}
					num4++;
				}
			}
		}
		return (num2, num);
	}
}
