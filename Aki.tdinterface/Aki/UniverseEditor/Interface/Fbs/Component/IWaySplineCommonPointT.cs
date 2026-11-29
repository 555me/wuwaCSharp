namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplineCommonPointT
{
	public EWaySplinePointType Type { get; set; }

	public IWaySplineCommonPointT()
	{
		Type = EWaySplinePointType.Common;
	}
}
