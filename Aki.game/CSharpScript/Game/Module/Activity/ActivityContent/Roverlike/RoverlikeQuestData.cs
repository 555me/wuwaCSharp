using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeQuestData
{
	public int ActivityId;

	private readonly Dictionary<int, ConditionTask> TaskById = new Dictionary<int, ConditionTask>();

	public void Reset()
	{
		ActivityId = 0;
		TaskById.Clear();
	}

	public void PhraseEx(int activityId, RoverRogueActivityData roverData)
	{
		ActivityId = activityId;
		TaskById.Clear();
		UpdateTasks((IReadOnlyList<ConditionTask>)roverData.ConditionTasks);
	}

	public void UpdateTasks(IReadOnlyList<ConditionTask> tasks)
	{
		foreach (ConditionTask task in tasks)
		{
			TaskById[task.Id] = task;
		}
	}

	public ConditionTask? GetTask(int taskId)
	{
		if (!TaskById.TryGetValue(taskId, out ConditionTask value))
		{
			return null;
		}
		return value;
	}

	public List<int> GetAllTakeableTaskIds()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		foreach (ConditionTask value in TaskById.Values)
		{
			if ((int)value.Status == 1)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public void MarkTaken(int taskId)
	{
		if (TaskById.TryGetValue(taskId, out ConditionTask value))
		{
			value.Status = (ConditionTaskState)2;
		}
	}

	public List<int> GetSortedTaskIdList()
	{
		List<int> list = new List<int>(TaskById.Keys);
		list.Sort((int a, int b) =>
		{
			int statusSortWeight = GetStatusSortWeight(a);
			int statusSortWeight2 = GetStatusSortWeight(b);
			return (statusSortWeight != statusSortWeight2) ? (statusSortWeight - statusSortWeight2) : (a - b);
		});
		return list;
	}

	public int GetTakenCount()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (ConditionTask value in TaskById.Values)
		{
			if ((int)value.Status == 2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalCount()
	{
		return TaskById.Count;
	}

	public bool IsAllTaken()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (TaskById.Count <= 0)
		{
			return false;
		}
		foreach (ConditionTask value in TaskById.Values)
		{
			if ((int)value.Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasRedDot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		foreach (ConditionTask value in TaskById.Values)
		{
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	private int GetStatusSortWeight(int taskId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		Nullable val = (TaskById.TryGetValue(taskId, out ConditionTask value) ? new Nullable(value.Status) : ((Nullable)null));
		if ((int)val.GetValueOrDefault() == 1)
		{
			return 0;
		}
		if ((int)val.GetValueOrDefault() == 2)
		{
			return 2;
		}
		return 1;
	}
}
