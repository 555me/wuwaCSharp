namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INearbyTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public INearbyTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
	}
}
