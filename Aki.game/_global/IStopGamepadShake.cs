using UnrealEngine;

public interface IStopGamepadShake
{
	FName Tag { get; set; }

	UKuroForceFeedbackEffect GamepadShakeAsset { get; set; }

	UForceFeedbackComponent FeedbackComponent { get; set; }
}
