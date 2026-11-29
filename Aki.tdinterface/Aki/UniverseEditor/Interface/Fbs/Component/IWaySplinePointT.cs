using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public TWaySplinePointTypeUnion PointType { get; set; }

	public IWaySplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		PointType = null;
	}
}
