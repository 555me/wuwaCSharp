namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplinePointTypeT
{
	public EWaySplinePointType Type { get; set; }

	public IWaySplinePointTypeT()
	{
		Type = EWaySplinePointType.Common;
	}
}
