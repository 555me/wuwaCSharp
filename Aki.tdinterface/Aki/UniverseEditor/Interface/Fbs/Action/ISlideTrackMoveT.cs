namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideTrackMoveT
{
	public ESplineMovePattern Type { get; set; }

	public float MaxOffsetDistance { get; set; }

	public bool IsOneWay { get; set; }

	public float LayerVerticalLimit { get; set; }

	public bool DynamicGravity { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public int AutoExitDistance { get; set; }

	public float DirectionAngleLimit { get; set; }

	public float EdgeLimitCurveFactor { get; set; }

	public byte NullMask { get; set; }

	public ISlideTrackMoveT()
	{
		Type = ESplineMovePattern.PathLine;
		MaxOffsetDistance = 0f;
		IsOneWay = false;
		LayerVerticalLimit = 0f;
		DynamicGravity = false;
		GravitySwitchAngularVelocity = 0f;
		AutoExitDistance = 0;
		DirectionAngleLimit = 0f;
		EdgeLimitCurveFactor = 0f;
		NullMask = 0;
	}
}
