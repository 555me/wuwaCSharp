using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using Google.Protobuf.Collections;

public class BeginnerCarnivalData : ActivityBaseData
{
	public int ChoseRoleId;

	public int GetRoleTaskId;

	public int ItemId;

	public Dictionary<int, List<ActivityTask>> TaskDataMap { get; } = new Dictionary<int, List<ActivityTask>>();

	public Dictionary<int, List<int>> JumpTaskMap { get; } = new Dictionary<int, List<int>>();

	public List<int> GachaId { get; } = new List<int>();

	public List<int> GiftId { get; } = new List<int>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		TaskDataMap.Clear();
		NewbieCarnivalData newbieCarnivalData = data.NewbieCarnivalData;
		object obj;
		if (newbieCarnivalData == null)
		{
			obj = null;
		}
		else
		{
			ActivityTaskData activityTaskData = newbieCarnivalData.ActivityTaskData;
			obj = ((activityTaskData != null) ? activityTaskData.ActivityTasks : null);
		}
		RepeatedField<ActivityTask> val = (RepeatedField<ActivityTask>)obj;
		NewbieCarnivalTask value;
		if (val != null)
		{
			foreach (ActivityTask item in val)
			{
				Nullable newbieCarnivalTask = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTask(item.Id);
				if (newbieCarnivalTask.HasValue)
				{
					Dictionary<int, List<ActivityTask>> taskDataMap = TaskDataMap;
					value = newbieCarnivalTask.Value;
					if (!taskDataMap.TryGetValue(value.TaskType, out List<ActivityTask> value2) || value2 == null)
					{
						value2 = new List<ActivityTask>();
					}
					value2.Add(item);
					Dictionary<int, List<ActivityTask>> taskDataMap2 = TaskDataMap;
					value = newbieCarnivalTask.Value;
					taskDataMap2[value.TaskType] = value2;
				}
			}
		}
		JumpTaskMap.Clear();
		NewbieCarnivalData newbieCarnivalData2 = data.NewbieCarnivalData;
		RepeatedField<JumpTaskCondInfo> val2 = ((newbieCarnivalData2 != null) ? newbieCarnivalData2.JumpTaskCondInfos : null);
		if (val2 != null)
		{
			foreach (JumpTaskCondInfo item2 in val2)
			{
				JumpTaskMap[item2.JumpTaskId] = new List<int>((IEnumerable<int>)item2.ConditionGroupIds);
			}
		}
		ChoseRoleId = ((data.NewbieCarnivalData != null) ? data.NewbieCarnivalData.RoleId : 0);
		NewbieCarnivalParam value3 = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalParam(data.Id).Value;
		ItemId = value3.ItemId;
		GachaId.Clear();
		GachaId.AddRange(value3.GetGachaIdsArray());
		GiftId.Clear();
		GiftId.AddRange(value3.GetPayGiftsArray());
		value = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTaskByTaskType(0).Value;
		GetRoleTaskId = value.TaskId;
	}

	public (int, int) GetProgress(int typeId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if (!TaskDataMap.TryGetValue(typeId, out List<ActivityTask> value) || value == null)
		{
			return (0, 0);
		}
		int count = value.Count;
		int num = 0;
		foreach (ActivityTask item in value)
		{
			if ((int)item.Status == 2)
			{
				num++;
			}
		}
		return (num, count);
	}

	public ActivityTask? GetTaskDataById(int taskId)
	{
		foreach (KeyValuePair<int, List<ActivityTask>> item in TaskDataMap)
		{
			foreach (ActivityTask item2 in item.Value)
			{
				if (item2.Id == taskId)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public List<int> GetTaskIdListByTypeId(int typeId)
	{
		List<int> list = new List<int>();
		if (TaskDataMap.TryGetValue(typeId, out List<ActivityTask> value) && value != null)
		{
			foreach (ActivityTask item in value)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public bool GetAnyRedDotShow()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, List<ActivityTask>> item in TaskDataMap)
		{
			foreach (ActivityTask item2 in item.Value)
			{
				if ((int)item2.Status == 1)
				{
					return true;
				}
			}
		}
		if (FunctionModel.Instance.IsOpen(10009) && GachaModel.Instance.GachaInfoArray != null && !GetHaveGachaEnter())
		{
			ProtoGachaInfo? gachaInfo = GachaModel.Instance.GetGachaInfo(GachaId[0]);
			ProtoGachaInfo gachaInfo2 = GachaModel.Instance.GetGachaInfo(GachaId[1]);
			if (gachaInfo != null || gachaInfo2 != null)
			{
				return true;
			}
		}
		if (FunctionModel.Instance.IsOpen(10010) && !GetHaveShopEnter())
		{
			bool flag = false;
			foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.GiftBag, 5))
			{
				IRemainingData remainingData = payShopTabDatum.GetRemainingData();
				if (remainingData != null && remainingData.Count > 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		if (ChoseRoleId == 0)
		{
			return true;
		}
		return false;
	}

	public bool GetAnyTaskRedDotShow()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, List<ActivityTask>> item in TaskDataMap)
		{
			foreach (ActivityTask item2 in item.Value)
			{
				if ((int)item2.Status == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetTabRedDotShow(int tabIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (!TaskDataMap.TryGetValue(tabIndex, out List<ActivityTask> value) || value == null)
		{
			return false;
		}
		foreach (ActivityTask item in value)
		{
			if ((int)item.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetRoleGetTaskTabRedDotShow(int tabIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		if (!TaskDataMap.TryGetValue(tabIndex, out List<ActivityTask> value) || value == null)
		{
			return false;
		}
		foreach (ActivityTask item in value)
		{
			if ((int)item.Status == 1)
			{
				return true;
			}
		}
		List<ActivityTask> value2;
		foreach (ActivityTask item2 in (TaskDataMap.TryGetValue(0, out value2) && value2 != null) ? value2 : new List<ActivityTask>())
		{
			if ((int)item2.Status == 1)
			{
				return true;
			}
		}
		if (ChoseRoleId == 0)
		{
			return true;
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetAnyRedDotShow();
	}

	public int GetCurrentItemCount()
	{
		if (ItemId == 0)
		{
			return 0;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(ItemId);
	}

	public bool GetHaveShopEnter()
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalShop, defaultValue: false);
		if (!player)
		{
			return false;
		}
		return player;
	}

	public void SetShopEnter()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalShop, value: true);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool GetHaveGachaEnter()
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalGacha, defaultValue: false);
		if (!player)
		{
			return false;
		}
		return player;
	}

	public void SetGachaEnter()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalGacha, value: true);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool GetHaveChoseRoleViewEnter()
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalChoseRoleView, defaultValue: false);
		if (!player)
		{
			return false;
		}
		return player;
	}

	public void SetChoseRoleViewEnter()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BeginnerCarnivalChoseRoleView, value: true);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}
}
