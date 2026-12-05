using System;

public class TimerManageContainer
{
	private Action? StopCallback;

	private TimerHandle? TimerHandle;

	public TimerManageContainer(Action stopCallback)
	{
		StopCallback = stopCallback;
	}

	public void Delay(float delay, bool forceRestart = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		if (TimerHandle == null || forceRestart)
		{
			Remove();
			int num = ((delay < 20f) ? 20 : ((int)delay));
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnStop, (float)num, (Stat)null, (string)null, true, 1f);
		}
	}

	public bool Remove()
	{
		if (TimerHandle != null && TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
			return true;
		}
		return false;
	}

	public void Stop()
	{
		if (Remove())
		{
			OnStop(0f);
		}
	}

	private void OnStop(float delta)
	{
		TimerHandle = null;
		StopCallback();
	}
}
