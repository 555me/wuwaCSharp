using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityDangoRun : AnniversarySubActivityDataBase
{
	private RacingBetsSeasonData? ActivityDataCache;

	public RacingBetsSeasonData? ActivityData
	{
		get
		{
			if (ActivityDataCache == null)
			{
				ActivityDataCache = GetActivityData() as RacingBetsSeasonData;
			}
			return ActivityDataCache;
		}
	}

	public AnniversarySubActivityDangoRun(int id)
		: base(id)
	{
	}

	public string? GetCurrentDangoIconStr()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData == null)
		{
			return null;
		}
		RacingBetsLegMatchData curLegMatchData = racingBetsSeasonData.GetCurLegMatchData();
		if (curLegMatchData == null || !curLegMatchData.HasBetting || curLegMatchData.BetDangoId == 0)
		{
			return null;
		}
		if (racingBetsSeasonData.IsFinalLegMatch(curLegMatchData.Id) && curLegMatchData.GetLegMatchState() >= ERacingBetsLegMatchState.EndOfMatch)
		{
			return null;
		}
		Nullable dangoById = DangoConfig.Instance.GetDangoById(curLegMatchData.BetDangoId);
		if (!dangoById.HasValue)
		{
			return null;
		}
		Dango value = dangoById.Value;
		return value.IconSmall;
	}

	public override (int, int) GetCurrentProgress()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		int activityId = ActivityId;
		IReadOnlyList<RacingBetsReward> racingBetsRewardList = RacingBetsConfig.Instance.GetRacingBetsRewardList(activityId);
		DicIntInt value;
		if (racingBetsRewardList != null)
		{
			foreach (RacingBetsReward item in racingBetsRewardList)
			{
				RacingBetsReward current = item;
				if (current.RewardType != 1 && current.RewardType != 3)
				{
					continue;
				}
				for (int i = 0; i < current.TargetRewardLength; i++)
				{
					Nullable val = current.TargetReward(i);
					if (val.HasValue)
					{
						value = val.Value;
						if (value.Key == 74)
						{
							int num3 = num;
							value = val.Value;
							num = num3 + value.Value;
						}
					}
				}
			}
		}
		RacingBetsSeasonData activityData = ActivityData;
		if (activityData == null || activityData.CheckIfClose())
		{
			int progressFromAnniversaryRemainder = GetProgressFromAnniversaryRemainder();
			num2 = Math.Max(0, Math.Min(progressFromAnniversaryRemainder, num));
			return (num2, num);
		}
		RacingBetsGroupRewardData groupRewardData = activityData.GetGroupRewardData(ERacingBetsRewardType.BetsCount);
		RacingBetsGroupRewardData groupRewardData2 = activityData.GetGroupRewardData(ERacingBetsRewardType.DailyEarn);
		RacingBetsReward value2;
		foreach (RacingBetsRewardData rewardData in groupRewardData.GetRewardDataList())
		{
			Nullable rewardConfig = rewardData.RewardConfig;
			if (!rewardConfig.HasValue)
			{
				continue;
			}
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				value2 = rewardConfig.Value;
				if (num5 >= value2.TargetRewardLength)
				{
					break;
				}
				value2 = rewardConfig.Value;
				Nullable val2 = value2.TargetReward(num4);
				if (val2.HasValue)
				{
					value = val2.Value;
					if (value.Key == 74 && rewardData.IsTaskReceived())
					{
						int num6 = num2;
						value = val2.Value;
						num2 = num6 + value.Value;
					}
				}
				num4++;
			}
		}
		foreach (RacingBetsRewardData rewardData2 in groupRewardData2.GetRewardDataList())
		{
			Nullable rewardConfig2 = rewardData2.RewardConfig;
			if (!rewardConfig2.HasValue)
			{
				continue;
			}
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				value2 = rewardConfig2.Value;
				if (num8 >= value2.TargetRewardLength)
				{
					break;
				}
				value2 = rewardConfig2.Value;
				Nullable val3 = value2.TargetReward(num7);
				if (val3.HasValue)
				{
					value = val3.Value;
					if (value.Key == 74 && rewardData2.IsTaskReceived())
					{
						int num9 = num2;
						value = val3.Value;
						num2 = num9 + value.Value;
					}
				}
				num7++;
			}
		}
		return (num2, num);
	}

	private int GetProgressFromAnniversaryRemainder()
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(97);
		if (activitiesByType == null || activitiesByType.Count == 0)
		{
			return 0;
		}
		if (!(activitiesByType[0] is AnniversaryActivityData anniversaryActivityData))
		{
			return 0;
		}
		int personalCurProgress = anniversaryActivityData.GetPersonalCurProgress();
		int num = 0;
		EAnniversarySubId[] array = new EAnniversarySubId[3]
		{
			EAnniversarySubId.AnniversaryGift,
			EAnniversarySubId.Pinball,
			EAnniversarySubId.WuWuPack
		};
		foreach (EAnniversarySubId id in array)
		{
			AnniversarySubActivityDataBase targetSubActivityData = anniversaryActivityData.GetTargetSubActivityData(id);
			if (targetSubActivityData != null)
			{
				int item = targetSubActivityData.GetCurrentProgress().Item1;
				num += item;
			}
		}
		return personalCurProgress - num;
	}
}
