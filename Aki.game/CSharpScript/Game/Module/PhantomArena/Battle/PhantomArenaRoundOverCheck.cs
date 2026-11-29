using System;
using CSharpScript.Game.Module.PhantomArena.Battle.View;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public class PhantomArenaRoundOverCheck
{
	protected bool HasAnyOperationInternal = true;

	protected int DelayTime;

	protected TimerHandle TimerHandle;

	public bool HasAnyOperation => HasAnyOperationInternal;

	protected PhantomArenaBattleProxy Proxy { get; private set; }

	public PhantomArenaRoundOverCheck(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
		int phantomArenaRoundOverCheck = PhantomArenaConfig.Instance.GetPhantomArenaRoundOverCheck();
		DelayTime = phantomArenaRoundOverCheck * 1000;
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void AddTimer()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		HasAnyOperationInternal = true;
		Proxy.HideRoundOverEffect();
		if (Proxy.CheckRepeatCondition())
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "PhantomArenaRoundOverCheck检测无操作条件满足", default(ReadOnlySpan<(string, object)>));
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				HasAnyOperationInternal = false;
				Proxy.PlayRoundOverEffect();
				TimerHandle = null;
			}), (float)DelayTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "PhantomArenaRoundOverCheck检测无操作条件不满足", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void StartCheck()
	{
		AddTimer();
	}

	public void RepeatCheck()
	{
		RemoveTimer();
		AddTimer();
	}

	public void Clear()
	{
		HasAnyOperationInternal = false;
		RemoveTimer();
	}
}
