using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSingleQuestData
{
	private readonly Dictionary<int, SolarSchoolQuestRewardData> RewardMap = new Dictionary<int, SolarSchoolQuestRewardData>();

	private readonly Dictionary<int, SolarSchoolQuestNodeData> NodeMap = new Dictionary<int, SolarSchoolQuestNodeData>();

	private bool StateRefreshed;

	public ESolarSchoolQuestLogicType LogicType { get; }

	public ESolarSchoolQuestShowType QuestType { get; }

	public int QuestId { get; }

	public int UnlockConditionGroupId { get; }

	public int ShowConditionGroupId { get; }

	public bool IsShowing
	{
		get
		{
			if (ShowConditionGroupId > 0)
			{
				return ActivityConditionCenter.Instance.CheckGroup(ShowConditionGroupId);
			}
			return true;
		}
	}

	public bool IsUnlocked { get; private set; }

	public bool QuestFirstShow => HasLocalRecord(ESolarSchoolLocalRecordType.QuestFirstShow);

	public bool QuestFirstUnlock => HasLocalRecord(ESolarSchoolLocalRecordType.QuestFirstUnlock);

	public bool QuestUnlockRedDot => HasLocalRecord(ESolarSchoolLocalRecordType.QuestUnlockRedDot);

	public bool ShouldShowQuestUnlockRedDot
	{
		get
		{
			if (IsTree && InShowTime && IsUnlocked && IsShowing)
			{
				return !QuestUnlockRedDot;
			}
			return false;
		}
	}

	public bool InShowTime { get; private set; }

	public bool IsExpired { get; private set; }

	public bool ProgressRewarded { get; set; }

	public bool PendingSuccess { get; private set; }

	public bool IsTree => LogicType == ESolarSchoolQuestLogicType.Tree;

	public bool IsAvailableShow
	{
		get
		{
			if (IsUnlocked && InShowTime)
			{
				return IsShowing;
			}
			return false;
		}
	}

	public int ItemRewardGroupId
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
			if (!quest.HasValue)
			{
				return 0;
			}
			SolarSchoolQuest valueOrDefault = quest.GetValueOrDefault();
			return valueOrDefault.RewardItem;
		}
	}

	public SolarSchoolSingleQuestData(int questId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		QuestId = questId;
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		if (quest.HasValue)
		{
			SolarSchoolQuest value = quest.Value;
			LogicType = (ESolarSchoolQuestLogicType)value.LogicNodeType;
			value = quest.Value;
			QuestType = (ESolarSchoolQuestShowType)value.ShowType;
			value = quest.Value;
			UnlockConditionGroupId = value.PreConditionGroupId;
			value = quest.Value;
			ShowConditionGroupId = value.ShowConditionGroupId;
			BuildRewards(quest.Value);
		}
	}

	public bool ConsumePendingSuccess()
	{
		bool pendingSuccess = PendingSuccess;
		PendingSuccess = false;
		return pendingSuccess;
	}

	public void SetUnlocked(bool unlocked)
	{
		IsUnlocked = unlocked;
	}

	public bool MarkQuestFirstShow()
	{
		return MarkLocalRecord(ESolarSchoolLocalRecordType.QuestFirstShow);
	}

	public bool MarkQuestFirstUnlock()
	{
		return MarkLocalRecord(ESolarSchoolLocalRecordType.QuestFirstUnlock);
	}

	public bool MarkQuestUnlockRedDot()
	{
		if (QuestUnlockRedDot)
		{
			return true;
		}
		if (!MarkLocalRecord(ESolarSchoolLocalRecordType.QuestUnlockRedDot))
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.SolarSchoolQuestUnlockRedDotChanged, QuestId);
		return true;
	}

	private bool HasLocalRecord(ESolarSchoolLocalRecordType recordType)
	{
		return SolarSchoolGamePlayModel.Instance.HasLocalRecord(recordType, QuestId);
	}

	private bool MarkLocalRecord(ESolarSchoolLocalRecordType recordType)
	{
		return SolarSchoolGamePlayModel.Instance.MarkLocalRecord(recordType, QuestId);
	}

	public SolarSchoolQuestRewardData? GetReward(int questRewardId)
	{
		return RewardMap.GetValueOrDefault(questRewardId);
	}

	public IReadOnlyCollection<SolarSchoolQuestRewardData> GetRewardList()
	{
		return RewardMap.Values;
	}

	public bool IsRewardFinished(int questRewardId)
	{
		return GetReward(questRewardId)?.Rewarded ?? false;
	}

	private bool TryMarkRewardFinished(int questRewardId)
	{
		SolarSchoolQuestRewardData reward = GetReward(questRewardId);
		if (reward == null || reward.Rewarded)
		{
			return false;
		}
		reward.MarkRewarded();
		return true;
	}

	public int GetRewardProgress()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (ProgressRewarded)
		{
			return GetTargetProgress();
		}
		int num = 0;
		foreach (SolarSchoolQuestRewardData value in RewardMap.Values)
		{
			if (value.Rewarded)
			{
				int num2 = num;
				Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(value.QuestRewardId);
				int num3;
				if (!questReward.HasValue)
				{
					num3 = 0;
				}
				else
				{
					SolarSchoolQuestReward valueOrDefault = questReward.GetValueOrDefault();
					num3 = valueOrDefault.RewardProgress;
				}
				num = num2 + num3;
			}
		}
		return Math.Min(num, GetTargetProgress());
	}

	public int GetTargetProgress()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		if (!quest.HasValue)
		{
			return 0;
		}
		SolarSchoolQuest valueOrDefault = quest.GetValueOrDefault();
		return valueOrDefault.TargetProgress;
	}

	public bool IsItemRewardUnlocked()
	{
		return GetRewardProgress() >= GetTargetProgress();
	}

	public bool CanClaimProgressReward()
	{
		if (QuestType == ESolarSchoolQuestShowType.Important || !IsTree)
		{
			return false;
		}
		if (InShowTime && IsUnlocked && !ProgressRewarded)
		{
			return IsItemRewardUnlocked();
		}
		return false;
	}

	public void MarkProgressRewarded()
	{
		if (!ProgressRewarded)
		{
			ProgressRewarded = true;
			PendingSuccess = true;
		}
	}

	public void RestoreReward(int questRewardId, bool rewarded, int progress)
	{
		if (!RewardMap.TryGetValue(questRewardId, out SolarSchoolQuestRewardData value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("questId", QuestId);
			buffer[1] = ("questRewardId", questRewardId);
			instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 奖励进度存档找不到对应奖励行，跳过", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			value.Restore(rewarded, progress);
		}
	}

	public int RebuildRewardListeners()
	{
		int num = 0;
		foreach (SolarSchoolQuestRewardData value in RewardMap.Values)
		{
			if (!value.Rewarded && !value.IsListening() && TryStartRewardListening(value))
			{
				num++;
			}
		}
		return num;
	}

	public void StopRewardListeners()
	{
		foreach (SolarSchoolQuestRewardData value in RewardMap.Values)
		{
			value.StopListening();
		}
	}

	public void ResetAllRewardProgress()
	{
		foreach (SolarSchoolQuestRewardData value in RewardMap.Values)
		{
			value.ResetProgress();
		}
		ProgressRewarded = false;
		PendingSuccess = false;
	}

	private bool TryStartRewardListening(SolarSchoolQuestRewardData reward)
	{
		return reward.TryStartListening(() =>
		{
			OnRewardReached(reward);
		});
	}

	private void OnRewardReached(SolarSchoolQuestRewardData reward)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		reward.StopListening();
		bool flag = IsItemRewardUnlocked();
		if (TryMarkRewardFinished(reward.QuestRewardId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("questId", QuestId);
			buffer[1] = ("questRewardId", reward.QuestRewardId);
			buffer[2] = ("conditionId", reward.ConditionId);
			buffer[3] = ("进度", GetRewardProgress());
			buffer[4] = ("目标", GetTargetProgress());
			instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 任务奖励条件达成", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.SolarSchoolQuestProgressChanged, QuestId);
			SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
			int questRewardId = reward.QuestRewardId;
			Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(reward.QuestRewardId);
			int delta;
			if (!questReward.HasValue)
			{
				delta = 0;
			}
			else
			{
				SolarSchoolQuestReward valueOrDefault = questReward.GetValueOrDefault();
				delta = valueOrDefault.RewardProgress;
			}
			instance2.EnqueueRewardTip(ESolarSchoolRewardTipType.QuestRewardDone, questRewardId, delta);
			if (!flag && CanClaimProgressReward())
			{
				SolarSchoolController.Instance.EnqueueCompleteQuest(QuestId);
				SolarSchoolGamePlayModel.Instance.EnqueueQuestDoneTip(QuestId);
				SolarSchoolGamePlayModel.Instance.LogReporter.ReportQuest(QuestId, ESolarSchoolQuestLogResultType.Complete);
			}
		}
	}

	public IReadOnlyCollection<SolarSchoolQuestNodeData> GetNodeList()
	{
		return NodeMap.Values;
	}

	public SolarSchoolQuestNodeData? GetNode(int nodeId)
	{
		return NodeMap.GetValueOrDefault(nodeId);
	}

	public void BuildNodes(IReadOnlyDictionary<int, List<int>> childMap, Dictionary<int, SolarSchoolQuestNodeData> nodeIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		if (!quest.HasValue)
		{
			return;
		}
		Queue<int> val = new Queue<int>(4);
		SolarSchoolQuest value = quest.Value;
		int[] questNodeListArray = value.GetQuestNodeListArray();
		foreach (int num in questNodeListArray)
		{
			val.Push(num);
		}
		while (val.Size > 0)
		{
			int num2 = val.Pop();
			if (NodeMap.ContainsKey(num2))
			{
				continue;
			}
			if (nodeIndex.TryGetValue(num2, out SolarSchoolQuestNodeData value2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("nodeId", num2);
				buffer[1] = ("questId", QuestId);
				buffer[2] = ("已归属questId", value2.QuestId);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 归属重复：同一节点被多个 Quest 引用，只归先建的那个", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (!SolarSchoolConfig.Instance.GetQuestNode(num2).HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("nodeId", num2);
				buffer2[1] = ("questId", QuestId);
				instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 配表缺失，跳过", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			SolarSchoolQuestNodeData value3 = new SolarSchoolQuestNodeData(num2, QuestId);
			NodeMap[num2] = value3;
			nodeIndex[num2] = value3;
			if (!childMap.TryGetValue(num2, out List<int> value4))
			{
				continue;
			}
			foreach (int item in value4)
			{
				val.Push(item);
			}
		}
	}

	public int RebuildNodeListeners()
	{
		int num = 0;
		foreach (SolarSchoolQuestNodeData value in NodeMap.Values)
		{
			if (value.Completed || value.IsPending)
			{
				continue;
			}
			int preNodeId = value.PreNodeId;
			if (preNodeId != 0)
			{
				SolarSchoolQuestNodeData? node = GetNode(preNodeId);
				if (node == null || !node.Completed)
				{
					continue;
				}
			}
			if (TryStartNodeListening(value))
			{
				num++;
			}
		}
		return num;
	}

	public void StopNodeListeners()
	{
		foreach (SolarSchoolQuestNodeData value in NodeMap.Values)
		{
			value.StopListening();
		}
	}

	public void ResetAllNodeProgress()
	{
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		foreach (SolarSchoolQuestNodeData value in NodeMap.Values)
		{
			value.ResetProgress();
			questData.RemovePendingNode(value.NodeId);
		}
	}

	public void ClearPendingNodes()
	{
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		foreach (SolarSchoolQuestNodeData value in NodeMap.Values)
		{
			if (!value.IsActionRunning)
			{
				questData.RemovePendingNode(value.NodeId);
			}
		}
	}

	public void StartNextNodeListeners(int preNodeId)
	{
		foreach (SolarSchoolQuestNodeData value in NodeMap.Values)
		{
			if (value.PreNodeId == preNodeId)
			{
				TryStartNodeListening(value);
			}
		}
	}

	private bool TryStartNodeListening(SolarSchoolQuestNodeData node)
	{
		return node.TryStartListening(() =>
		{
			OnNodeHit(node);
		});
	}

	private void OnNodeHit(SolarSchoolQuestNodeData node)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		node.StopListening();
		SolarSchoolGamePlayModel.Instance.QuestData.AddPendingNode(node.NodeId);
		Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(node.NodeId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("nodeId", node.NodeId);
		buffer[1] = ("questId", QuestId);
		ref(string, object) reference = ref buffer[2];
		int num;
		SolarSchoolQuestNode valueOrDefault;
		if (!questNode.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = questNode.GetValueOrDefault();
			num = valueOrDefault.ActionId;
		}
		reference = ("actionId", num);
		buffer[3] = ("timing", node.TriggerTiming);
		ref(string, object) reference2 = ref buffer[4];
		int num2;
		if (!questNode.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = questNode.GetValueOrDefault();
			num2 = valueOrDefault.TriggerParam;
		}
		reference2 = ("triggerParam", num2);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 命中 → 进 pending", (ReadOnlySpan<(string, object)>)buffer);
		SolarSchoolQuestCenter.Instance.TryDeliverPending();
	}

	private void BuildRewards(SolarSchoolQuest quest)
	{
		int[] questRewardListArray = quest.GetQuestRewardListArray();
		foreach (int num in questRewardListArray)
		{
			if (!RewardMap.ContainsKey(num))
			{
				RewardMap[num] = new SolarSchoolQuestRewardData(num);
			}
		}
	}

	public void RefreshState(int dayIndex)
	{
		bool shouldShowQuestUnlockRedDot = ShouldShowQuestUnlockRedDot;
		RefreshTimeState(dayIndex);
		if (!StateRefreshed || shouldShowQuestUnlockRedDot != ShouldShowQuestUnlockRedDot)
		{
			StateRefreshed = true;
			EventSystem.Instance.Emit(EEventName.SolarSchoolQuestUnlockRedDotChanged, QuestId);
		}
	}

	private void RefreshTimeState(int dayIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		if (!quest.HasValue)
		{
			InShowTime = false;
			IsExpired = false;
			return;
		}
		SolarSchoolQuest value = quest.Value;
		int inShowTime;
		if (value.StartDayIndex > 0)
		{
			value = quest.Value;
			if (dayIndex < value.StartDayIndex)
			{
				inShowTime = 0;
				goto IL_007b;
			}
		}
		value = quest.Value;
		if (value.EndDayIndex > 0)
		{
			value = quest.Value;
			inShowTime = ((dayIndex <= value.EndDayIndex) ? 1 : 0);
		}
		else
		{
			inShowTime = 1;
		}
		goto IL_007b;
		IL_007b:
		InShowTime = (byte)inShowTime != 0;
		IsExpired = WillExpireAt(dayIndex);
	}

	public bool WillExpireAt(int dayIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		if (quest.HasValue)
		{
			SolarSchoolQuest value = quest.Value;
			if (value.EndDayIndex > 0)
			{
				value = quest.Value;
				return dayIndex > value.EndDayIndex;
			}
		}
		return false;
	}
}
