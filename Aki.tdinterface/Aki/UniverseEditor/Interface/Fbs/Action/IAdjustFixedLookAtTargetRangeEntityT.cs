namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustFixedLookAtTargetRangeEntityT
{
	public EFixedLookAtTargetType Type { get; set; }

	public int EntityId { get; set; }

	public IMovingCameraTimeParamsT MovingTimeParams { get; set; }

	public IPlayFlowT MovingFlow { get; set; }

	public ICutCameraConfigT CutCameraConfig { get; set; }

	public IAdjustFixedLookAtTargetRangeEntityT()
	{
		Type = EFixedLookAtTargetType.RangeEntity;
		EntityId = 0;
		MovingTimeParams = null;
		MovingFlow = null;
		CutCameraConfig = null;
	}
}
