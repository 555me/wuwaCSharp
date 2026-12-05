public class LogicTreeTimerBase
{
	protected readonly long TreeId;

	protected readonly TimerHandle? TimerId;

	protected readonly string InnerTimerType;

	public string TimerType => InnerTimerType;

	public LogicTreeTimerBase(long treeIncId, string timerType, bool needTick = true, double intervalTime = 20.0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		TreeId = treeIncId;
		InnerTimerType = timerType;
		TimerId = TimerSystem.Instance.Forever((TTimerAction)Tick, (float)(int)intervalTime, 1f, (Stat)null, (string)null, true);
	}

	public virtual void Destroy()
	{
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
		}
	}

	private void Tick(float delta)
	{
		OnTick(delta);
	}

	public virtual void StartShowTimer(double endTime, double pauseTime)
	{
	}

	public virtual void EndShowTimer()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	public virtual double GetRemainTime()
	{
		return 0.0;
	}
}
