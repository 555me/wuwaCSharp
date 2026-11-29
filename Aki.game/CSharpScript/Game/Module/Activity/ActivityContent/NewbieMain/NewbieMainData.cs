using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public class NewbieMainData : ActivityBaseData
{
	private readonly Dictionary<int, NewbieMainTabData> TabDataMap = new Dictionary<int, NewbieMainTabData>();

	private HashSet<int> TakenScoreRewardIds = new HashSet<int>();

	private int ProgressScoreInternal;

	public int ProgressScore => ProgressScoreInternal;

	protected override void PhraseEx(ActivityData data)
	{
		NewbieMainActivityPb newbieMainActivityPb = data.NewbieMainActivityPb;
		if (newbieMainActivityPb != null)
		{
			ParseTabs((IList<NewbieMainTabPb>)newbieMainActivityPb.NewbieMainTabs);
			ParseTakenRewards((IList<int>)newbieMainActivityPb.TakenScoreRewardIds);
			ProgressScoreInternal = newbieMainActivityPb.ProgressScore;
		}
	}

	private void ParseTabs(IList<NewbieMainTabPb> tabs)
	{
		TabDataMap.Clear();
		if (tabs == null)
		{
			return;
		}
		foreach (NewbieMainTabPb tab in tabs)
		{
			NewbieMainTabData newbieMainTabData = new NewbieMainTabData(tab.TabId);
			newbieMainTabData.SetCompletedTaskIds((IEnumerable<int>)tab.CompletedTaskIds);
			TabDataMap[tab.TabId] = newbieMainTabData;
		}
	}

	private void ParseTakenRewards(IList<int> ids)
	{
		TakenScoreRewardIds = new HashSet<int>(ids ?? new List<int>());
	}

	public void UpdateTabs(IList<NewbieMainTabPb> tabs)
	{
		if (tabs == null)
		{
			return;
		}
		foreach (NewbieMainTabPb tab in tabs)
		{
			if (!TabDataMap.TryGetValue(tab.TabId, out NewbieMainTabData value))
			{
				value = new NewbieMainTabData(tab.TabId);
				TabDataMap[tab.TabId] = value;
			}
			value.SetCompletedTaskIds((IEnumerable<int>)tab.CompletedTaskIds);
		}
	}

	public void UpdateProgressScore(int score)
	{
		ProgressScoreInternal = score;
	}

	public void AddTakenScoreRewardIds(IList<int> ids)
	{
		foreach (int id in ids)
		{
			TakenScoreRewardIds.Add(id);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsScoreRewardTaken(int rewardId)
	{
		return TakenScoreRewardIds.Contains(rewardId);
	}

	public HashSet<int> GetTakenScoreRewardIds()
	{
		return TakenScoreRewardIds;
	}

	public NewbieMainTabData? GetTabData(int tabId)
	{
		if (!TabDataMap.TryGetValue(tabId, out NewbieMainTabData value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<int, NewbieMainTabData> GetAllTabData()
	{
		return TabDataMap;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActReward> rewardListByActivityId = NewbieMainConfig.Instance.GetRewardListByActivityId(Id);
		if (rewardListByActivityId == null)
		{
			return false;
		}
		foreach (NewbieMainActReward item in rewardListByActivityId)
		{
			NewbieMainActReward current = item;
			if (!TakenScoreRewardIds.Contains(current.Id) && ProgressScoreInternal >= current.Score)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActReward> rewardListByActivityId = NewbieMainConfig.Instance.GetRewardListByActivityId(Id);
		if (rewardListByActivityId == null || rewardListByActivityId.Count == 0)
		{
			return false;
		}
		foreach (NewbieMainActReward item in rewardListByActivityId)
		{
			NewbieMainActReward current = item;
			if (!TakenScoreRewardIds.Contains(current.Id))
			{
				return false;
			}
		}
		return true;
	}
}
