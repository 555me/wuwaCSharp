using System.Collections.Generic;

public class GuessJokerActionRunner<T> where T : GuessJokerActionBase
{
	protected readonly List<T> Queue = new List<T>();

	protected T? CurrentAction;

	public void PushAction(T action)
	{
		Queue.Add(action);
	}

	public void PushActions(IReadOnlyList<T> actions)
	{
		foreach (T action in actions)
		{
			Queue.Add(action);
		}
	}

	public void Tick(float delta)
	{
		if (CurrentAction == null)
		{
			CurrentAction = GetNextAction();
			if (CurrentAction != null)
			{
				CurrentAction.Start();
			}
		}
		if (CurrentAction != null)
		{
			CurrentAction.Tick(delta);
			if (CurrentAction.IsDone())
			{
				OnActionDone(CurrentAction);
				CurrentAction.Finish();
				CurrentAction = null;
			}
		}
		OnTick(delta);
	}

	public void Destroy()
	{
		OnDestroy();
		if (CurrentAction != null)
		{
			CurrentAction.Finish();
		}
		Queue.Clear();
		CurrentAction = null;
	}

	protected T? GetNextAction()
	{
		if (Queue.Count == 0)
		{
			return null;
		}
		T result = Queue[0];
		Queue.RemoveAt(0);
		return result;
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnActionDone(T action)
	{
	}

	protected virtual void OnDestroy()
	{
	}
}
