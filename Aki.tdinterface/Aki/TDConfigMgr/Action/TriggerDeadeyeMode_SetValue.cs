using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class TriggerDeadeyeMode_SetValue
{
	public IDeadeyeFollowShooterConfig FollowShooterConfig;

	public List<int> FocusOnTags;

	public float FocusRadius;

	public float? TimeScale;

	public float? TimeScaleTransitionTime;

	public IDeadeyeFadeOutConfig? FadeOutConfig;

	public IDeadeyeEnergyConfig EnergyConfig;

	public IDeadeyeCameraConfig? DefaultLookAt;

	public IDeadEyeEffectConfig? EffectConfig;

	public string? FinishSendSelfEvent;
}
