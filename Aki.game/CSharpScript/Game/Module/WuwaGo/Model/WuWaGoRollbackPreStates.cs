using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public class WuWaGoRollbackPreStates : IStaticVariableResetter
{
	private static WuWaGoRollbackPreStates? _activeInstance;

	private bool Active;

	private bool Suppressed;

	private readonly Dictionary<int, IRollbackCapture> Captures = new Dictionary<int, IRollbackCapture>();

	private Action<Dictionary<int, IRollbackCapture>>? CommitHandler;

	static WuWaGoRollbackPreStates()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_activeInstance = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_activeInstance = null;
	}

	public static void Activate(WuWaGoRollbackPreStates? instance)
	{
		_activeInstance = instance;
	}

	public static void MarkDirty(WuWaGoBaseUnit unit)
	{
		_activeInstance?.MarkDirtyInner(unit);
	}

	public static bool IsSuppressed()
	{
		return _activeInstance?.Suppressed ?? false;
	}

	public void RegisterCommitHandler(Action<Dictionary<int, IRollbackCapture>> handler)
	{
		CommitHandler = handler;
	}

	public void Begin()
	{
		FlushPendingCommit();
		Captures.Clear();
		Active = true;
	}

	public void FlushPendingCommit()
	{
		if (Captures.Count != 0)
		{
			Action<Dictionary<int, IRollbackCapture>> commitHandler = CommitHandler;
			if (commitHandler != null)
			{
				Dictionary<int, IRollbackCapture> obj = new Dictionary<int, IRollbackCapture>(Captures);
				Captures.Clear();
				commitHandler(obj);
			}
		}
	}

	public void ResetCaptures()
	{
		Captures.Clear();
	}

	public void Discard()
	{
		Active = false;
		Captures.Clear();
	}

	public T WithSuppressed<T>(Func<T> fn)
	{
		bool suppressed = Suppressed;
		Suppressed = true;
		try
		{
			return fn();
		}
		finally
		{
			Suppressed = suppressed;
		}
	}

	public void SetSuppressed(bool suppressed)
	{
		Suppressed = suppressed;
	}

	private void MarkDirtyInner(WuWaGoBaseUnit unit)
	{
		if (Active && !Suppressed && !Captures.ContainsKey(unit.Id))
		{
			IRollbackCapture rollbackCapture = unit.CaptureRollback();
			if (rollbackCapture != null)
			{
				Captures[unit.Id] = rollbackCapture;
			}
		}
	}
}
