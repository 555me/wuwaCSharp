using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.SkipInterface;

public class DangoMonopolyTaskData : IStaticVariableResetter
{
	public int Id;

	public EDangoMonopolyTaskType TaskType;

	public string TaskDesc = "";

	public int RewardItemId;

	public int RewardItemCount;

	public DangoMonopolyTaskState TaskState;

	public long EndTime;

	public int Progress;

	public int TotalProgress;

	public int Sort;

	public int Source;

	private static List<DangoMonopolyTaskData>? RecycleList;

	static DangoMonopolyTaskData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RecycleList = new List<DangoMonopolyTaskData>();
	}

	public static void ResetStaticDefaultValue()
	{
		RecycleList = null;
	}

	public static DangoMonopolyTaskData Create(DangoMonopolyTask config)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (RecycleList != null && RecycleList.Count > 0)
		{
			DangoMonopolyTaskData dangoMonopolyTaskData = RecycleList[0];
			RecycleList.RemoveAt(0);
			dangoMonopolyTaskData.Init(config);
			return dangoMonopolyTaskData;
		}
		DangoMonopolyTaskData dangoMonopolyTaskData2 = new DangoMonopolyTaskData(config.TaskId);
		dangoMonopolyTaskData2.Init(config);
		return dangoMonopolyTaskData2;
	}

	public void Recycle()
	{
		if (RecycleList != null)
		{
			RecycleList.Add(this);
		}
	}

	private DangoMonopolyTaskData(int id)
	{
		Id = id;
	}

	private void Init(DangoMonopolyTask config)
	{
		Id = config.TaskId;
		TaskType = (EDangoMonopolyTaskType)config.TaskType;
		TaskDesc = config.Desc;
		RewardItemId = config.ItemId;
		RewardItemCount = config.ItemNum;
		Sort = config.Sort;
		Source = config.Source;
	}

	public void ProtoUpdateData(DangoMonopolyTaskData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TaskState = data.State;
		Progress = data.Progress;
		TotalProgress = data.Target;
	}

	public int GetTaskStateSort()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)TaskState == 1)
		{
			return 0;
		}
		if ((int)TaskState == 0)
		{
			return 1;
		}
		return 2;
	}

	public int GetSortResult(DangoMonopolyTaskData other)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (TaskState != other.TaskState)
		{
			return GetTaskStateSort() - other.GetTaskStateSort();
		}
		return Sort - other.Sort;
	}

	public void JumpSource()
	{
		if (Source != 0)
		{
			SkipTaskManager.RunByConfigId(Source);
		}
	}

	public bool IsCanReceive()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)TaskState == 1)
		{
			return true;
		}
		return false;
	}

	public void SetEndTime(long endTime)
	{
		EndTime = endTime;
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}
}
