using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Misc.PreemptiveFrameQueue;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public class MapMarkPreemptiveFrameQueue(int perFrameTaskLimit, int executeFrameInterval = 0) : SimplePreemptiveFrameQueue(perFrameTaskLimit, executeFrameInterval)
{
	private readonly Dictionary<EMarkType, Dictionary<int, IMapMarkPreemptiveFrameTask>> MarkTaskMap = new Dictionary<EMarkType, Dictionary<int, IMapMarkPreemptiveFrameTask>>();

	public override void AddTask(IPreemptiveFrameTask task)
	{
		base.AddTask(task);
		IMapMarkPreemptiveFrameTask mapMarkPreemptiveFrameTask = (IMapMarkPreemptiveFrameTask)task;
		if (!MarkTaskMap.TryGetValue(mapMarkPreemptiveFrameTask.MarkType, out Dictionary<int, IMapMarkPreemptiveFrameTask> value))
		{
			value = new Dictionary<int, IMapMarkPreemptiveFrameTask>();
			MarkTaskMap[mapMarkPreemptiveFrameTask.MarkType] = value;
		}
		value[mapMarkPreemptiveFrameTask.MarkId] = mapMarkPreemptiveFrameTask;
	}

	public void ForceExecuteTask(EMarkType markType, int markId)
	{
		IMapMarkPreemptiveFrameTask task = GetTask(markType, markId);
		if (task != null)
		{
			task.Execute();
			CancelMapTask(markType, markId);
		}
	}

	public void Flush()
	{
		EnableFlush = true;
		Process();
		EnableFlush = false;
	}

	public void CancelMapTask(EMarkType markType, int markId)
	{
		IMapMarkPreemptiveFrameTask task = GetTask(markType, markId);
		if (task != null)
		{
			CancelTask(task);
			RemoveTaskCache(task);
		}
	}

	private void RemoveTaskCache(IMapMarkPreemptiveFrameTask task)
	{
		if (MarkTaskMap.TryGetValue(task.MarkType, out Dictionary<int, IMapMarkPreemptiveFrameTask> value))
		{
			value.Remove(task.MarkId);
		}
	}

	public bool HasTask(EMarkType markType, int markId)
	{
		return GetTask(markType, markId) != null;
	}

	private IMapMarkPreemptiveFrameTask? GetTask(EMarkType markType, int markId)
	{
		if (markType == EMarkType.None)
		{
			foreach (Dictionary<int, IMapMarkPreemptiveFrameTask> value4 in MarkTaskMap.Values)
			{
				if (value4.TryGetValue(markId, out var value))
				{
					return value;
				}
			}
			return null;
		}
		if (MarkTaskMap.TryGetValue(markType, out Dictionary<int, IMapMarkPreemptiveFrameTask> value2))
		{
			value2.TryGetValue(markId, out var value3);
			return value3;
		}
		return null;
	}

	public void CancelMapTaskByType(EMarkType markType)
	{
		if (!MarkTaskMap.TryGetValue(markType, out Dictionary<int, IMapMarkPreemptiveFrameTask> value))
		{
			return;
		}
		foreach (IMapMarkPreemptiveFrameTask value2 in value.Values)
		{
			CancelTask(value2);
			RemoveTaskCache(value2);
		}
	}

	protected override void OnTaskComplete(IPreemptiveFrameTask task)
	{
		base.OnTaskComplete(task);
		IMapMarkPreemptiveFrameTask mapMarkPreemptiveFrameTask = (IMapMarkPreemptiveFrameTask)task;
		RemoveTaskCache(mapMarkPreemptiveFrameTask);
		EventSystem.Instance.Emit(EEventName.OnMapMarkTaskComplete, mapMarkPreemptiveFrameTask.MarkType, mapMarkPreemptiveFrameTask.MarkId);
	}
}
