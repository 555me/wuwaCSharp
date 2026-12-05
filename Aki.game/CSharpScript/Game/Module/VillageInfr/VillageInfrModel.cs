using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.VillageInfr;

[Model(0)]
public class VillageInfrModel : ModelBase
{
	private readonly Dictionary<int, IVillageInfrTreeData> TreeDataMap = new Dictionary<int, IVillageInfrTreeData>();

	private readonly Dictionary<int, VillageInfrLimitTaskData> TaskDataMap = new Dictionary<int, VillageInfrLimitTaskData>();

	private int TraceTreeId;

	private readonly HashSet<int> ReceivedScoreRewardId = new HashSet<int>();

	private long VillageExpInner;

	private int VillageLevelInner;

	private long VillageLevelReachTimeInner;

	private InfrV2StatusPb VillageStatusInner;

	private VillageInfrActivityData? ActivityData;

	private List<int> TreeFinishConditions = new List<int>();

	private static VillageInfrModel? _Instance;

	public static VillageInfrModel Instance => _Instance;

	public void SetData(InfrV2Pb data)
	{
		SetAllTreeData(data.TreeInfo);
		SetVillageData(data.FireInfo);
		SetTaskData((IList<ConditionTask>)data.ConditionTasks);
		SetScoreRewardData((IList<int>)data.RewardScoreIds);
		SetAllTreeFinishConditionData((IList<int>)data.TreeFinishCond);
	}

	public IVillageInfrTreeData? GetTreeData(int treeId)
	{
		if (TreeDataMap.TryGetValue(treeId, out IVillageInfrTreeData value))
		{
			return value;
		}
		return null;
	}

	public List<IVillageInfrTreeData> GetAllTreeData()
	{
		return new List<IVillageInfrTreeData>(TreeDataMap.Values);
	}

