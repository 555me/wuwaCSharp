using System;
using UnrealEngine;

public class LguiIntTween : LguiTweenBase<int>
{
	protected FLTweenIntSetterDynamic Delegate;

	public LguiIntTween()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenIntSetterDynamic>((Delegate)new Action<int>(PlayFillAmount));
	}

	protected override ULTweener? CreateTween(int start, int end, float time)
	{
		return ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, Delegate, start, end, time, 0f, (LTweenEase)5);
	}

	protected override void OnDestroy()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(PlayFillAmount));
	}
}
