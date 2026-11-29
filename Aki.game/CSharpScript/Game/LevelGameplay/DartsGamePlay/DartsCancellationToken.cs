using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsCancellationToken
{
	private bool CancelledInternal;

	private readonly HashSet<Action> Listeners = new HashSet<Action>();

	public bool IsCancelled => CancelledInternal;

	public void Cancel()
	{
		if (CancelledInternal)
		{
			return;
		}
		CancelledInternal = true;
		while (Listeners.Count > 0)
		{
			Action action = null;
			using (HashSet<Action>.Enumerator enumerator = Listeners.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					action = enumerator.Current;
				}
			}
			if (action != null)
			{
				Listeners.Remove(action);
				action();
				continue;
			}
			break;
		}
	}

	public void AddListener(Action listener)
	{
		if (CancelledInternal)
		{
			listener();
		}
		else
		{
			Listeners.Add(listener);
		}
	}

	public void RemoveListener(Action listener)
	{
		Listeners.Remove(listener);
	}
}
