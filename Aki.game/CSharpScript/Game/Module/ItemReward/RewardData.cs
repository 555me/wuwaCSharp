using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardData<T> : IRewardDataInterface where T : IRewardInfo
{
	private T? RewardInfo;

	public IExtendRewardInfo? ExtendRewardInfo { get; set; }

	public Dictionary<int, RewardItemData> ItemConfigIdMap { get; set; } = new Dictionary<int, RewardItemData>();

	public Dictionary<int, RewardItemData> ItemUniqueIdMap { get; set; } = new Dictionary<int, RewardItemData>();

	public RewardData(T? rewardInfo = default(T?), IExtendRewardInfo? extendRewardInfo = null)
	{
		if (rewardInfo != null)
		{
			RewardInfo = rewardInfo;
		}
		if (extendRewardInfo != null)
		{
			ExtendRewardInfo = extendRewardInfo;
			return;
		}
		ExtendRewardInfo = new ExtendRewardInfo
		{
			ItemList = new List<RewardItemData>()
		};
	}

	public RewardData<T> InheritData(IRewardDataInterface? copyRewardData)
	{
		if (copyRewardData == null)
		{
			return this;
		}
		ExtendRewardInfo = copyRewardData.ExtendRewardInfo;
		ItemConfigIdMap = copyRewardData.ItemConfigIdMap;
		ItemUniqueIdMap = copyRewardData.ItemUniqueIdMap;
		return this;
	}

	public void SetItemList(List<RewardItemData>? rewardItemList)
	{
		if (rewardItemList == null)
		{
			return;
		}
		ExtendRewardInfo.ItemList = rewardItemList;
		foreach (RewardItemData rewardItem in rewardItemList)
		{
			int uniqueId = rewardItem.UniqueId;
			if (uniqueId > 0)
			{
				ItemUniqueIdMap[uniqueId] = rewardItem;
				continue;
			}
			int configId = rewardItem.ConfigId;
			if (configId > 0)
			{
				if (!ItemConfigIdMap.TryGetValue(configId, out RewardItemData value))
				{
					ItemConfigIdMap[configId] = rewardItem;
					break;
				}
				value.Count += rewardItem.Count;
			}
		}
	}

	public void AddItem(RewardItemData rewardItemData)
	{
		List<RewardItemData> list = GetItemList();
		if (list == null)
		{
			list = new List<RewardItemData>();
		}
		int uniqueId = rewardItemData.UniqueId;
		if (uniqueId > 0)
		{
			list.Add(rewardItemData);
			ItemUniqueIdMap[uniqueId] = rewardItemData;
			return;
		}
		int configId = rewardItemData.ConfigId;
		if (configId > 0)
		{
			if (!ItemConfigIdMap.TryGetValue(configId, out RewardItemData value))
			{
				list.Add(rewardItemData);
				ItemConfigIdMap[configId] = rewardItemData;
			}
			else
			{
				value.Count += rewardItemData.Count;
			}
		}
	}

	public void AddItemList(IReadOnlyList<RewardItemData> itemList)
	{
		if (itemList == null)
		{
			return;
		}
		foreach (RewardItemData item in itemList)
		{
			AddItem(item);
		}
	}

	public void SetProgressQueue(List<IRewardProgress>? progressQueue = null)
	{
		ExtendRewardInfo.ProgressQueue = progressQueue;
	}

	public void SetExploreRecordInfo(IRewardExploreRecord exploreRecordInfo)
	{
		ExtendRewardInfo.ExploreRecordInfo = exploreRecordInfo;
	}

	public void SetExploreBarDataList(List<IRewardExploreBar> exploreBarDataList)
	{
		ExtendRewardInfo.ExploreBarDataList = exploreBarDataList;
	}

	public void SetButtonInfoList(List<IRewardExploreConfirmButton> buttonInfoList)
	{
		ExtendRewardInfo.ButtonInfoList = buttonInfoList;
	}

	public void SetExploreFriendDataList(List<IRewardExploreFriendData> friendDataList)
	{
		ExtendRewardInfo.ExploreFriendDataList = friendDataList;
	}

	public void SetTargetReached(List<IRewardExploreTargetReached> targetReached)
	{
		ExtendRewardInfo.TargetReached = targetReached;
	}

	public void SetHalfAreaData(IRewardExploreScoreBelongHalfArea halfAreaData)
	{
		ExtendRewardInfo.ScoreHalfArea = halfAreaData;
	}

	public void SetStateToggle(IRewardExploreToggle stateToggle)
	{
		ExtendRewardInfo.StateToggle = stateToggle;
	}

	public void SetAccumulatedScoreData(AccumulatedScoreData scoreData)
	{
		ExtendRewardInfo.AccumulatedScoreData = scoreData;
	}

	public void SetBabelTowerSuccessData(IBabelTowerSuccessData data)
	{
		ExtendRewardInfo.BabelTowerSuccessData = data;
	}

	public void SetDangoAbyssSuccessData(IDangoAbyssSuccessData data)
	{
		ExtendRewardInfo.DangoAbyssSuccessData = data;
	}

	public void SetHonamiTowerSuccessData(IHonamiTowerSuccessData data)
	{
		ExtendRewardInfo.HonamiTowerSuccessData = data;
	}

	public void SetRoguelikeBossChallengeData(IRoguelikeBossChallengeData data)
	{
		ExtendRewardInfo.RoguelikeBossChallengeData = data;
	}

	public void SetScoreReached(ReachTargetData scoreReached)
	{
		ExtendRewardInfo.ScoreReached = scoreReached;
	}

	public void SetRewardInfo(T rewardInfo)
	{
		RewardInfo = rewardInfo;
	}

	public T GetRewardInfo()
	{
		return RewardInfo;
	}

	public IExtendRewardInfo? GetExtendRewardInfo()
	{
		return ExtendRewardInfo;
	}

	public List<RewardItemData>? GetItemList()
	{
		return ExtendRewardInfo.ItemList;
	}

	public RewardItemData? GetItemByConfigId(int configId)
	{
		ItemConfigIdMap.TryGetValue(configId, out RewardItemData value);
		return value;
	}

	public RewardItemData? GetItemByUniqueId(int uniqueId)
	{
		ItemUniqueIdMap.TryGetValue(uniqueId, out RewardItemData value);
		return value;
	}
}
