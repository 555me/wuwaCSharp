namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDarkTideNearbyTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public int ShowRange { get; set; }

	public int HideRange { get; set; }

	public IDarkTideNearbyTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
		ShowRange = 0;
		HideRange = 0;
	}
}
