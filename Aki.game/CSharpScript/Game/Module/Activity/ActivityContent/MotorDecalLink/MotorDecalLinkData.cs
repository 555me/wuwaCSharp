using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkData : ActivityBaseData
{
	private readonly Dictionary<int, ActivityTaskData> ActivityQuestData = new Dictionary<int, ActivityTaskData>();

	public readonly MotorDecalLinkMainViewModel MainViewModel = new MotorDecalLinkMainViewModel();

	private bool HasFirstRead;

	public MotorDecalLinkData(int activityId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorDecalIp item in MotorDecalLinkConfig.Instance.GetIpConfigListByActivityId(activityId))
		{
			MotorDecalIp current = item;
			foreach (MotorDecalQuest item2 in MotorDecalLinkConfig.Instance.GetTaskConfigListByIpId(current.Id))
			{
				MotorDecalQuest current2 = item2;
				if (!ActivityQuestData.ContainsKey(current2.TaskId))
				{
					ActivityTaskData value = new ActivityTaskData
					{
						Id = current2.TaskId
					};
					ActivityQuestData[current2.TaskId] = value;
				}
			}
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		MainViewModel.InitFromActivityDataIfNot(this);
		MotorDecalActivityData val = ((data != null) ? data.MotorDecalActivityData : null);
		if (val == null)
		{
			MotorDecalLinkUtil.Debug("活动协议未推送活动信息", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MotorDecalLinkUtil.Debug("活动协议推送活动信息", ("id", (object)Id));
		HasFirstRead = ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 1;
		RepeatedField<ConditionTask> conditionTasks = val.ConditionTasks;
		for (int i = 0; i < conditionTasks.Count; i++)
		{
			ConditionTask val2 = conditionTasks[i];
			if (ActivityQuestData.TryGetValue(val2.Id, out ActivityTaskData value))
			{
				value.Refresh(val2);
				value.Status = TaskServerStatus2ClientStatus(val2.Status);
			}
		}
		MainViewModel.RefreshIpTaskStates(ActivityQuestData);
		MainViewModel.HasFirstRead = HasFirstRead;
		MainViewModel.HasRewardCanReceive = HasAnyRewardCanReceive();
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("HasFirstRead", HasFirstRead);
		MotorDecalLinkUtil.Debug("活动已读状态", buffer);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnRewardReceiveByTaskIds(IReadOnlyList<int> taskIds)
	{
		MotorDecalLinkUtil.Debug("领奖成功", ("taskIds", (object)taskIds));
		foreach (int taskId in taskIds)
		{
			if (ActivityQuestData.TryGetValue(taskId, out ActivityTaskData value))
			{
				value.Status = EActivityTaskState.FinishedAndClaimed;
			}
		}
		MainViewModel.RefreshIpTaskStates(ActivityQuestData);
		MainViewModel.HasRewardCanReceive = HasAnyRewardCanReceive();
	}

	public bool ContainsTaskId(int taskId)
	{
		return ActivityQuestData.ContainsKey(taskId);
	}

	public void OnTaskUpdateNotify(MotorDecalUpdateNotify notify)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		ConditionTask task = notify.Task;
		if (task != null)
		{
			int id = task.Id;
			if (ActivityQuestData.TryGetValue(id, out ActivityTaskData value))
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("taskId", id);
				buffer[1] = ("taskData", value);
				MotorDecalLinkUtil.Debug("OnTaskUpdateNotify", buffer);
				value.Id = task.Id;
				value.Current = task.Current;
				value.Target = task.Target;
				value.Status = TaskServerStatus2ClientStatus(task.Status);
				MainViewModel.RefreshIpTaskStates(ActivityQuestData);
				MainViewModel.HasRewardCanReceive = HasAnyRewardCanReceive();
			}
		}
	}

	private EActivityTaskState TaskServerStatus2ClientStatus(ConditionTaskState serverStatus)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)serverStatus switch
		{
			0 => EActivityTaskState.Active, 
			1 => EActivityTaskState.FinishedAndUnclaimed, 
			2 => EActivityTaskState.FinishedAndClaimed, 
			_ => EActivityTaskState.Active, 
		};
	}

	public bool HasAnyRewardCanReceive()
	{
		foreach (KeyValuePair<int, ActivityTaskData> activityQuestDatum in ActivityQuestData)
		{
			if (activityQuestDatum.Value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetExDataFinishShowState())
		{
			return false;
		}
		if (!HasAnyRewardCanReceive())
		{
			return !HasFirstRead;
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (KeyValuePair<int, ActivityTaskData> activityQuestDatum in ActivityQuestData)
		{
			if (activityQuestDatum.Value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public void SetHasFirstRead()
	{
		MotorDecalLinkUtil.Debug("设置活动已读", ("Id", (object)Id));
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
		HasFirstRead = true;
		MainViewModel.HasFirstRead = true;
	}
}
