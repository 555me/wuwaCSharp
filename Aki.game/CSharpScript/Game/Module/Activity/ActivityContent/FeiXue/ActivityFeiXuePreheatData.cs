using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class ActivityFeiXuePreheatData : ActivityBaseData
{
	private readonly Dictionary<int, FeiXuePreheatInfo> InfoMap = new Dictionary<int, FeiXuePreheatInfo>();

	private readonly Dictionary<int, FeiXuePreheatTaskData> FeiXuePreheatTaskDataMap = new Dictionary<int, FeiXuePreheatTaskData>();

	protected override void PhraseEx(ActivityData data)
	{
		FeiXuePreheatActivityInfo feiXuePreheatActivityInfo = data.FeiXuePreheatActivityInfo;
		RepeatedField<FeiXuePreheatInfo> val = ((feiXuePreheatActivityInfo != null) ? feiXuePreheatActivityInfo.FeiXuePreheatInfos : null);
		if (val != null)
		{
			InitFeiXuePreheatData((IReadOnlyList<FeiXuePreheatInfo>)val);
		}
	}

	public void InitFeiXuePreheatData(IReadOnlyList<FeiXuePreheatInfo> feiXuePreheatData)
	{
		InfoMap.Clear();
		foreach (FeiXuePreheatInfo feiXuePreheatDatum in feiXuePreheatData)
		{
			InfoMap[feiXuePreheatDatum.Id] = feiXuePreheatDatum;
			FeiXuePreheatTaskData value = new FeiXuePreheatTaskData(feiXuePreheatDatum);
			FeiXuePreheatTaskDataMap[feiXuePreheatDatum.Id] = value;
		}
	}

	public void UpdateFeiXuePreheatInfo(FeiXuePreheatInfo info)
	{
		InfoMap[info.Id] = info;
		if (FeiXuePreheatTaskDataMap.TryGetValue(info.Id, out FeiXuePreheatTaskData value))
		{
			value.UpdateTaskData(info);
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return IsAllTaskFinish();
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsExistClaimableTask())
		{
			return IsFirstDoingTaskIsUnClick();
		}
		return true;
	}

	public List<FeiXuePreheatTaskData> GetTaskDataList()
	{
		return new List<FeiXuePreheatTaskData>(FeiXuePreheatTaskDataMap.Values);
	}

	public List<FeiXuePreheatTaskData> GetTaskDataSortList()
	{
		List<FeiXuePreheatTaskData> list = new List<FeiXuePreheatTaskData>(FeiXuePreheatTaskDataMap.Values);
		list.Sort((FeiXuePreheatTaskData a, FeiXuePreheatTaskData b) => Priority(a) - Priority(b));
		return list;
	}

	private int Priority(FeiXuePreheatTaskData task)
	{
		int result = 3;
		if (task.IsUnclaimed)
		{
			return 0;
		}
		if (task.IsDoing)
		{
			return 1;
		}
		if (task.IsLock)
		{
			return 2;
		}
		return result;
	}

	public int GetTotalTaskNum()
	{
		return InfoMap.Count;
	}

	public int GetClaimableOrFinishedTaskNum()
	{
		int num = 0;
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State >= 2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetFinishedTaskNum()
	{
		int num = 0;
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State == 3)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsExistClaimableTask()
	{
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State == 2)
			{
				return true;
			}
		}
		return false;
	}

	public int GetFirstDoingTaskIndex()
	{
		List<FeiXuePreheatInfo> list = new List<FeiXuePreheatInfo>(InfoMap.Values);
		for (int i = 0; i < InfoMap.Count; i++)
		{
			if (list[i].State == 1)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetLastFinishedTaskIndex()
	{
		List<FeiXuePreheatInfo> list = new List<FeiXuePreheatInfo>(InfoMap.Values);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num].State == 2)
			{
				return num;
			}
		}
		return -1;
	}

	public bool IsFirstDoingTaskIsUnClick()
	{
		int firstDoingTaskIndex = GetFirstDoingTaskIndex();
		if (firstDoingTaskIndex == -1)
		{
			return false;
		}
		ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)27) as ServerStorageMap;
		if (!serverStorageMap.Has(firstDoingTaskIndex))
		{
			serverStorageMap.Set(firstDoingTaskIndex, 1);
			return true;
		}
		return serverStorageMap.Get(firstDoingTaskIndex) == 1;
	}

	public void CancelFirstDoingTaskRedDot()
	{
		int firstDoingTaskIndex = GetFirstDoingTaskIndex();
		if (firstDoingTaskIndex != -1)
		{
			ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)27) as ServerStorageMap;
			if (serverStorageMap.Has(firstDoingTaskIndex))
			{
				serverStorageMap.Set(firstDoingTaskIndex, 0);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool IsAllTaskClaimable()
	{
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State < 2)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllTaskFinish()
	{
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State != 3)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllTaskDone()
	{
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State != 2 && value.State != 3)
			{
				return false;
			}
		}
		return true;
	}

	public FeiXuePreheatInfo? GetTaskData(int id)
	{
		if (InfoMap.TryGetValue(id, out FeiXuePreheatInfo value))
		{
			return value;
		}
		return null;
	}

	public List<int> GetClaimableTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State == 2)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public FeiXuePreheatTaskData GetBtnGoShowTaskData()
	{
		FeiXuePreheatTaskData feiXuePreheatTaskData = null;
		FeiXuePreheatTaskData feiXuePreheatTaskData2 = null;
		bool flag = false;
		foreach (FeiXuePreheatInfo value in InfoMap.Values)
		{
			if (value.State == 1)
			{
				feiXuePreheatTaskData2 = new FeiXuePreheatTaskData(value);
			}
			if (!flag && value.State == 0)
			{
				feiXuePreheatTaskData = new FeiXuePreheatTaskData(value);
				flag = true;
			}
		}
		return feiXuePreheatTaskData2 ?? feiXuePreheatTaskData;
	}

	public FeiXuePreheatTaskData GetLastTaskData()
	{
		List<FeiXuePreheatInfo> list = new List<FeiXuePreheatInfo>(InfoMap.Values);
		return new FeiXuePreheatTaskData(list[list.Count - 1]);
	}

	public bool GetHasPlayFinishAnimation(int questIndex)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, questIndex, 0) == 1;
	}

	public void SetHasPlayFinishAnimation(int questIndex)
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, questIndex, 0, 1);
	}

	public bool GetHasPlaySearchInAnimation(int questIndex)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 101, questIndex, 0) == 1;
	}

	public void SetHasPlaySearchInAnimation(int questIndex)
	{
		ActivityModel.Instance.SaveActivityData(Id, 101, questIndex, 0, 1);
	}

	public bool GetHasPlayAllDoneAnimation()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 102, 0, 0) == 1;
	}

	public void SetHasPlayAllDoneAnimation()
	{
		ActivityModel.Instance.SaveActivityData(Id, 102, 0, 0, 1);
	}
}
