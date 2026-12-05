using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class WuWuLogisticsActivityData : ActivityBaseData
{
	private readonly Dictionary<int, WuWuTaskData> TaskMap = new Dictionary<int, WuWuTaskData>();

	private readonly Dictionary<int, WuWuTaskPackData> TaskPackMap = new Dictionary<int, WuWuTaskPackData>();

	protected override void PhraseEx(ActivityData data)
	{
		if (data == null)
		{
			return;
		}
		WuWuWeekActivity wuWuWeekActivity = data.WuWuWeekActivity;
		if (wuWuWeekActivity == null)
		{
			return;
		}
		if (wuWuWeekActivity.ConditionTasks != null)
		{
			foreach (ConditionTask conditionTask in wuWuWeekActivity.ConditionTasks)
			{
				UpdateTaskData(conditionTask);
			}
		}
		if (wuWuWeekActivity.TaskPack == null)
		{
			return;
		}
		foreach (WuWuTaskPack item in wuWuWeekActivity.TaskPack)
		{
			UpdateTaskPackData(item);
		}
	}

	public void UpdateTaskData(ConditionTask taskInfo, int taskPackId = 0)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (taskInfo != null)
		{
			int id = taskInfo.Id;
			if (!TaskMap.TryGetValue(id, out WuWuTaskData value))
			{
				value = new WuWuTaskData();
				TaskMap[id] = value;
			}
			value.TaskId = id;
			value.TaskPackId = taskPackId;
			value.Progress = taskInfo.Current;
			value.TargetProgress = taskInfo.Target;
			value.State = ConvertTaskState(taskInfo.Status);
		}
	}

	private void UpdateTaskPackData(WuWuTaskPack packInfo)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (packInfo == null)
		{
			return;
		}
		int wuWuPackageId = packInfo.WuWuPackageId;
		if (!TaskPackMap.TryGetValue(wuWuPackageId, out WuWuTaskPackData value))
		{
			value = new WuWuTaskPackData();
			TaskPackMap[wuWuPackageId] = value;
			IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
			if (allTaskPackage != null)
			{
				int prePackCfgId = 0;
				foreach (WuWuTaskPackage item in allTaskPackage)
				{
					WuWuTaskPackage current = item;
					if (current.Id == wuWuPackageId)
					{
						break;
					}
					prePackCfgId = current.Id;
				}
				value.PrePackCfgId = prePackCfgId;
			}
		}
		value.TaskPackId = wuWuPackageId;
		value.UnlockTime = packInfo.UnLockTime;
		value.HadReward = packInfo.HadReward;
	}

	private EWuWuTaskState ConvertTaskState(ConditionTaskState protoState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)protoState != 1)
		{
			if ((int)protoState == 2)
			{
				return EWuWuTaskState.Taken;
			}
			return EWuWuTaskState.Running;
		}
		return EWuWuTaskState.Finish;
	}

	public WuWuTaskData? GetTaskById(int taskId)
	{
		if (!TaskMap.TryGetValue(taskId, out WuWuTaskData value))
		{
			return null;
		}
		return value;
	}

	public WuWuTaskPackData? GetTaskPackById(int taskPackId)
	{
		if (!TaskPackMap.TryGetValue(taskPackId, out WuWuTaskPackData value))
		{
			return null;
		}
		return value;
	}

	public bool HasRewardToClaim()
	{
		foreach (WuWuTaskData value in TaskMap.Values)
		{
			if (IsPackUnlocked(value.TaskPackId) && value.CanReceiveReward)
			{
				return true;
			}
		}
		return false;
	}

	public int GetCompletedPackCount()
	{
		int num = 0;
		foreach (WuWuTaskPackData value in TaskPackMap.Values)
		{
			if (TargetPackIsFullyRewarded(value.TaskPackId))
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalTaskCount()
	{
		return TaskMap.Count;
	}

	public int GetTotalTaskPackCount()
	{
		return TaskPackMap.Count;
	}

	public bool TargetPackIsAllCompleted(int packId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(packId);
		if (weekTaskByWrapId == null)
		{
			return false;
		}
		foreach (WuWuWeekTask item in weekTaskByWrapId)
		{
			WuWuWeekTask current = item;
			WuWuTaskData taskById = GetTaskById(current.Id);
			if (taskById == null)
			{
				return false;
			}
			if (!taskById.IsCompleted)
			{
				return false;
			}
		}
		return true;
	}

	public bool TargetPackIsAllRewarded(int packId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(packId);
		if (weekTaskByWrapId == null)
		{
			return false;
		}
		foreach (WuWuWeekTask item in weekTaskByWrapId)
		{
			WuWuWeekTask current = item;
			WuWuTaskData taskById = GetTaskById(current.Id);
			if (taskById == null)
			{
				return false;
			}
			if (!taskById.IsRewarded)
			{
				return false;
			}
		}
		return true;
	}

	public bool TargetPackIsFullyRewarded(int packId)
	{
		WuWuTaskPackData taskPackById = GetTaskPackById(packId);
		if (taskPackById == null)
		{
			return false;
		}
		if (TargetPackIsAllRewarded(packId))
		{
			return taskPackById.HadReward;
		}
		return false;
	}

	public bool TargetPackChildTaskHasReceiveReward(int packId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(packId);
		if (weekTaskByWrapId == null)
		{
			return false;
		}
		foreach (WuWuWeekTask item in weekTaskByWrapId)
		{
			WuWuWeekTask current = item;
			WuWuTaskData taskById = GetTaskById(current.Id);
			if (taskById == null)
			{
				return false;
			}
			if (taskById.CanReceiveReward)
			{
				return true;
			}
		}
		return false;
	}

	public bool TargetPackHasReceiveReward(int packId)
	{
		WuWuTaskPackData taskPackById = GetTaskPackById(packId);
		if (taskPackById == null)
		{
			return false;
		}
		if (!taskPackById.HadReward)
		{
			return TargetPackIsAllCompleted(packId);
		}
		return false;
	}

	public bool IsPackUnlocked(int packId)
	{
		WuWuTaskPackData taskPackById = GetTaskPackById(packId);
		if (taskPackById == null || !taskPackById.IsUnlock)
		{
			return false;
		}
		if (taskPackById.PrePackCfgId == 0)
		{
			return true;
		}
		if (taskPackById.PrePackCfgId > 0)
		{
			return TargetPackIsAllCompleted(taskPackById.PrePackCfgId);
		}
		return false;
	}

	public int GetDefaultOpenPackCfgId()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null || allTaskPackage.Count == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			num2 = ((num2 == 0) ? current.Id : num2);
			bool flag = true;
			if (IsPackUnlocked(current.Id))
			{
				IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(current.Id);
				if (weekTaskByWrapId != null)
				{
					foreach (WuWuWeekTask item2 in weekTaskByWrapId)
					{
						WuWuWeekTask current2 = item2;
						WuWuTaskData taskById = GetTaskById(current2.Id);
						if (taskById == null || !taskById.IsCompleted)
						{
							num3 = ((num3 == 0) ? current.Id : num3);
							flag = false;
						}
						else if (taskById.CanReceiveReward)
						{
							num = ((num == 0) ? current.Id : num);
						}
					}
				}
				WuWuTaskPackData taskPackById = GetTaskPackById(current.Id);
				if (flag && (taskPackById == null || !taskPackById.HadReward))
				{
					return current.Id;
				}
			}
			else
			{
				num4 = ((num4 == 0) ? current.Id : num4);
			}
		}
		if (num > 0)
		{
			return num;
		}
		if (num3 > 0)
		{
			return num3;
		}
		if (num4 > 0)
		{
			return num4;
		}
		return num2;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return false;
		}
		ServerStorageMapMap serverStorageMapMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)1) as ServerStorageMapMap;
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			bool flag = IsPackUnlocked(current.Id);
			WuWuTaskPackData taskPackById = GetTaskPackById(current.Id);
			if (flag && taskPackById != null)
			{
				if (!serverStorageMapMap.Get(Id, current.Id).HasValue)
				{
					return true;
				}
				if (TargetPackHasReceiveReward(current.Id))
				{
					return true;
				}
				if (TargetPackChildTaskHasReceiveReward(current.Id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasFirstUnlockPack()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return false;
		}
		ServerStorageMapMap serverStorageMapMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)1) as ServerStorageMapMap;
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			if (!serverStorageMapMap.Get(Id, current.Id).HasValue && IsPackUnlocked(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void SetFirstUnlockPack()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return;
		}
		ServerStorageMapMap serverStorageMapMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)1) as ServerStorageMapMap;
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			if (!serverStorageMapMap.Get(Id, current.Id).HasValue && IsPackUnlocked(current.Id))
			{
				serverStorageMapMap.Set(Id, current.Id, current.Id);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public List<int>? GetTargetPackCanReceiveTaskIds(int packId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(packId);
		if (weekTaskByWrapId != null)
		{
			List<int> list = new List<int>();
			{
				foreach (WuWuWeekTask item in weekTaskByWrapId)
				{
					WuWuWeekTask current = item;
					WuWuTaskData taskById = GetTaskById(current.Id);
					if (taskById != null && taskById.CanReceiveReward)
					{
						list.Add(current.Id);
					}
				}
				return list;
			}
		}
		return null;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (TaskMap.Count == 0)
		{
			return false;
		}
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return false;
		}
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			if (!TargetPackIsFullyRewarded(current.Id))
			{
				return false;
			}
		}
		return true;
	}
}
