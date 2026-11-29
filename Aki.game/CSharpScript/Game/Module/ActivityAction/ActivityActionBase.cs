using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityAction;

public abstract class ActivityActionBase : IStaticVariableResetter
{
	private static int SelfIncrementId;

	public readonly int Uid;

	private bool Cleaned;

	private Action? DoneCallback;

	private Action? AbortCallback;

	public int ActionId { get; internal set; }

	public EActivityActionState State { get; private set; }

	static ActivityActionBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	protected ActivityActionBase()
	{
		Uid = SelfIncrementId++;
	}

	public bool IsDone()
	{
		if (State != EActivityActionState.Done && State != EActivityActionState.Cancelled)
		{
			return State == EActivityActionState.Failed;
		}
		return true;
	}

	public bool IsFailed()
	{
		return State == EActivityActionState.Failed;
	}

	public bool IsRunning()
	{
		return State == EActivityActionState.Running;
	}

	public void Start()
	{
		if (State == EActivityActionState.Idle)
		{
			State = EActivityActionState.Running;
			OnStart();
		}
	}

	public void Tick(float delta)
	{
		if (State == EActivityActionState.Running)
		{
			OnTick(delta);
		}
	}

	protected void MarkDone()
	{
		if (State == EActivityActionState.Running || State == EActivityActionState.Paused)
		{
			State = EActivityActionState.Done;
		}
	}

	protected void MarkFailed()
	{
		if (State == EActivityActionState.Running || State == EActivityActionState.Paused)
		{
			State = EActivityActionState.Failed;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Uid", Uid);
			buffer[1] = ("ActionId", ActionId);
			buffer[2] = ("Type", GetType().Name);
			instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityAction 执行失败(MarkFailed)", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Finish()
	{
		Clean();
	}

	public void Delete()
	{
		if (IsDone())
		{
			Clean();
			return;
		}
		State = EActivityActionState.Cancelled;
		OnDelete();
		Clean();
	}

	public void Pause()
	{
		if (State == EActivityActionState.Running)
		{
			State = EActivityActionState.Paused;
			OnPause();
		}
	}

	public void Resume()
	{
		if (State == EActivityActionState.Paused)
		{
			State = EActivityActionState.Running;
			OnResume();
		}
	}

	public void ParseParams(IReadOnlyDictionary<string, string> parameters)
	{
		OnParse(parameters);
	}

	public void SetFinishCallback(Action? onDone, Action? onAbort)
	{
		if (Cleaned)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Uid", Uid);
			buffer[1] = ("ActionId", ActionId);
			buffer[2] = ("Type", GetType().Name);
			instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityAction 已收口后再挂 FinishCallback，回调不会触发", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			DoneCallback = onDone;
			AbortCallback = onAbort;
		}
	}

	private void Clean()
	{
		if (!Cleaned)
		{
			Cleaned = true;
			OnFinish();
			if (State == EActivityActionState.Done)
			{
				DoneCallback?.Invoke();
			}
			else
			{
				AbortCallback?.Invoke();
			}
		}
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnFinish()
	{
	}

	protected virtual void OnDelete()
	{
	}

	protected virtual void OnPause()
	{
	}

	protected virtual void OnResume()
	{
	}

	protected virtual void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
	}

	protected static int GetParamInt(IReadOnlyDictionary<string, string> parameters, string key, int defaultValue = 0)
	{
		if (!parameters.TryGetValue(key, out string value) || !int.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	protected static string GetParamString(IReadOnlyDictionary<string, string> parameters, string key, string defaultValue = "")
	{
		if (!parameters.TryGetValue(key, out string value))
		{
			return defaultValue;
		}
		return value;
	}
}
