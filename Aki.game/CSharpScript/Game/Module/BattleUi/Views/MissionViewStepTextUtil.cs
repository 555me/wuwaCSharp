using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

namespace CSharpScript.Game.Module.BattleUi.Views;

public static class MissionViewStepTextUtil
{
	public static string GetStepTextByConfig(long incId, MissionViewStepTextInfoBase config)
	{
		switch (config.ShowSource)
		{
		case EMissionItemViewDataSource.BehaviorTree:
		{
			BehaviorTreeStepTextInfo behaviorTreeStepTextInfo = (BehaviorTreeStepTextInfo)config;
			return GeneralLogicTreeController.Instance.GetTitleText(incId, behaviorTreeStepTextInfo.TidTitle, behaviorTreeStepTextInfo.QuestScheduleType, behaviorTreeStepTextInfo.UsePreStateText, behaviorTreeStepTextInfo.CustomPlaceholderBindingProgressList);
		}
		case EMissionItemViewDataSource.FishingEntrust:
			return GetFishingEntrustStepText(config as FishingEntrustStepTextInfo);
		case EMissionItemViewDataSource.LackResourceQuest:
			return GetLackResourceQuestStepText(config as LackResourceQuestTextInfo);
		default:
			return string.Empty;
		}
	}

	private static string GetFishingEntrustStepText(FishingEntrustStepTextInfo config)
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(config.TidTitle);
		int itemCountByItemId = DockyardModel.Instance.GetItemCountByItemId(config.ProgressTargetId);
		int entrustProgressTotalCount = GetEntrustProgressTotalCount(config.ProgressTargetId);
		int value = Math.Min(itemCountByItemId, entrustProgressTotalCount);
		return $"{configTextByKey.Replace("{0}", entrustProgressTotalCount.ToString())}({value}/{entrustProgressTotalCount})";
	}

	private static string GetLackResourceQuestStepText(LackResourceQuestTextInfo config)
	{
		return TextConfig.Instance.GetTextById(config.TidTitle);
	}

	public static int GetEntrustProgressTotalCount(int targetItemId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int currentTraceEntrust = FishingQuestModel.Instance.CurrentTraceEntrust;
		if (currentTraceEntrust == 0)
		{
			return 0;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(currentTraceEntrust);
		if (!fishingEntrust.HasValue)
		{
			return 0;
		}
		FishingEntrust value = fishingEntrust.Value;
		if (value.EntrustType == 2)
		{
			return 0;
		}
		value = fishingEntrust.Value;
		return value.GetEntrustTarget(targetItemId).GetValueOrDefault();
	}

	public static bool CheckStepTextSame(MissionViewStepTextInfoBase? a, MissionViewStepTextInfoBase? b)
	{
		return a?.TidTitle == b?.TidTitle;
	}

	public static bool CheckTextEqual(IMissionItemViewShowData? data1, IMissionItemViewShowData? data2)
	{
		if (data1 == data2)
		{
			return true;
		}
		if (data1 == null || data2 == null)
		{
			return false;
		}
		if (!CheckStepTextSame(data1.MainStepInfo, data2.MainStepInfo))
		{
			return false;
		}
		if (data1.SubStepInfos == data2.SubStepInfos)
		{
			return true;
		}
		if (data1.SubStepInfos == null || data2.SubStepInfos == null)
		{
			return false;
		}
		if (data1.SubStepInfos.Count != data2.SubStepInfos.Count)
		{
			return false;
		}
		for (int i = 0; i < data1.SubStepInfos.Count; i++)
		{
			if (!CheckStepTextSame(data1.SubStepInfos[i], data2.SubStepInfos[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckShowConfigEmpty(IMissionItemViewShowData data)
	{
		if (!string.IsNullOrEmpty(data.TitleTextKey) && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(data.TitleTextKey)))
		{
			return false;
		}
		if (data.MainStepInfo != null && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(data.MainStepInfo.TidTitle)))
		{
			return false;
		}
		if (data.SubStepInfos != null)
		{
			foreach (MissionViewStepTextInfoBase subStepInfo in data.SubStepInfos)
			{
				if (!string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(subStepInfo.TidTitle)))
				{
					return false;
				}
			}
		}
		return true;
	}
}
