using System;
using UnrealEngine;

public class LguiFloatTween : LguiTweenBase<float>
{
	protected FLTweenFloatSetterDynamic Delegate;

	public LguiFloatTween()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(PlayFillAmount));
	}

	protected override ULTweener? CreateTween(float start, float end, float time)
	{
		return ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, start, end, time, 0f, (LTweenEase)5);
	}

	protected override void OnDestroy()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayFillAmount));
	}
}
