using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class LongPressButton
{
	private const int SECOND_0_1 = 100;

	private readonly TimerHandle? TimerId;

	private readonly UUIButtonComponent? Button;

	public LongPressButton(UUIButtonComponent button, Action<float> tickFn, int interval = 100)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		button.OnPointDownCallBack.Bind((Action)StartClick);
		button.OnPointUpCallBack.Bind((Action)EndClick);
		button.OnPointExitCallBack.Bind((Action)EndClick);
		Button = button;
		TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)tickFn.Invoke, (float)interval, 1f, (Stat)null, (string)null, true);
		TimerSystem.GameplayTimeInstance.Pause(TimerId, (string)null);
	}

	private void StartClick()
	{
		TimerSystem.GameplayTimeInstance.Resume(TimerId);
	}

	private void EndClick()
	{
		if (!TimerSystem.GameplayTimeInstance.IsPause(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Pause(TimerId, (string)null);
		}
	}

	public void OnDestroy()
	{
		((FScriptDelegate)Button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)Button.OnPointUpCallBack).Unbind();
		TimerSystem.GameplayTimeInstance.Remove(TimerId);
	}
}