	public void SetAllTreeData(InfrV2TreePb data)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		TreeDataMap.Clear();
		foreach (InfrV2OneTree tree in data.Trees)
		{
			TreeDataMap.Add(tree.TreeId, new VillageInfrTreeData
			{
				Id = tree.TreeId,
				Status = tree.Status,
				CompleteTime = tree.CompleteTime
			});
		}
		TraceTreeId = data.ManualTraceTree;
		EventSystem.Instance.Emit(EEventName.VillageInfrTreeDataUpdate);
	}

	public void SetTreeData(InfrV2OneTree treeData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TreeDataMap[treeData.TreeId] = new VillageInfrTreeData
		{
			Id = treeData.TreeId,
			Status = treeData.Status,
			CompleteTime = treeData.CompleteTime
		};
		EventSystem.Instance.Emit(EEventName.VillageInfrTreeDataUpdate);
	}

	public void SetTraceTreeId(int treeId)
	{
		TraceTreeId = treeId;
		EventSystem.Instance.Emit(EEventName.VillageInfrTreeDataUpdate);
	}

	public int GetTraceTreeId()
	{
		return TraceTreeId;
	}

	public long GetVillageExp()
	{
		return VillageExpInner;
	}

	public int GetVillageLevel()
	{
		return VillageLevelInner;
	}

	public long GetVillageLevelReachTime()
	{
		return VillageLevelReachTimeInner;
	}

	public InfrV2StatusPb GetVillageStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return VillageStatusInner;
	}

	public void SetVillageData(InfrV2FirePb data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		VillageExpInner = data.FireExp;
		VillageLevelInner = data.FireLevel;
		VillageLevelReachTimeInner = data.FireLevelReachTime;
		VillageStatusInner = data.FireStatus;
		EventSystem.Instance.Emit(EEventName.VillageInfrVillageDataUpdate);
	}

	public void SetActivityData(VillageInfrActivityData activityData)
	{
		ActivityData = activityData;
	}

	public VillageInfrActivityData? GetActivityData()
	{
		if (ActivityData == null)
		{
			Log.Instance.Error((ELogModule)303, (ELogAuthor)87, "VillageInfrActivityData is undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return ActivityData;
	}

	public void SetTaskData(IList<ConditionTask> activityTasks)
	{
		TaskDataMap.Clear();
		foreach (ConditionTask activityTask in activityTasks)
		{
			VillageInfrLimitTaskData villageInfrLimitTaskData = new VillageInfrLimitTaskData(activityTask.Id);
			TaskDataMap.Add(activityTask.Id, villageInfrLimitTaskData);
			villageInfrLimitTaskData.UpdateData(activityTask);
		}
		EventSystem.Instance.Emit(EEventName.VillageInfrActivityTaskDataUpdate);
	}

	public void SetTaskReceive(List<int> taskIdList)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (int taskId in taskIdList)
		{
			if (TaskDataMap.TryGetValue(taskId, out VillageInfrLimitTaskData value))
			{
				value.Status = (ConditionTaskState)2;
			}
		}
		EventSystem.Instance.Emit(EEventName.VillageInfrActivityTaskDataUpdate);
	}

	public void SetScoreRewardData(IList<int> scoreRewardIds)
	{
		ReceivedScoreRewardId.Clear();
		foreach (int scoreRewardId in scoreRewardIds)
		{
			ReceivedScoreRewardId.Add(scoreRewardId);
		}
		EventSystem.Instance.Emit(EEventName.VillageInfrScoreRewardDataUpdate);
	}

	public void AddScoreRewardData(List<int> scoreRewardIds)
	{
		foreach (int scoreRewardId in scoreRewardIds)
		{
			ReceivedScoreRewardId.Add(scoreRewardId);
		}
		EventSystem.Instance.Emit(EEventName.VillageInfrScoreRewardDataUpdate);
	}

	public void SetAllTreeFinishConditionData(IList<int> data)
	{
		TreeFinishConditions = new List<int>(data);
		EventSystem.Instance.Emit(EEventName.VillageInfrTreeFinishCondDataUpdate);
	}

	public bool IsScoreRewardReceived(int id)
	{
		return ReceivedScoreRewardId.Contains(id);
	}

	public void UpdateActivityTask(ConditionTask data)
	{
		if (!TaskDataMap.TryGetValue(data.Id, out VillageInfrLimitTaskData value))
		{
			value = new VillageInfrLimitTaskData(data.Id);
		}
		value.UpdateData(data);
		TaskDataMap[data.Id] = value;
		EventSystem.Instance.Emit(EEventName.VillageInfrActivityTaskDataUpdate);
	}

	public List<VillageInfrLimitTaskData> GetActivityTaskDataList()
	{
		List<VillageInfrLimitTaskData> list = new List<VillageInfrLimitTaskData>(TaskDataMap.Values);
		list.Sort((VillageInfrLimitTaskData a, VillageInfrLimitTaskData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			return (a.Status != b.Status) ? (GetStatusPriority(a.Status) - GetStatusPriority(b.Status)) : (a.ConfigId - b.ConfigId);
		});
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Index = num + 1;
		}
		return list;
	}

	private int GetStatusPriority(ConditionTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)status switch
		{
			1 => 1, 
			0 => 2, 
			2 => 3, 
			_ => 0, 
		};
	}

	public bool GetTaskRedDot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		foreach (VillageInfrLimitTaskData value in TaskDataMap.Values)
		{
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetTreeIsUnlock(int treeId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (TreeDataMap.TryGetValue(treeId, out IVillageInfrTreeData value))
		{
			return (int)value.Status > 0;
		}
		return false;
	}

	public bool GetTreeIsComplete(int treeId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (TreeDataMap.TryGetValue(treeId, out IVillageInfrTreeData value))
		{
			return (int)value.Status == 2;
		}
		return false;
	}

	public bool GetCanVillageLevelUp()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int infrMaxLevel = VillageInfrConfig.Instance.GetInfrMaxLevel();
		if (VillageLevelInner == 0 || VillageLevelInner >= infrMaxLevel)
		{
			return false;
		}
		InfrV2Level value = VillageInfrConfig.Instance.GetInfrLevel(VillageLevelInner).Value;
		Dictionary<int, int>.Enumerator enumerator = value.Requirement().GetEnumerator();
		enumerator.MoveNext();
		KeyValuePair<int, int> current = enumerator.Current;
		int key = current.Key;
		int value2 = current.Value;
		return InventoryModel.Instance.GetItemCountByConfigId(key) >= value2;
	}

	public bool HasTreeCanLevelUp()
	{
		foreach (IVillageInfrTreeData value in TreeDataMap.Values)
		{
			if (GetCanTreeLevelUp(value.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetCanTreeLevelUp(int treeId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!TreeDataMap.TryGetValue(treeId, out IVillageInfrTreeData value) || (int)value.Status != 1)
		{
			return false;
		}
		InfrV2TreeBuild value2 = VillageInfrConfig.Instance.GetInfrTreeBuild(treeId).Value;
		Dictionary<int, int>.Enumerator enumerator = value2.Requirement().GetEnumerator();
		enumerator.MoveNext();
		KeyValuePair<int, int> current = enumerator.Current;
		int key = current.Key;
		int value3 = current.Value;
		return InventoryModel.Instance.GetItemCountByConfigId(key) >= value3;
	}

	public List<int> GetCanReceiveScoreRewardIds()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int rewardScore = GetRewardScore();
		List<int> list = new List<int>();
		foreach (InfrV2ScoreReward item in VillageInfrConfig.Instance.GetScoreReward())
		{
			InfrV2ScoreReward current = item;
			if (current.Score <= rewardScore && !IsScoreRewardReceived(current.Id))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool HasScoreReward()
	{
		return GetCanReceiveScoreRewardIds().Count > 0;
	}

	public int GetRewardScore()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(ConfigCommonParamById.GetIntConfig("InfrV2ScoreItem").Value);
	}

	public bool CanShowNewTip(int itemId, int count)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int? treeIdByItemId = VillageInfrConfig.Instance.GetTreeIdByItemId(itemId);
		if (!treeIdByItemId.HasValue)
		{
			return false;
		}
		InfrV2TreeBuild value = VillageInfrConfig.Instance.GetInfrTreeBuild(treeIdByItemId.Value).Value;
		Dictionary<int, int>.Enumerator enumerator = value.Requirement().GetEnumerator();
		enumerator.MoveNext();
		KeyValuePair<int, int> current = enumerator.Current;
		int key = current.Key;
		int value2 = current.Value;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key);
		if (itemCountByConfigId >= value2)
		{
			return itemCountByConfigId - count < value2;
		}
		return false;
	}

	public List<int> GetTreeFinishConditions()
	{
		return TreeFinishConditions;
	}

	public static VillageInfrModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new VillageInfrModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VillageInfrModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
