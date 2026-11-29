using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerDeadeyeModeT
{
	public IDeadeyeFollowShooterConfigT FollowShooterConfig { get; set; }

	public List<int> FocusOnTags { get; set; }

	public float FocusRadius { get; set; }

	public float TimeScale { get; set; }

	public float TimeScaleTransitionTime { get; set; }

	public IDeadeyeFadeOutConfigT FadeOutConfig { get; set; }

	public IDeadeyeEnergyConfigT EnergyConfig { get; set; }

	public IDeadeyeCameraConfigT DefaultLookAt { get; set; }

	public IDeadEyeEffectConfigT EffectConfig { get; set; }

	public string FinishSendSelfEvent { get; set; }

	public byte NullMask { get; set; }

	public ITriggerDeadeyeModeT()
	{
		FollowShooterConfig = null;
		FocusOnTags = null;
		FocusRadius = 0f;
		TimeScale = 0f;
		TimeScaleTransitionTime = 0f;
		FadeOutConfig = null;
		EnergyConfig = null;
		DefaultLookAt = null;
		EffectConfig = null;
		FinishSendSelfEvent = null;
		NullMask = 0;
	}
}
