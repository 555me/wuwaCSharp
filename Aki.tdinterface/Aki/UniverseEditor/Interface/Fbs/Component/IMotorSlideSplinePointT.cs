using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorSlideSplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public float MaxSpeed { get; set; }

	public float AbsAcceleration { get; set; }

	public EMotorSlideOffDirection OffDirection { get; set; }

	public int LeftTargetId { get; set; }

	public int RightTargetId { get; set; }

	public int SubCameraTag { get; set; }

	public byte NullMask { get; set; }

	public IMotorSlideSplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		MaxSpeed = 0f;
		AbsAcceleration = 0f;
		OffDirection = EMotorSlideOffDirection.Left;
		LeftTargetId = 0;
		RightTargetId = 0;
		SubCameraTag = 0;
		NullMask = 0;
	}
}
