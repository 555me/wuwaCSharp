using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IParkourSplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public int Radius { get; set; }

	public float ModifiedTime { get; set; }

	public long BuffId { get; set; }

	public IPointGroupT PointGroup { get; set; }

	public string PlayerTag { get; set; }

	public byte NullMask { get; set; }

	public IParkourSplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		Radius = 0;
		ModifiedTime = 0f;
		BuffId = 0L;
		PointGroup = null;
		PlayerTag = null;
		NullMask = 0;
	}
}
