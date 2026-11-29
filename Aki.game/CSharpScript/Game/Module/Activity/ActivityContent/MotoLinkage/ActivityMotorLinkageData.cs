using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class ActivityMotorLinkageData : ActivityBaseData
{
	private readonly Dictionary<int, ActivityTaskData> ActivityQuestData = new Dictionary<int, ActivityTaskData>();

	private bool CanSubViewPlayShowViewInternal;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		MotorCycleIpActivityData motorCycleIpActivityData = data.MotorCycleIpActivityData;
		if (motorCycleIpActivityData != null)
		{
			for (int i = 0; i < motorCycleIpActivityData.ConditionTasks.Count; i++)
			{
				ConditionTask val = motorCycleIpActivityData.ConditionTasks[i];
				ActivityTaskData activityTaskData = new ActivityTaskData();
				activityTaskData.Id = val.Id;
				activityTaskData.Current = val.Current;
				activityTaskData.Target = val.Target;
				activityTaskData.Status = TaskServerStatus2ClientStatus(val.Status);
				ActivityQuestData[val.Id] = activityTaskData;
			}
		}
	}

	public bool CanSubViewPlayShowView()
	{
		if (CanSubViewPlayShowViewInternal)
		{
			CanSubViewPlayShowViewInternal = false;
			return true;
		}
		return false;
	}

	public void SetCanSubViewPlayShowView(bool value)
	{
		CanSubViewPlayShowViewInternal = value;
	}

	public List<int> GetSortedQuestList(int ipId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorLinkageQuest>? questConfigListByIpId = ActivityMotorLinkageConfig.Instance.GetQuestConfigListByIpId(ipId);
		List<List<MotorLinkageQuest>> list = new List<List<MotorLinkageQuest>>
		{
			new List<MotorLinkageQuest>(),
			new List<MotorLinkageQuest>(),
			new List<MotorLinkageQuest>()
		};
		foreach (MotorLinkageQuest item in questConfigListByIpId)
		{
			MotorLinkageQuest current = item;
			if (IsQuestCanReceive(current.TaskId))
			{
				list[0].Add(current);
			}
			else if (IsQuestRewardReceived(current.TaskId))
			{
				list[2].Add(current);
			}
			else
			{
				list[1].Add(current);
			}
		}
		List<int> list2 = new List<int>();
		foreach (List<MotorLinkageQuest> item2 in list)
		{
			item2.Sort((MotorLinkageQuest a, MotorLinkageQuest b) => a.Sort - b.Sort);
			foreach (MotorLinkageQuest item3 in item2)
			{
				MotorLinkageQuest current3 = item3;
				list2.Add(current3.TaskId);
			}
		}
		return list2;
	}

	public List<int> GetSortedIpList()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<MotorLinkageIp> list = new List<MotorLinkageIp>(ActivityMotorLinkageConfig.Instance.GetIpConfigAll());
		list.Sort((MotorLinkageIp a, MotorLinkageIp b) => a.Sort - b.Sort);
		List<int> list2 = new List<int>();
		foreach (MotorLinkageIp item in list)
		{
			MotorLinkageIp current = item;
			list2.Add(current.Id);
		}
		return list2;
	}

	public bool IsStickerReceived(int stickerId)
	{
		return InventoryModel.Instance.GetItemCountByConfigId(stickerId) > 0;
	}

	public int GetQuestCurrentProgress(int questId)
	{
		if (!ActivityQuestData.TryGetValue(questId, out ActivityTaskData value))
		{
			return 0;
		}
		return value.Current;
	}

	public int GetQuestTargetProgress(int questId)
	{
		if (!ActivityQuestData.TryGetValue(questId, out ActivityTaskData value))
		{
			return 0;
		}
		return value.Target;
	}

	public bool IsQuestCanReceive(int questId)
	{
		if (ActivityQuestData.TryGetValue(questId, out ActivityTaskData value))
		{
			return value.Status == EActivityTaskState.FinishedAndUnclaimed;
		}
		return false;
	}

	public bool IsQuestRewardReceived(int questId)
	{
		if (ActivityQuestData.TryGetValue(questId, out ActivityTaskData value))
		{
			return value.Status == EActivityTaskState.FinishedAndClaimed;
		}
		return false;
	}

	public void OnQuestUpdateNotify(MotorcycleTaskUpdateNotify notify)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		ConditionTask task = notify.Task;
		int? num = ((task != null) ? new int?(task.Id) : ((int?)null));
		ActivityTaskData value = null;
		if (num.HasValue)
		{
			ActivityQuestData.TryGetValue(num.Value, out value);
		}
		if (value != null)
		{
			value.Current = notify.Task.Current;
			value.Target = notify.Task.Target;
			value.Status = TaskServerStatus2ClientStatus(notify.Task.Status);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void OnRewardReceiveNotify(int[] questIpList)
	{
		foreach (int key in questIpList)
		{
			if (ActivityQuestData.TryGetValue(key, out ActivityTaskData value))
			{
				value.Status = EActivityTaskState.FinishedAndClaimed;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasAnyRewardCanReceive()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorLinkageIp item in ActivityMotorLinkageConfig.Instance.GetIpConfigAll())
		{
			MotorLinkageIp current = item;
			if (IpHasAnyRewardCanReceive(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public int GetAllIpTotalProgress()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (MotorLinkageIp item in ActivityMotorLinkageConfig.Instance.GetIpConfigAll())
		{
			MotorLinkageIp current = item;
			num += GetIpTotalProgress(current.Id);
		}
		return num;
	}

	public int GetAllIpCurrentProgress()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (MotorLinkageIp item in ActivityMotorLinkageConfig.Instance.GetIpConfigAll())
		{
			MotorLinkageIp current = item;
			num += GetIpCurrentProgress(current.Id);
		}
		return num;
	}

	public bool IpHasAnyRewardCanReceive(int ipId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorLinkageQuest item in ActivityMotorLinkageConfig.Instance.GetQuestConfigListByIpId(ipId))
		{
			MotorLinkageQuest current = item;
			if (IsQuestCanReceive(current.TaskId))
			{
				return true;
			}
		}
		return false;
	}

	public int GetIpTotalProgress(int ipId)
	{
		return ActivityMotorLinkageConfig.Instance.GetQuestConfigListByIpId(ipId).Count;
	}

	public int GetIpCurrentProgress(int ipId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorLinkageQuest>? questConfigListByIpId = ActivityMotorLinkageConfig.Instance.GetQuestConfigListByIpId(ipId);
		int num = 0;
		foreach (MotorLinkageQuest item in questConfigListByIpId)
		{
			MotorLinkageQuest current = item;
			if (IsQuestRewardReceived(current.TaskId))
			{
				num++;
			}
		}
		return num;
	}

	public bool IsActivityCompleted()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorLinkageQuest> questConfigAll = ActivityMotorLinkageConfig.Instance.GetQuestConfigAll();
		int num = 0;
		foreach (MotorLinkageQuest item in questConfigAll)
		{
			MotorLinkageQuest current = item;
			if (IsQuestRewardReceived(current.TaskId))
			{
				num++;
			}
		}
		return num >= questConfigAll.Count;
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

	public void ReadRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 0, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasSkipRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
	}

	public void ReadSkipRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, 0, 0) == 0)
		{
			return true;
		}
		if (HasSkipRedDot())
		{
			return true;
		}
		if (IsActivityCompleted())
		{
			return false;
		}
		if (HasAnyRewardCanReceive())
		{
			return true;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsActivityCompleted();
	}
}
