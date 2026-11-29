using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlRecommendUtil
{
	public static bool IsItemRecommended(int itemConfigId, int roleId, int challengeId, int roundNum)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int occupationId = GetOccupationId(roleId);
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(itemConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return false;
		}
		DangoBrawlItem value = dangoBrawlItemById.Value;
		if (!CheckOccupation(value.GetRecommendOccupationArray(), occupationId))
		{
			return false;
		}
		if (!CheckRoundQuality(dangoBrawlItemById.Value, challengeId, roundNum))
		{
			return false;
		}
		return true;
	}

	public static bool IsEvtRecommended(int evtConfigId, int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable shopEvtConfigById = DangoBrawlConfig.Instance.GetShopEvtConfigById(evtConfigId);
		if (!shopEvtConfigById.HasValue)
		{
			return false;
		}
		DangoBrawlShopEvt value = shopEvtConfigById.Value;
		return CheckOccupation(value.GetRecommendOccupationArray(), GetOccupationId(roleId));
	}

	private static int GetOccupationId(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
		if (!roleConfigById.HasValue)
		{
			return 0;
		}
		DangoBrawlRole valueOrDefault = roleConfigById.GetValueOrDefault();
		return valueOrDefault.OccupationId;
	}

	private static bool CheckOccupation(int[] recommendOccupations, int occupation)
	{
		if (recommendOccupations.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < recommendOccupations.Length; i++)
		{
			if (recommendOccupations[i] == occupation)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckRoundQuality(DangoBrawlItem item, int challengeId, int roundNum)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlChallengeById = DangoBrawlConfig.Instance.GetDangoBrawlChallengeById(challengeId);
		if (!dangoBrawlChallengeById.HasValue)
		{
			return false;
		}
		int num = roundNum - 1;
		if (num >= 0)
		{
			DangoBrawlChallenge value = dangoBrawlChallengeById.Value;
			if (num < value.RecommendQualityLength)
			{
				value = dangoBrawlChallengeById.Value;
				Nullable val = value.RecommendQuality(num);
				if (!val.HasValue)
				{
					return false;
				}
				int quality = item.Quality;
				DicIntInt value2 = val.Value;
				return quality >= value2.Value;
			}
		}
		return false;
	}
}
