namespace Aki.TDConfigMgr.Action;

public class IAdjustFixedLookAtTargetRangeEntity_SetValue
{
	public EFixedLookAtTargetType Type;

	public int EntityId;

	public IMovingCameraTimeParams? MovingTimeParams;

	public PlayFlow? MovingFlow;

	public ICutCameraConfig? CutCameraConfig;
}
