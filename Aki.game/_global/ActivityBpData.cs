using System.Collections.Generic;
using Aki.Protocol;

public class ActivityBpData
{
	public int ActivityId { get; }

	public ActivityBpSnapshot? Bp { get; }

	public IReadOnlyList<ActivityBpTaskSnapshot> Tasks { get; }

	private ActivityBpData(int activityId, ActivityBpSnapshot? bp, IReadOnlyList<ActivityBpTaskSnapshot> tasks)
	{
		ActivityId = activityId;
		Bp = bp;
		Tasks = tasks;
	}

	internal static ActivityBpData Create(int activityId, ActivityBpInfo? bpInfo, IEnumerable<ConditionTask>? tasks)
	{
		return new ActivityBpData(activityId, (bpInfo == null) ? null : new ActivityBpSnapshot(bpInfo), CopyTasks(tasks));
	}

	internal static ActivityBpData Empty(int activityId)
	{
		return new ActivityBpData(activityId, null, new List<ActivityBpTaskSnapshot>());
	}

	internal ActivityBpData WithBp(ActivityBpInfo bpInfo)
	{
		return new ActivityBpData(ActivityId, new ActivityBpSnapshot(bpInfo), Tasks);
	}

	internal ActivityBpData WithTasks(IEnumerable<ConditionTask> tasks)
	{
		return new ActivityBpData(ActivityId, Bp, CopyTasks(tasks));
	}

	internal ActivityBpData WithTaskUpdates(IEnumerable<ConditionTask> updates)
	{
		List<ActivityBpTaskSnapshot> list = new List<ActivityBpTaskSnapshot>(Tasks);
		foreach (ConditionTask update in updates)
		{
			int num = list.FindIndex((ActivityBpTaskSnapshot task) => task.Id == update.Id);
			if (num >= 0)
			{
				list[num] = list[num].WithProgressUpdate(update);
			}
			else
			{
				list.Add(new ActivityBpTaskSnapshot(update));
			}
		}
		return new ActivityBpData(ActivityId, Bp, list);
	}

	internal ActivityBpData WithBpTaken(IEnumerable<int> commonLevels, IEnumerable<int> limitLevels)
	{
		ActivityBpSnapshot activityBpSnapshot = Bp?.WithTaken(commonLevels, limitLevels);
		if (activityBpSnapshot != Bp)
		{
			return new ActivityBpData(ActivityId, activityBpSnapshot, Tasks);
		}
		return this;
	}

	internal ActivityBpData WithTasksTaken(IEnumerable<int> taskIds)
	{
		HashSet<int> hashSet = new HashSet<int>(taskIds);
		List<ActivityBpTaskSnapshot> list = new List<ActivityBpTaskSnapshot>(Tasks.Count);
		bool flag = false;
		foreach (ActivityBpTaskSnapshot task in Tasks)
		{
			ActivityBpTaskSnapshot activityBpTaskSnapshot = (hashSet.Contains(task.Id) ? task.WithStatus((ConditionTaskState)2) : task);
			flag |= activityBpTaskSnapshot != task;
			list.Add(activityBpTaskSnapshot);
		}
		if (!flag)
		{
			return this;
		}
		return new ActivityBpData(ActivityId, Bp, list);
	}

	private static List<ActivityBpTaskSnapshot> CopyTasks(IEnumerable<ConditionTask>? tasks)
	{
		List<ActivityBpTaskSnapshot> list = new List<ActivityBpTaskSnapshot>();
		if (tasks == null)
		{
			return list;
		}
		foreach (ConditionTask task in tasks)
		{
			list.Add(new ActivityBpTaskSnapshot(task));
		}
		return list;
	}
}
