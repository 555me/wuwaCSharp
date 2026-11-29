using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimePatrolSplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public int Hours { get; set; }

	public int Minutes { get; set; }

	public int Second { get; set; }

	public byte NullMask { get; set; }

	public ITimePatrolSplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		Hours = 0;
		Minutes = 0;
		Second = 0;
		NullMask = 0;
	}
}
