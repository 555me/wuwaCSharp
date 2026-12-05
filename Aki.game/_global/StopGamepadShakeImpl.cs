using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

public class StopGamepadShakeImpl : ActionParams, IStopGamepadShake
{
	public FName Tag
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public UKuroForceFeedbackEffect GamepadShakeAsset { get; set; }

	public UForceFeedbackComponent FeedbackComponent { get; set; }
}
