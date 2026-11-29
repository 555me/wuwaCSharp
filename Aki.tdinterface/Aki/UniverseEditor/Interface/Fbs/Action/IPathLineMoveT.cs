namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPathLineMoveT
{
	public ESplineMovePattern Type { get; set; }

	public float MaxOffsetDistance { get; set; }

	public bool IsOneWay { get; set; }

	public float LayerVerticalLimit { get; set; }

	public bool DynamicGravity { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public int AutoExitDistance { get; set; }

	public TPathLineFacingConfigUnion FacingConfig { get; set; }

	public string SplineMoveConfigDaPath { get; set; }

	public bool IsAdaptiveClimbInput { get; set; }

	public bool IsDisableStopAnim { get; set; }

	public bool IsAllowEarlyExitClimb { get; set; }

	public ushort NullMask { get; set; }

	public IPathLineMoveT()
	{
		Type = ESplineMovePattern.PathLine;
		MaxOffsetDistance = 0f;
		IsOneWay = false;
		LayerVerticalLimit = 0f;
		DynamicGravity = false;
		GravitySwitchAngularVelocity = 0f;
		AutoExitDistance = 0;
		FacingConfig = null;
		SplineMoveConfigDaPath = null;
		IsAdaptiveClimbInput = false;
		IsDisableStopAnim = false;
		IsAllowEarlyExitClimb = false;
		NullMask = 0;
	}
}
