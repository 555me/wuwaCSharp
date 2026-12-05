using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISwordRiderRailSplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public float Radius { get; set; }

	public int HalfAvailableAngle { get; set; }

	public byte NullMask { get; set; }

	public ISwordRiderRailSplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		Radius = 0f;
		HalfAvailableAngle = 0;
		NullMask = 0;
	}
}
