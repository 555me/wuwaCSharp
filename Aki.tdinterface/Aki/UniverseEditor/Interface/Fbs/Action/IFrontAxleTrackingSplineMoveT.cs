namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFrontAxleTrackingSplineMoveT
{
	public ENewSplineMoveType Type { get; set; }

	public float EntityAxisLength { get; set; }

	public IFrontAxleTrackingSplineMoveT()
	{
		Type = ENewSplineMoveType.FrontAxleTracking;
		EntityAxisLength = 0f;
	}
}
