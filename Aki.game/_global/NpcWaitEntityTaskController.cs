using System;
using System.Collections.Generic;

public class NpcWaitEntityTaskController
{
	public const int WAIT_IGNORE_ACTOR_TIMEOUT = 30000;

	private readonly Entity? OwnerEntity;

	private readonly List<NpcWaitEntityTask> WaitEntityTaskList = new List<NpcWaitEntityTask>();

	private readonly Dictionary<ETaskType, Func<Entity, int, NpcWaitEntityTask>> TasksMap = new Dictionary<ETaskType, Func<Entity, int, NpcWaitEntityTask>>();

	private bool IsInit;

	public NpcWaitEntityTaskController(Entity entity)
	{
		OwnerEntity = entity;
	}

	private void Init()
	{
		TasksMap[ETaskType.IgnoreCollision] = (Entity npcEntity, int pbDataId) => new NpcIgnoreCollisionTask(npcEntity, pbDataId);
	}

	public void Dispose()
	{
		foreach (NpcWaitEntityTask waitEntityTask in WaitEntityTaskList)
		{
			waitEntityTask.Stop();
		}
		WaitEntityTaskList.Clear();
	}

	public void AddTask(List<int>? pbDataIdArray, ETaskType type)
	{
		if (pbDataIdArray != null && pbDataIdArray.Count == 0)
		{
			return;
		}
		if (!IsInit)
		{
			IsInit = true;
			Init();
		}
		Func<Entity, int, NpcWaitEntityTask> func = TasksMap[type];
		foreach (int item2 in pbDataIdArray)
		{
			NpcWaitEntityTask item = func(OwnerEntity, item2);
			WaitEntityTaskList.Add(item);
		}
	}

	public void RunTask()
	{
		foreach (NpcWaitEntityTask waitEntityTask in WaitEntityTaskList)
		{
			waitEntityTask.Start();
		}
	}
}
