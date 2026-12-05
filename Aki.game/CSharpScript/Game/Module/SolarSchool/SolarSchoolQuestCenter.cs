using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestCenter : Singleton
{
	private const int MaxActivationRounds = 32;

	private readonly List<long> ActivationConditionHandles = new List<long>();

	private bool CheckingActivation;

	private bool DeliveringPending;

	private bool ListeningTimeChanges;

	private int ActivityId;

	private static SolarSchoolQuestCenter? _instance;

	private static SolarSchoolQuestData QuestData => SolarSchoolGamePlayModel.Instance.QuestData;

	public static SolarSchoolQuestCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SolarSchoolQuestCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void InitQuest(int activityId)
	{
		UnwatchActivationConditions();
		ActivityId = activityId;
		QuestData.RefreshAllState();
		CheckQuestActivation(SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
		WatchActivationConditions();
		QuestData.ResetInfoPresentation();
	}

	public void EndQuest()
	{
		foreach (SolarSchoolSingleQuestData questData in QuestData.GetQuestDataList())
		{
			questData.StopNodeListeners();
			questData.StopRewardListeners();
		}
		UnwatchActivationConditions();
		ActivityId = 0;
	}

	public void RestoreFromSave(int activityId)
	{
		UnwatchActivationConditions();
		ActivityId = activityId;
		QuestData.RefreshAllState();
		CheckQuestActivation(SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
		int num = 0;
		int num2 = 0;
		foreach (SolarSchoolSingleQuestData questData in QuestData.GetQuestDataList())
		{
			if (QuestData.IsQuestActive(questData.QuestId))
			{
				num += questData.RebuildNodeListeners();
				num2 += questData.RebuildRewardListeners();
			}
		}
		WatchActivationConditions();
		QuestData.ResetInfoPresentation();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("activityId", activityId);
		buffer[1] = ("补注册节点数", num);
		buffer[2] = ("补注册奖励数", num2);
		buffer[3] = ("存档读入pending数", QuestData.GetPendingNodes().Count);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 读档重建 Quest 运行态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnDayStart(int dayIndex)
	{
		QuestData.RefreshAllState();
		CheckQuestActivation(dayIndex);
		WatchActivationConditions();
	}

	private void WatchActivationConditions()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		UnwatchActivationConditions();
		ListeningTimeChanges = EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
		HashSet<int> hashSet = new HashSet<int>();
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		foreach (SolarSchoolQuest item in SolarSchoolConfig.Instance.GetQuestListByActivityId(ActivityId))
		{
			SolarSchoolQuest current = item;
			if (!QuestData.IsQuestActive(current.Id) && !IsClosedByDate(current, dayIndex) && current.PreConditionGroupId != 0)
			{
				hashSet.Add(current.PreConditionGroupId);
			}
		}
		foreach (int item2 in hashSet)
		{
			long num = ActivityConditionCenter.Instance.RegisterGroup(item2, OnActivationConditionReached);
			if (num == 0L)
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] Quest 激活条件监听注册失败", new ReadOnlySpan<(string, object)>(("conditionId", (object)item2)));
			}
			else
			{
				ActivationConditionHandles.Add(num);
			}
		}
	}

	private void UnwatchActivationConditions()
	{
		if (ListeningTimeChanges)
		{
			EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
			ListeningTimeChanges = false;
		}
		long[] array = ActivationConditionHandles.ToArray();
		ActivationConditionHandles.Clear();
		long[] array2 = array;
		foreach (long uniqueId in array2)
		{
			ActivityConditionCenter.Instance.Unregister(uniqueId);
		}
	}

	private void OnTimeChanged()
	{
		if (ActivityId != 0)
		{
			TryDeliverPending();
		}
	}

	private void OnActivationConditionReached()
	{
		if (ActivityId != 0)
		{
			CheckQuestActivation(SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
		}
	}

	private void CheckQuestActivation(int dayIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (CheckingActivation)
		{
			return;
		}
		CheckingActivation = true;
		try
		{
			for (int i = 0; i < 32; i++)
			{
				bool flag = false;
				foreach (SolarSchoolQuest item in SolarSchoolConfig.Instance.GetQuestListByActivityId(ActivityId))
				{
					SolarSchoolQuest current = item;
					bool flag2 = ShouldActivate(current, dayIndex);
					bool flag3 = QuestData.IsQuestActive(current.Id);
					if (flag2 && !flag3)
					{
						Activate(current);
						flag = true;
					}
					else if (!flag2 & flag3)
					{
						Deactivate(current);
						flag = true;
					}
				}
				if (!flag)
				{
					return;
				}
			}
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] Quest 激活检查超过最大轮数仍未收敛，检查任务激活条件是否互相依赖", new ReadOnlySpan<(string, object)>(("dayIndex", (object)dayIndex)));
		}
		finally
		{
			CheckingActivation = false;
		}
	}

	private bool ShouldActivate(SolarSchoolQuest quest, int dayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (IsClosedByDate(quest, dayIndex))
		{
			return false;
		}
		if (!QuestData.IsQuestActive(quest.Id))
		{
			return IsPreConditionMet(quest);
		}
		return true;
	}

	private bool IsClosedByDate(SolarSchoolQuest quest, int dayIndex)
	{
		if (quest.StartDayIndex > 0 && dayIndex < quest.StartDayIndex)
		{
			return true;
		}
		if (quest.EndDayIndex > 0)
		{
			return dayIndex > quest.EndDayIndex;
		}
		return false;
	}

	private bool IsPreConditionMet(SolarSchoolQuest quest)
	{
		if (quest.PreConditionGroupId != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(quest.PreConditionGroupId);
		}
		return true;
	}

	private void Activate(SolarSchoolQuest quest)
	{
		QuestData.SetQuestActive(quest.Id);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("questId", quest.Id);
		buffer[1] = ("name", quest.Name);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] Quest 激活", (ReadOnlySpan<(string, object)>)buffer);
		if (quest.LogicNodeType == 1)
		{
			SolarSchoolGamePlayModel.Instance.LogReporter.ReportQuest(quest.Id, ESolarSchoolQuestLogResultType.Unlock);
		}
		SolarSchoolSingleQuestData questData = QuestData.GetQuestData(quest.Id);
		if (questData != null)
		{
			questData.RebuildNodeListeners();
			questData.RebuildRewardListeners();
		}
	}

	private void Deactivate(SolarSchoolQuest quest)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		QuestData.SetQuestInactive(quest.Id);
		bool flag = !IsPreConditionMet(quest);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("questId", quest.Id);
		buffer[1] = ("resetProgress", flag);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] Quest 关闭", (ReadOnlySpan<(string, object)>)buffer);
		SolarSchoolSingleQuestData questData = QuestData.GetQuestData(quest.Id);
		if (questData != null)
		{
			questData.StopNodeListeners();
			questData.StopRewardListeners();
			questData.ClearPendingNodes();
			if (flag)
			{
				questData.ResetAllNodeProgress();
				questData.ResetAllRewardProgress();
			}
		}
	}

	public void TryDeliverPending()
	{
		if (DeliveringPending)
		{
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (!instance.HasRunningTask || instance.IsInEndingStage || instance.GetCurrentStateType() == ESolarSchoolStageStateType.DayEnd)
		{
			return;
		}
		IReadOnlyList<int> pendingNodes = QuestData.GetPendingNodes();
		if (pendingNodes.Count == 0)
		{
			return;
		}
		DeliveringPending = true;
		try
		{
			DeliverPendingInternal(new List<int>(pendingNodes));
		}
		finally
		{
			DeliveringPending = false;
		}
	}

	private void DeliverPendingInternal(IReadOnlyList<int> pending)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolQuestNode> list = new List<SolarSchoolQuestNode>();
		foreach (int item in pending)
		{
			if (!IsNodeDeliverable(item))
			{
				continue;
			}
			Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(item);
			if (questNode.HasValue)
			{
				SolarSchoolQuestNode value = questNode.Value;
				if (value.TriggerTiming == 0 && CheckAvailable(questNode.Value))
				{
					list.Add(questNode.Value);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((SolarSchoolQuestNode a, SolarSchoolQuestNode b) => b.Priority.CompareTo(a.Priority));
		foreach (SolarSchoolQuestNode item2 in list)
		{
			DeliverNode(item2);
		}
	}

	private bool IsNodeDeliverable(int nodeId)
	{
		SolarSchoolQuestNodeData nodeData = QuestData.GetNodeData(nodeId);
		if (nodeData != null && !nodeData.IsActionRunning)
		{
			return QuestData.IsQuestActive(nodeData.QuestId);
		}
		return false;
	}

	private bool DeliverNode(SolarSchoolQuestNode node)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(node.ActionId);
		if (solarSchoolActionBase == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("nodeId", node.Id);
			buffer[1] = ("actionId", node.ActionId);
			instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 投递失败：ActionId 造不出 action，保持 pending", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		BindNodeFinishCallback(node.Id, solarSchoolActionBase);
		if (!instance.TryInjectActionToCurrentTask(solarSchoolActionBase))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("nodeId", node.Id);
			buffer2[1] = ("actionId", node.ActionId);
			instance3.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 投递未成：当前无可注入 Task，保持 pending 待重投", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		QuestData.GetNodeData(node.Id)?.SetActionRunning(running: true);
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("nodeId", node.Id);
		buffer3[1] = ("actionId", node.ActionId);
		instance4.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 已投递", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	private void BindNodeFinishCallback(int nodeId, SolarSchoolActionBase action)
	{
		action.SetFinishCallback(() =>
		{
			OnNodeActionFinished(nodeId);
		}, () =>
		{
			OnNodeActionAborted(nodeId);
		});
	}

	public void OnNodeActionFinished(int nodeId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityId == 0)
		{
			return;
		}
		Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(nodeId);
		if (questNode.HasValue)
		{
			SolarSchoolQuestNode value = questNode.Value;
			QuestData.RemovePendingNode(nodeId);
			SolarSchoolQuestNodeData nodeData = QuestData.GetNodeData(nodeId);
			nodeData?.SetActionRunning(running: false);
			nodeData?.MarkCompleted();
			if (value.TriggerTiming == 1)
			{
				QuestData.MarkLocationTriggeredToday(value.TriggerParam);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("nodeId", nodeId);
			buffer[1] = ("timing", (ESolarSchoolTriggerTiming)value.TriggerTiming);
			buffer[2] = ("triggerParam", value.TriggerParam);
			instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 内容执行完毕 → 标完成", (ReadOnlySpan<(string, object)>)buffer);
			SolarSchoolGamePlayModel.Instance.LogReporter.ReportQuestNode(nodeId);
			if (nodeData != null)
			{
				QuestData.GetQuestData(nodeData.QuestId)?.StartNextNodeListeners(nodeId);
			}
		}
	}

	public void OnNodeActionAborted(int nodeId)
	{
		if (ActivityId != 0)
		{
			SolarSchoolQuestNodeData nodeData = QuestData.GetNodeData(nodeId);
			if (nodeData != null && nodeData.IsActionRunning)
			{
				nodeData.SetActionRunning(running: false);
				Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode 内容未跑完被丢弃 → 退回待投递", new ReadOnlySpan<(string, object)>(("nodeId", (object)nodeId)));
			}
		}
	}

	public bool HasPendingNode(ESolarSchoolTriggerTiming timing, int triggerParam)
	{
		SolarSchoolQuestNode node;
		return TryPickNode(timing, triggerParam, out node);
	}

	public bool TryTakePendingNode(ESolarSchoolTriggerTiming timing, int triggerParam, out int nodeId, out SolarSchoolActionBase? action)
	{
		nodeId = 0;
		action = null;
		if (!TryPickNode(timing, triggerParam, out var node))
		{
			return false;
		}
		action = SolarSchoolGamePlayModel.Instance.CreateAction(node.ActionId);
		if (action == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("nodeId", node.Id);
			buffer[1] = ("actionId", node.ActionId);
			buffer[2] = ("timing", timing);
			buffer[3] = ("triggerParam", triggerParam);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] QuestNode ActionId 造不出 action", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		BindNodeFinishCallback(node.Id, action);
		nodeId = node.Id;
		QuestData.GetNodeData(node.Id)?.SetActionRunning(running: true);
		return true;
	}

	private bool TryPickNode(ESolarSchoolTriggerTiming timing, int triggerParam, out SolarSchoolQuestNode node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		node = default;
		if (triggerParam == 0)
		{
			return false;
		}
		if (timing == ESolarSchoolTriggerTiming.AtLocationAffinity && QuestData.IsLocationTriggeredToday(triggerParam))
		{
			return false;
		}
		foreach (int pendingNode in QuestData.GetPendingNodes())
		{
			if (!IsNodeDeliverable(pendingNode))
			{
				continue;
			}
			Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(pendingNode);
			if (!questNode.HasValue)
			{
				continue;
			}
			SolarSchoolQuestNode value = questNode.Value;
			if (value.TriggerTiming == (int)timing)
			{
				value = questNode.Value;
				if (value.TriggerParam == triggerParam && CheckAvailable(questNode.Value))
				{
					node = questNode.Value;
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckAvailable(SolarSchoolQuestNode node)
	{
		int availableConditionGroupId = node.AvailableConditionGroupId;
		if (availableConditionGroupId != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(availableConditionGroupId);
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SolarSchoolQuestCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SolarSchoolQuestCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
