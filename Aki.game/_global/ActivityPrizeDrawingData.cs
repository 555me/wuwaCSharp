using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

public class ActivityPrizeDrawingData : ActivityBaseData
{
	private static class EActivityPrizeDrawingStorageKey
	{
		public const int FirstOpenPage = 0;

		public const int LastReadTaskId = 1;
	}

	private int KujiId = -1;

	private readonly Dictionary<int, int> AwardInfoMap = new Dictionary<int, int>();

	private int CurrentQuestId = -1;

	protected override void PhraseEx(ActivityData data)
	{
		if (data == null || data.WuWuKujiActivityInfo == null)
		{
			return;
		}
		foreach (KujiAwardGroupPb item in data.WuWuKujiActivityInfo.KujiAwardGroupInfo)
		{
			AwardInfoMap[item.Id] = item.RewardedAmount;
		}
		KujiId = data.WuWuKujiActivityInfo.KujiId;
		CurrentQuestId = data.WuWuKujiActivityInfo.QuestId;
	}

	public int GetCostCoinId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KujiActivity value = ActivityPrizeDrawingConfig.Instance.GetKujiActivityByActivityId(Id).Value;
		return value.CostItemId;
	}

	public int GetCostCoinAmount()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KujiActivity value = ActivityPrizeDrawingConfig.Instance.GetKujiActivityByActivityId(Id).Value;
		return value.CostItemCount;
	}

	public IReadOnlyList<KujiAwardsGroup> GetAllAwardGroup()
	{
		return ActivityPrizeDrawingConfig.Instance.GetKujiAwardsGroupByKujiId(KujiId);
	}

	public List<IKujiAwardData> GetAllAwardItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		List<IKujiAwardData> list = new List<IKujiAwardData>();
		foreach (KujiAwardsGroup item in GetAllAwardGroup())
		{
			KujiAwardsGroup current = item;
			TItem tItem = RewardConfig.Instance.GetDropPackagePreviewItemList(current.RewardId)[0];
			list.Add(new KujiAwardData
			{
				ItemId = tItem.ItemData.ItemId,
				Count = tItem.Count,
				Times = current.Amount,
				Rare = current.Rank
			});
		}
		return list;
	}

	public int GetAwardCurrentAmount(int awardGroupId)
	{
		if (!AwardInfoMap.TryGetValue(awardGroupId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetAwardMaxAmount(int awardGroupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable kujiAwardsGroupById = ActivityPrizeDrawingConfig.Instance.GetKujiAwardsGroupById(awardGroupId);
		if (!kujiAwardsGroupById.HasValue)
		{
			return 0;
		}
		KujiAwardsGroup valueOrDefault = kujiAwardsGroupById.GetValueOrDefault();
		return valueOrDefault.Amount;
	}

	public bool IsGotAward(int awardGroupId)
	{
		return GetAwardCurrentAmount(awardGroupId) >= GetAwardMaxAmount(awardGroupId);
	}

	public int GetCurrentProgress()
	{
		int num = 0;
		foreach (int value in AwardInfoMap.Values)
		{
			num += value;
		}
		return num;
	}

	public int GetTotalProgress()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KujiAwardsGroup> kujiAwardsGroupByKujiId = ActivityPrizeDrawingConfig.Instance.GetKujiAwardsGroupByKujiId(KujiId);
		int num = 0;
		if (kujiAwardsGroupByKujiId != null)
		{
			foreach (KujiAwardsGroup item in kujiAwardsGroupByKujiId)
			{
				KujiAwardsGroup current = item;
				num += current.Amount;
			}
		}
		return num;
	}

	public bool IsAllFinished()
	{
		return GetCurrentProgress() >= GetTotalProgress();
	}

	public int? GetCurrentQuestId()
	{
		if (CurrentQuestId <= 0)
		{
			return null;
		}
		return CurrentQuestId;
	}

	public int GetQuestProgress()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		IReadOnlyList<KujiQuest> kujiQuestConfigByKujiId = ActivityPrizeDrawingConfig.Instance.GetKujiQuestConfigByKujiId(KujiId);
		for (int i = 0; i < kujiQuestConfigByKujiId.Count; i++)
		{
			QuestNewModel instance = QuestNewModel.Instance;
			KujiQuest val = kujiQuestConfigByKujiId[i];
			if ((int)instance.GetQuestState(val.CoinQuestId) != 3)
			{
				return i;
			}
		}
		return kujiQuestConfigByKujiId?.Count ?? 0;
	}

	public int GetQuestTotalProgress()
	{
		return ActivityPrizeDrawingConfig.Instance.GetKujiQuestConfigByKujiId(KujiId)?.Count ?? 0;
	}

	public bool IsQuestAllCompleted()
	{
		return GetQuestProgress() >= GetQuestTotalProgress();
	}

	public bool IsKujiQuestId(int questId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KujiQuest> kujiQuestConfigByKujiId = ActivityPrizeDrawingConfig.Instance.GetKujiQuestConfigByKujiId(KujiId);
		if (kujiQuestConfigByKujiId == null)
		{
			return false;
		}
		foreach (KujiQuest item in kujiQuestConfigByKujiId)
		{
			KujiQuest current = item;
			if (current.CoinQuestId == questId)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 0, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void ReadQuestRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, CurrentQuestId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsCurQuestReaded()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		bool flag = ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == CurrentQuestId;
		bool flag2 = (int)QuestNewModel.Instance.GetQuestState(CurrentQuestId) == 3;
		return flag | flag2;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, 0, 0) == 0 || !IsCurQuestReaded())
		{
			return true;
		}
		if (IsAllFinished())
		{
			return false;
		}
		if (HaveEnoughCoinToRoll() || NeedFinishGuideQuest())
		{
			return true;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsAllFinished();
	}

	public bool ShouldShowButtonRedDot()
	{
		if (IsAllFinished())
		{
			return false;
		}
		return HaveEnoughCoinToRoll();
	}

	public bool HaveEnoughCoinToRoll()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(GetCostCoinId()) >= GetCostCoinAmount();
	}

	public bool NeedFinishGuideQuest()
	{
		if (GetPreGuideQuestFinishState())
		{
			return false;
		}
		return GetUnFinishPreGuideQuestId() != QuestNewModel.Instance.GetCurTrackedQuest()?.Id;
	}

	public void OnAwardsUpdate(WuWuKujiGachaResponse? response)
	{
		if (response == null)
		{
			return;
		}
		foreach (SingleGachaAwardPb award in response.Awards)
		{
			int num = (AwardInfoMap.TryGetValue(award.GroupId, out var value) ? value : 0);
			AwardInfoMap[award.GroupId] = num + award.Times;
		}
		EventSystem.Instance.Emit(EEventName.OnPrizeDrawingRewardStatusChanged);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void QuestCompletedNotify(int questId)
	{
		List<int> preGuideQuestIds = GetPreGuideQuestIds();
		if ((preGuideQuestIds != null && preGuideQuestIds.Contains(questId)) || CurrentQuestId == questId)
		{
			EventSystem.Instance.Emit(EEventName.OnPrizeDrawingQuestUpdated);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void QuestAddNotify(int questId)
	{
		if (IsKujiQuestId(questId))
		{
			CurrentQuestId = questId;
			EventSystem.Instance.Emit(EEventName.OnPrizeDrawingQuestUpdated);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}
}
