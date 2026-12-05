namespace Aki.TDConfigMgr.Action;

public class IShowTalkCameraMotionTween_SetValue
{
	public EShowTalkCameraMotionType Type;

	public ICameraParams Start;

	public ICameraParams End;

	public float Duration;

	public EEaseType? EaseType;

	public IFlowCameraShake? CamShake;
}
