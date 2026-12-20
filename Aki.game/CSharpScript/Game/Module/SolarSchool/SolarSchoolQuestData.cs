using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestData : SolarSchoolRecordBase
{
	private readonly HashSet<int> ActiveQuestSet = new HashSet<int>();

	private readonly Dictionary<int, SolarSchoolSingleQuestData> QuestMap = new Dictionary<int, SolarSchoolSingleQuestData>();

	private readonly Dictionary<int, SolarSchoolQuestNodeData> NodeIndex = new Dictionary<int, SolarSchoolQuestNodeData>();

	private readonly List<int> PendingNodeList = new List<int>();

	private readonly HashSet<int> TriggeredTodayLocationSet = new HashSet<int>();

	public IReadOnlyList<int>? LastPresentedInfoQuestIds { get; private set; }

	public IReadOnlyList<int> GetInfoQuestIds()
	{
		List<int> showingQuestIdList = GetShowingQuestIdList();
		List<int> list = new List<int>();
		for (int i = 0; i < showingQuestIdList.Count && i < 2; i++)
		{
			list.Add(showingQuestIdList[i]);
		}
		return list;
	}

	public void CachePresentedInfoQuestIds(IReadOnlyList<int> questIds)
	{
		LastPresentedInfoQuestIds = new List<int>(questIds);
	}

	public void ResetInfoPresentation()
	{
		LastPresentedInfoQuestIds = null;
		foreach (SolarSchoolSingleQuestData value in QuestMap.Values)
		{
			value.ConsumePendingSuccess();
		}
	}

	public bool IsQuestActive(int questId)
	{
		return ActiveQuestSet.Contains(questId);
	}

	public void SetQuestActive(int questId, bool notify = true)
	{
		bool flag = ActiveQuestSet.Add(questId);
		GetQuestData(questId)?.SetUnlocked(unlocked: true);
		if (flag & notify)
		{
			EventSystem.Instance.Emit(EEventName.SolarSchoolQuestUnlocked, questId);
		}
	}

	public void SetQuestInactive(int questId)
	{
		ActiveQuestSet.Remove(questId);
		GetQuestData(questId)?.SetUnlocked(unlocked: false);
	}

	public IReadOnlyCollection<int> GetActiveQuests()
	{
		return ActiveQuestSet;
	}

	public List<int> GetShowingQuestIdList()
	{
		List<int> list = new List<int>();
		foreach (SolarSchoolSingleQuestData value in QuestMap.Values)
		{
			if (value.IsAvailableShow && value.IsTree)
			{
				list.Add(value.QuestId);
			}
		}
		SortByShowPriority(list);
		return list;
	}

	public List<int> GetUnfinishedShowingQuestIdList()
	{
		List<int> list = new List<int>();
		foreach (SolarSchoolSingleQuestData value in QuestMap.Values)
		{
			if (value.IsAvailableShow && !value.ProgressRewarded && value.IsTree)
			{
				list.Add(value.QuestId);
			}
		}
		SortByShowPriority(list);
		return list;
	}

	private void SortByShowPriority(List<int> questIdList)
	{
		questIdList.Sort((int a, int b) =>
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolSingleQuestData? questData = GetQuestData(a);
			bool flag = questData != null && questData.QuestType == ESolarSchoolQuestShowType.Important;
			SolarSchoolSingleQuestData? questData2 = GetQuestData(b);
			bool value = questData2 != null && questData2.QuestType == ESolarSchoolQuestShowType.Important;
			int num = flag.CompareTo(value);
			if (num != 0)
			{
				return num;
			}
			num = GetShowRank(a).CompareTo(GetShowRank(b));
			if (num != 0)
			{
				return num;
			}
			Nullable quest = SolarSchoolConfig.Instance.GetQuest(a);
			int num2;
			SolarSchoolQuest valueOrDefault;
			if (!quest.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = quest.GetValueOrDefault();
				num2 = valueOrDefault.Sort;
			}
			int value2 = num2;
			quest = SolarSchoolConfig.Instance.GetQuest(b);
			int num3;
			if (!quest.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = quest.GetValueOrDefault();
				num3 = valueOrDefault.Sort;
			}
			int num4 = num3;
			num = num4.CompareTo(value2);
			return (num == 0) ? a.CompareTo(b) : num;
		});
	}

	private int GetShowRank(int questId)
	{
		SolarSchoolSingleQuestData questData = GetQuestData(questId);
		if (questData == null)
		{
			return int.MaxValue;
		}
		if (questData.CanClaimProgressReward())
		{
			return 0;
		}
		if (!questData.ProgressRewarded)
		{
			return 1;
		}
		return 2;
	}

	protected override void OnInit(int activityId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<int>> childMap = BuildChildMap(activityId);
		foreach (SolarSchoolQuest item in SolarSchoolConfig.Instance.GetQuestListByActivityId(activityId))
		{
			SolarSchoolQuest current = item;
			if (!QuestMap.ContainsKey(current.Id))
			{
				QuestMap[current.Id] = new SolarSchoolSingleQuestData(current.Id);
			}
			QuestMap[current.Id].BuildNodes(childMap, NodeIndex);
		}
	}

	private Dictionary<int, List<int>> BuildChildMap(int activityId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (SolarSchoolQuestNode item in SolarSchoolConfig.Instance.GetQuestNodeListByActivityId(activityId))
		{
			SolarSchoolQuestNode current = item;
			if (current.PreNodeId != 0)
			{
				if (!dictionary.TryGetValue(current.PreNodeId, out var value))
				{
					value = new List<int>();
					dictionary[current.PreNodeId] = value;
				}
				value.Add(current.Id);
			}
		}
		return dictionary;
	}

	public SolarSchoolSingleQuestData? GetQuestData(int questId)
	{
		return QuestMap.GetValueOrDefault(questId);
	}

	public IReadOnlyCollection<SolarSchoolSingleQuestData> GetQuestDataList()
	{
		return QuestMap.Values;
	}

	public SolarSchoolQuestNodeData? GetNodeData(int nodeId)
	{
		return NodeIndex.GetValueOrDefault(nodeId);
	}

	public void RefreshAllState()
	{
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		foreach (SolarSchoolSingleQuestData value in QuestMap.Values)
		{
			if (value.WillExpireAt(dayIndex))
			{
				TryClaimProgressReward(value.QuestId);
			}
			value.RefreshState(dayIndex);
		}
	}

	public bool TryClaimProgressReward(int questId)
	{
		SolarSchoolSingleQuestData questData = GetQuestData(questId);
		if (questData == null || !questData.CanClaimProgressReward())
		{
			return false;
		}
		int itemRewardGroupId = questData.ItemRewardGroupId;
		if (itemRewardGroupId <= 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务进度已满但没配总奖励，检查 SolarSchoolQuest.RewardItem", new ReadOnlySpan<(string, object)>(("questId", (object)questId)));
			return false;
		}
		if (!SolarSchoolRewardCenter.Instance.TryGiveReward(itemRewardGroupId))
		{
			return false;
		}
		questData.MarkProgressRewarded();
		EventSystem.Instance.Emit(EEventName.SolarSchoolQuestRewardClaimed, questId);
		return true;
	}

	public IReadOnlyList<int> GetPendingNodes()
	{
		return PendingNodeList;
	}

	public bool IsNodePending(int nodeId)
	{
		return PendingNodeList.Contains(nodeId);
	}

	public void AddPendingNode(int nodeId)
	{
		if (!PendingNodeList.Contains(nodeId))
		{
			PendingNodeList.Add(nodeId);
		}
	}

	public void RemovePendingNode(int nodeId)
	{
		PendingNodeList.Remove(nodeId);
	}

	public bool IsLocationTriggeredToday(int locationId)
	{
		return TriggeredTodayLocationSet.Contains(locationId);
	}

	public void MarkLocationTriggeredToday(int locationId)
	{
		TriggeredTodayLocationSet.Add(locationId);
	}

	public void ClearDaily()
	{
		TriggeredTodayLocationSet.Clear();
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolQuestDataPb val = SolarSchoolQuestDataPb.Create();
		foreach (int item in ActiveQuestSet)
		{
			SolarSchoolOneQuestPb val2 = SolarSchoolOneQuestPb.Create();
			val2.QuestId = item;
			SolarSchoolSingleQuestData questData = GetQuestData(item);
			if (questData != null)
			{
				foreach (SolarSchoolQuestRewardData reward in questData.GetRewardList())
				{
					SolarSchoolOneQuestRewardPb val3 = SolarSchoolOneQuestRewardPb.Create();
					val3.QuestRewardId = reward.QuestRewardId;
					val3.Progress = reward.GetSaveProgress();
					val3.Rewarded = reward.Rewarded;
					val2.QuestReward.Add(val3);
				}
			}
			val.QuestList.Add(val2);
		}
		foreach (SolarSchoolSingleQuestData value3 in QuestMap.Values)
		{
			if (value3.ProgressRewarded)
			{
				Nullable quest = SolarSchoolConfig.Instance.GetQuest(value3.QuestId);
				if (quest.HasValue)
				{
					long rewardedSolarSchoolQuestBit = val.RewardedSolarSchoolQuestBit;
					SolarSchoolQuest value = quest.Value;
					val.RewardedSolarSchoolQuestBit = SolarSchoolUtils.SetSaveBit(rewardedSolarSchoolQuestBit, value.BitFlag);
				}
			}
			foreach (SolarSchoolQuestNodeData node in value3.GetNodeList())
			{
				if (node.Completed)
				{
					Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(node.NodeId);
					if (questNode.HasValue)
					{
						RepeatedField<long> completedNodeBit = val.CompletedNodeBit;
						SolarSchoolQuestNode value2 = questNode.Value;
						SolarSchoolUtils.SetSaveBit(completedNodeBit, value2.BitFlag);
					}
				}
			}
		}
		val.PendingNodeId.AddRange((IEnumerable<int>)PendingNodeList);
		gameData.Quest = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		LastPresentedInfoQuestIds = null;
		ActiveQuestSet.Clear();
		PendingNodeList.Clear();
		TriggeredTodayLocationSet.Clear();
		foreach (SolarSchoolQuestNodeData value3 in NodeIndex.Values)
		{
			value3.ResetProgress();
		}
		foreach (SolarSchoolSingleQuestData value4 in QuestMap.Values)
		{
			value4.SetUnlocked(unlocked: false);
			value4.ResetAllRewardProgress();
		}
		if (gameData.Quest == null)
		{
			return;
		}
		foreach (SolarSchoolOneQuestPb quest2 in gameData.Quest.QuestList)
		{
			SolarSchoolSingleQuestData questData = GetQuestData(quest2.QuestId);
			if (questData == null)
			{
				Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 任务存档找不到对应任务，跳过奖励还原", new ReadOnlySpan<(string, object)>(("questId", (object)quest2.QuestId)));
				continue;
			}
			SetQuestActive(quest2.QuestId, notify: false);
			foreach (SolarSchoolOneQuestRewardPb item in quest2.QuestReward)
			{
				questData.RestoreReward(item.QuestRewardId, item.Rewarded, item.Progress);
			}
		}
		foreach (SolarSchoolSingleQuestData value5 in QuestMap.Values)
		{
			Nullable quest = SolarSchoolConfig.Instance.GetQuest(value5.QuestId);
			if (quest.HasValue)
			{
				long rewardedSolarSchoolQuestBit = gameData.Quest.RewardedSolarSchoolQuestBit;
				SolarSchoolQuest value = quest.Value;
				value5.ProgressRewarded = SolarSchoolUtils.GetSaveBit(rewardedSolarSchoolQuestBit, value.BitFlag);
			}
		}
		foreach (SolarSchoolQuestNodeData value6 in NodeIndex.Values)
		{
			Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(value6.NodeId);
			if (questNode.HasValue)
			{
				RepeatedField<long> completedNodeBit = gameData.Quest.CompletedNodeBit;
				SolarSchoolQuestNode value2 = questNode.Value;
				value6.RestoreCompleted(SolarSchoolUtils.GetSaveBit(completedNodeBit, value2.BitFlag));
			}
		}
		PendingNodeList.AddRange((IEnumerable<int>)gameData.Quest.PendingNodeId);
	}
}
