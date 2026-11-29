using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SplineMoveTaskBase
{
	public readonly EntityHandle EntityHandle;

	private ESplineMoveTaskState TaskState;

	protected bool IsTaskRunning => TaskState == ESplineMoveTaskState.Start;

	protected SplineMoveTaskBase(EntityHandle entityHandle)
	{
		EntityHandle = entityHandle;
	}

	public void StartTask()
	{
		if (TaskState == ESplineMoveTaskState.None)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)40, "[SplineMoveTaskBase] StartTask", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityHandle.Id)));
			if (!SplineMoveTaskController.Instance.RegisterTask(this))
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[SplineMoveTaskBase] Task注册失败，停止", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityHandle.Id)));
				return;
			}
			TaskState |= ESplineMoveTaskState.Start;
			OnStartTask();
		}
	}

	public void EndTask(bool success)
	{
		if ((TaskState & ESplineMoveTaskState.End) == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", EntityHandle.Id);
			buffer[1] = ("Success", success);
			instance.Info((ELogModule)122, (ELogAuthor)40, "[SplineMoveTaskBase] EndTask", (ReadOnlySpan<(string, object)>)buffer);
			TaskState |= ESplineMoveTaskState.End;
			SplineMoveTaskController.Instance.UnregisterTask(this);
			OnEndTask(success);
		}
	}

	public void TickTask(double delta)
	{
		if (IsTaskRunning)
		{
			OnTickTask(delta);
		}
	}

	protected virtual void OnStartTask()
	{
	}

	protected virtual void OnEndTask(bool success)
	{
	}

	protected virtual void OnTickTask(double delta)
	{
	}
}
