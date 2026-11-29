public class PassiveSkillPlayerQueue
{
	private readonly Queue<TPassiveSkillQueueCallback> ActionQueue = new Queue<TPassiveSkillQueueCallback>(4);

	private TimerHandle? NextActionTimer;

	public bool DoActionCheckCd(TPassiveSkillQueueCallback func)
	{
		if (NextActionTimer != null)
		{
			ActionQueue.Push(func);
			return false;
		}
		DoAction(func);
		return true;
	}

	private void ClearTimer()
	{
		if (NextActionTimer != null)
		{
			if (TimerSystem.Instance.Has(NextActionTimer))
			{
				TimerSystem.Instance.Remove(NextActionTimer);
			}
			NextActionTimer = null;
		}
	}

	private void DoNextAction(float _)
	{
		ClearTimer();
		if (ActionQueue.Size != 0)
		{
			TPassiveSkillQueueCallback tPassiveSkillQueueCallback = ActionQueue.Pop();
			if (tPassiveSkillQueueCallback != null)
			{
				DoAction(tPassiveSkillQueueCallback);
			}
		}
	}

	private void DoAction(TPassiveSkillQueueCallback func)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		ClearTimer();
		int num = func();
		if (num > 20)
		{
			NextActionTimer = TimerSystem.Instance.Delay((TTimerAction)DoNextAction, (float)num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			NextActionTimer = TimerSystem.Instance.Next((TTimerAction)DoNextAction, (Stat)null, (string)null);
		}
	}

	public void Clear()
	{
		ClearTimer();
		ActionQueue.Clear();
	}
}
