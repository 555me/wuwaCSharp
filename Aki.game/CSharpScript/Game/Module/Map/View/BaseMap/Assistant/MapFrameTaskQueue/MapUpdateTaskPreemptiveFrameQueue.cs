using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Misc.PreemptiveFrameQueue;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public class MapUpdateTaskPreemptiveFrameQueue(int perFrameTaskLimit, int executeFrameInterval = 0) : SimplePreemptiveFrameQueue(perFrameTaskLimit, executeFrameInterval)
{
	private readonly Dictionary<int, IMapMarkPreemptiveFrameTask> MarkTaskMap = new Dictionary<int, IMapMarkPreemptiveFrameTask>();

	public override void AddTask(IPreemptiveFrameTask task)
	{
		if (task is IMapMarkPreemptiveFrameTask mapMarkPreemptiveFrameTask && !MarkTaskMap.ContainsKey(mapMarkPreemptiveFrameTask.MarkId))
		{
			MarkTaskMap[mapMarkPreemptiveFrameTask.MarkId] = mapMarkPreemptiveFrameTask;
			base.AddTask(mapMarkPreemptiveFrameTask);
		}
	}

	protected override void OnTaskComplete(IPreemptiveFrameTask task)
	{
		if (task is IMapMarkPreemptiveFrameTask mapMarkPreemptiveFrameTask)
		{
			MarkTaskMap.Remove(mapMarkPreemptiveFrameTask.MarkId);
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		MarkTaskMap.Clear();
	}
}
